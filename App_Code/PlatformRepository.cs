using System;
using System.IO;
using System.Web;
using System.Web.Hosting;

namespace VirtualTvPlatform
{
    public static class PlatformRepository
    {
        private static readonly object SyncRoot = new object();
        private static PlatformState _state;

        public static void Initialize()
        {
            lock (SyncRoot)
            {
                if (SqlPlatformStore.IsConfigured)
                {
                    if (_state == null) _state = SqlPlatformStore.Load();
                    return;
                }
                EnsureLoaded();
            }
        }

        public static PlatformState GetStateClone()
        {
            lock (SyncRoot)
            {
                if (SqlPlatformStore.IsConfigured) return Clone(SqlPlatformStore.Load());
                EnsureLoaded();
                return Clone(_state);
            }
        }

        public static T Update<T>(Func<PlatformState, T> updateAction)
        {
            lock (SyncRoot)
            {
                if (SqlPlatformStore.IsConfigured)
                {
                    var result = SqlPlatformStore.Update(updateAction);
                    _state = null;
                    return result;
                }
                EnsureLoaded();
                var resultFromFile = updateAction(_state);
                _state.LastUpdatedUtc = DateTime.UtcNow;
                SaveLocked();
                return resultFromFile;
            }
        }

        public static void Update(Action<PlatformState> updateAction)
        {
            Update(delegate(PlatformState state) { updateAction(state); return true; });
        }

        private static void EnsureLoaded()
        {
            if (_state != null) return;
            var path = GetStatePath();
            if (File.Exists(path))
            {
                _state = JsonUtil.Deserialize<PlatformState>(File.ReadAllText(path));
                if (_state == null) throw new InvalidOperationException("The local MeTVe state file is invalid.");
            }
            else
            {
                _state = SeedData.Create();
                SaveLocked();
            }
        }

        private static void SaveLocked()
        {
            var path = GetStatePath();
            var directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            var temporaryPath = path + ".tmp";
            File.WriteAllText(temporaryPath, JsonUtil.Serialize(_state));
            if (File.Exists(path))
            {
                var backupPath = path + ".bak";
                try { File.Replace(temporaryPath, path, backupPath, true); }
                catch { File.Delete(path); File.Move(temporaryPath, path); }
            }
            else File.Move(temporaryPath, path);
        }

        private static PlatformState Clone(PlatformState state)
        {
            return JsonUtil.Deserialize<PlatformState>(JsonUtil.Serialize(state));
        }

        private static string GetStatePath()
        {
            if (HttpContext.Current != null) return HttpContext.Current.Server.MapPath("~/App_Data/platform-state.json");
            var path = HostingEnvironment.MapPath("~/App_Data/platform-state.json");
            if (String.IsNullOrEmpty(path)) throw new InvalidOperationException("Unable to resolve App_Data path.");
            return path;
        }
    }
}