using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security;

namespace VirtualTvPlatform
{
    public class EpgProgram
    {
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string StartUtc { get; set; }
        public string EndUtc { get; set; }
        public int DurationSeconds { get; set; }
        public string MediaId { get; set; }
    }

    public static class EpgExporter
    {
        public static List<EpgProgram> GetPrograms(PlatformState state, string channelId, DateTime fromUtc, DateTime toUtc)
        {
            var channels = state.Channels.Where(item =>
                String.IsNullOrEmpty(channelId) ||
                item.Id == channelId ||
                item.Slug == channelId).ToList();

            var programs = new List<EpgProgram>();
            foreach (var channel in channels)
            {
                var entries = state.Schedule.Where(item =>
                    item.ChannelId == channel.Id &&
                    item.StartUtc < toUtc &&
                    item.StartUtc.AddSeconds(Math.Max(0, item.DurationSeconds)) > fromUtc)
                    .OrderBy(item => item.StartUtc);

                foreach (var entry in entries)
                {
                    var asset = state.MediaAssets.FirstOrDefault(item => item.Id == entry.AssetId);
                    var endUtc = entry.StartUtc.AddSeconds(Math.Max(0, entry.DurationSeconds));
                    programs.Add(new EpgProgram
                    {
                        ChannelId = channel.Id,
                        ChannelName = channel.Name,
                        Title = String.IsNullOrEmpty(entry.Title) ? "Untitled programme" : entry.Title,
                        Description = entry.Notes ?? String.Empty,
                        Category = asset == null ? (entry.IsLiveWindow ? "Live" : "Programme") : (asset.Category ?? "Programme"),
                        StartUtc = PlatformEngine.ToIso(entry.StartUtc),
                        EndUtc = PlatformEngine.ToIso(endUtc),
                        DurationSeconds = Math.Max(0, entry.DurationSeconds),
                        MediaId = entry.AssetId
                    });
                }
            }

            return programs.OrderBy(item => item.StartUtc, StringComparer.Ordinal)
                .ThenBy(item => item.ChannelName, StringComparer.Ordinal).ToList();
        }

        public static string BuildXmlTv(PlatformState state, string channelId, DateTime fromUtc, DateTime toUtc)
        {
            var programs = GetPrograms(state, channelId, fromUtc, toUtc);
            var channels = state.Channels.Where(item =>
                String.IsNullOrEmpty(channelId) ||
                item.Id == channelId ||
                item.Slug == channelId).ToList();
            var xml = new System.Text.StringBuilder();
            xml.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            xml.AppendLine("<tv generator-info-name=\"MeTVe 0.1.0-alpha\">");

            foreach (var channel in channels)
            {
                xml.Append("  <channel id=\"").Append(Xml(channel.Id)).AppendLine("\">");
                xml.Append("    <display-name>").Append(Xml(channel.Name)).AppendLine("</display-name>");
                xml.AppendLine("  </channel>");
            }

            foreach (var program in programs)
            {
                var start = ParseUtc(program.StartUtc).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + " +0000";
                var stop = ParseUtc(program.EndUtc).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + " +0000";
                xml.Append("  <programme start=\"").Append(start)
                    .Append("\" stop=\"").Append(stop)
                    .Append("\" channel=\"").Append(Xml(program.ChannelId)).AppendLine("\">");
                xml.Append("    <title lang=\"en\">").Append(Xml(program.Title)).AppendLine("</title>");
                if (!String.IsNullOrEmpty(program.Description))
                {
                    xml.Append("    <desc lang=\"en\">").Append(Xml(program.Description)).AppendLine("</desc>");
                }
                if (!String.IsNullOrEmpty(program.Category))
                {
                    xml.Append("    <category lang=\"en\">").Append(Xml(program.Category)).AppendLine("</category>");
                }
                xml.AppendLine("  </programme>");
            }

            xml.AppendLine("</tv>");
            return xml.ToString();
        }

        private static DateTime ParseUtc(string value)
        {
            DateTime parsed;
            if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
            {
                return DateTime.MinValue;
            }
            return parsed.ToUniversalTime();
        }

        private static string Xml(string value)
        {
            return SecurityElement.Escape(value ?? String.Empty) ?? String.Empty;
        }
    }
}
