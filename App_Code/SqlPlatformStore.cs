using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace VirtualTvPlatform
{
    // SQL Server-backed, cross-worker transactional store for the existing PlatformState model.
    // The JSON document preserves alpha feature compatibility; Channels is mirrored into a
    // normalized table with unique name/slug constraints for reliable channel CRUD.
    public static class SqlPlatformStore
    {
        private const string StateKey = "primary";

        public static bool IsConfigured
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["MeTVe"];
                return setting != null && !String.IsNullOrWhiteSpace(setting.ConnectionString);
            }
        }

        public static PlatformState Load()
        {
            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                var state = ReadState(connection, transaction);
                if (state == null)
                {
                    state = SeedData.Create();
                    SaveState(connection, transaction, state);
                }
                transaction.Commit();
                return state;
            }
        }

        public static T Update<T>(Func<PlatformState, T> updateAction)
        {
            if (updateAction == null) throw new ArgumentNullException("updateAction");

            using (var connection = OpenConnection())
            using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                var state = ReadState(connection, transaction);
                if (state == null) state = SeedData.Create();

                var result = updateAction(state);
                state.LastUpdatedUtc = DateTime.UtcNow;
                SaveState(connection, transaction, state);
                transaction.Commit();
                return result;
            }
        }

        private static SqlConnection OpenConnection()
        {
            var setting = ConfigurationManager.ConnectionStrings["MeTVe"];
            if (setting == null || String.IsNullOrWhiteSpace(setting.ConnectionString))
                throw new InvalidOperationException("SQL Server is not configured. Add the MeTVe connection string or use the explicitly documented JSON demo mode.");

            var connection = new SqlConnection(setting.ConnectionString);
            connection.Open();
            return connection;
        }

        private static PlatformState ReadState(SqlConnection connection, SqlTransaction transaction)
        {
            using (var command = new SqlCommand(
                "SELECT StateJson FROM dbo.PlatformStateStore WITH (UPDLOCK, HOLDLOCK) WHERE StateKey = @key",
                connection, transaction))
            {
                command.Parameters.Add("@key", SqlDbType.NVarChar, 32).Value = StateKey;
                var value = command.ExecuteScalar();
                if (value == null || value == DBNull.Value) return null;
                var state = JsonUtil.Deserialize<PlatformState>(Convert.ToString(value));
                if (state == null) throw new InvalidOperationException("The persisted MeTVe state document is invalid.");
                EnsureCollections(state);
                return state;
            }
        }

        private static void SaveState(SqlConnection connection, SqlTransaction transaction, PlatformState state)
        {
            EnsureCollections(state);
            var json = JsonUtil.Serialize(state);
            using (var command = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM dbo.PlatformStateStore WITH (UPDLOCK, HOLDLOCK) WHERE StateKey = @key)
    UPDATE dbo.PlatformStateStore SET StateJson = @json, UpdatedUtc = @updated WHERE StateKey = @key;
ELSE
    INSERT dbo.PlatformStateStore (StateKey, StateJson, UpdatedUtc) VALUES (@key, @json, @updated);",
                connection, transaction))
            {
                command.Parameters.Add("@key", SqlDbType.NVarChar, 32).Value = StateKey;
                command.Parameters.Add("@json", SqlDbType.NVarChar, -1).Value = json;
                command.Parameters.Add("@updated", SqlDbType.DateTime2).Value = state.LastUpdatedUtc;
                command.ExecuteNonQuery();
            }

            // Keep a normalized, indexed Channels table in the same SQL transaction.
            foreach (var channel in state.Channels)
            {
                using (var command = new SqlCommand(@"
UPDATE dbo.Channels SET Name=@name, Slug=@slug, Description=@description,
    Visibility=@visibility, IsPremium=@premium, TimeZoneId=@timezone,
    AspectRatioMode=@aspect, EraTemplate=@era, BrandingLogo=@logo,
    IsActive=@active, UpdatedUtc=@updated
WHERE ChannelId=@id;
IF @@ROWCOUNT = 0
    INSERT dbo.Channels
    (ChannelId, Name, Slug, Description, Visibility, IsPremium, TimeZoneId,
     AspectRatioMode, EraTemplate, BrandingLogo, IsActive, CreatedUtc, UpdatedUtc)
    VALUES
    (@id, @name, @slug, @description, @visibility, @premium, @timezone,
     @aspect, @era, @logo, @active, @updated, @updated);",
                    connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.NVarChar, 32).Value = channel.Id;
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 60).Value = Db(channel.Name);
                    command.Parameters.Add("@slug", SqlDbType.NVarChar, 80).Value = Db(channel.Slug);
                    command.Parameters.Add("@description", SqlDbType.NVarChar, 1000).Value = Db(channel.Description);
                    command.Parameters.Add("@visibility", SqlDbType.NVarChar, 20).Value = Db(channel.Visibility);
                    command.Parameters.Add("@premium", SqlDbType.Bit).Value = channel.IsPremium;
                    command.Parameters.Add("@timezone", SqlDbType.NVarChar, 100).Value = Db(channel.TimeZoneId);
                    command.Parameters.Add("@aspect", SqlDbType.NVarChar, 20).Value = Db(channel.AspectRatioMode);
                    command.Parameters.Add("@era", SqlDbType.NVarChar, 30).Value = Db(channel.EraTemplate);
                    command.Parameters.Add("@logo", SqlDbType.NVarChar, 200).Value = Db(channel.BrandingLogo);
                    command.Parameters.Add("@active", SqlDbType.Bit).Value = true;
                    command.Parameters.Add("@updated", SqlDbType.DateTime2).Value = state.LastUpdatedUtc;
                    command.ExecuteNonQuery();
                }
            }

            using (var command = new SqlCommand(@"
UPDATE dbo.Channels SET IsActive = 0
WHERE NOT EXISTS (SELECT 1 FROM @ids AS ids WHERE ids.ChannelId = dbo.Channels.ChannelId);",
                connection, transaction))
            {
                var ids = new DataTable();
                ids.Columns.Add("ChannelId", typeof(string));
                foreach (var channel in state.Channels) ids.Rows.Add(channel.Id);
                var parameter = command.Parameters.AddWithValue("@ids", ids);
                parameter.SqlDbType = SqlDbType.Structured;
                parameter.TypeName = "dbo.ChannelIdList";
                command.ExecuteNonQuery();
            }
        }

        private static object Db(string value)
        {
            return value == null ? (object)DBNull.Value : value;
        }

        private static void EnsureCollections(PlatformState state)
        {
            if (state.Channels == null) state.Channels = new List<ChannelDefinition>();
            if (state.MediaAssets == null) state.MediaAssets = new List<MediaAsset>();
            if (state.Schedule == null) state.Schedule = new List<ScheduleEntry>();
            if (state.LiveEvents == null) state.LiveEvents = new List<LiveEvent>();
            if (state.OverlayTemplates == null) state.OverlayTemplates = new List<OverlayTemplate>();
            if (state.ViewerMessages == null) state.ViewerMessages = new List<ViewerMessage>();
            if (state.Polls == null) state.Polls = new List<PollDefinition>();
            if (state.Campaigns == null) state.Campaigns = new List<AdCampaign>();
            if (state.Users == null) state.Users = new List<UserAccount>();
            if (state.AuditLog == null) state.AuditLog = new List<AuditEntry>();
            if (state.AutomationRules == null) state.AutomationRules = new List<AutomationRule>();
            if (state.SyncJobs == null) state.SyncJobs = new List<SyncJob>();
        }
    }
}
