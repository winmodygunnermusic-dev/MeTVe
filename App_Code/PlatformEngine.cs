using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace VirtualTvPlatform
{
    public static class PlatformEngine
    {
        public static DashboardSnapshot GetDashboardSnapshot()
        {
            var state = PlatformRepository.GetStateClone();
            var generatedUtc = DateTime.UtcNow;
            var channels = state.Channels.Select(channel => BuildChannelSnapshot(state, channel, generatedUtc)).ToList();
            var alerts = channels.SelectMany(channel => channel.Alerts).ToList();

            if (!state.SystemHealth.BackupAutomationOnline)
            {
                alerts.Add(new AlertNotice
                {
                    ChannelId = String.Empty,
                    Severity = "High",
                    Title = "Backup automation offline",
                    Detail = "Disaster recovery is available, but the backup playout node is not ready."
                });
            }

            return new DashboardSnapshot
            {
                GeneratedUtc = ToIso(generatedUtc),
                Summary = new PlatformSummary
                {
                    ChannelCount = state.Channels.Count,
                    LiveChannelCount = channels.Count(item => item.OnAirType == "Live" || item.ManualTakeoverActive),
                    AssetCount = state.MediaAssets.Count,
                    ScheduledHours = state.Schedule.Sum(item => item.DurationSeconds) / 3600,
                    ActiveAlerts = alerts.Count,
                    ViewerCount = channels.Sum(item => item.Analytics.CurrentViewers),
                    RevenueToday = state.Campaigns.Sum(item => item.Revenue)
                },
                SystemHealth = state.SystemHealth,
                Library = BuildLibrarySnapshot(state),
                Channels = channels,
                Alerts = alerts.OrderByDescending(item => SeverityRank(item.Severity)).ThenBy(item => item.ChannelId).ToList(),
                AuditLog = state.AuditLog.OrderByDescending(item => item.TimestampUtc).Take(12).Select(item => new AuditView
                {
                    TimestampUtc = ToIso(item.TimestampUtc),
                    UserName = item.UserName,
                    Action = item.Action,
                    Detail = item.Detail,
                    Severity = item.Severity
                }).ToList(),
                Campaigns = state.Campaigns.Select(item => new CampaignView
                {
                    ChannelId = item.ChannelId,
                    Name = item.Name,
                    Sponsor = item.Sponsor,
                    Status = item.Status,
                    CampaignType = item.CampaignType,
                    Revenue = item.Revenue,
                    Impressions = item.Impressions,
                    PlacementRule = item.PlacementRule
                }).OrderByDescending(item => item.Revenue).ToList(),
                Users = state.Users,
                AutomationRules = state.AutomationRules,
                SyncJobs = state.SyncJobs.Select(item => new SyncJobView
                {
                    Name = item.Name,
                    Platform = item.Platform,
                    Direction = item.Direction,
                    Status = item.Status,
                    LastRunUtc = ToIso(item.LastRunUtc)
                }).ToList()
            };
        }

        public static ViewerSnapshot GetViewerSnapshot(string channelIdOrSlug)
        {
            var state = PlatformRepository.GetStateClone();
            var generatedUtc = DateTime.UtcNow;
            var channel = FindChannel(state, channelIdOrSlug) ?? state.Channels.First();
            var snapshot = BuildChannelSnapshot(state, channel, generatedUtc);
            var messages = state.ViewerMessages
                .Where(item => item.ChannelId == channel.Id && item.Approved)
                .OrderByDescending(item => item.CreatedUtc)
                .Take(20)
                .Select(item => new MessageView
                {
                    UserName = item.UserName,
                    Text = item.Text,
                    CreatedUtc = ToIso(item.CreatedUtc),
                    IsSms = item.IsSms,
                    BilledPremium = item.BilledPremium
                })
                .ToList();

            return new ViewerSnapshot
            {
                GeneratedUtc = ToIso(generatedUtc),
                Channel = snapshot,
                Messages = messages,
                Poll = snapshot.Poll,
                Upcoming = snapshot.UpcomingItems.Take(8).ToList()
            };
        }

        public static ChannelDefinition FindChannel(PlatformState state, string channelIdOrSlug)
        {
            if (String.IsNullOrEmpty(channelIdOrSlug))
            {
                return null;
            }

            return state.Channels.FirstOrDefault(item => item.Id == channelIdOrSlug || item.Slug == channelIdOrSlug);
        }

        public static string ToIso(DateTime value)
        {
            return value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        public static TimeZoneInfo ResolveTimeZone(string timeZoneId)
        {
            if (String.IsNullOrEmpty(timeZoneId) || timeZoneId == "UTC")
            {
                return TimeZoneInfo.Utc;
            }

            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            }
            catch
            {
                return TimeZoneInfo.Utc;
            }
        }

        private static LibrarySnapshot BuildLibrarySnapshot(PlatformState state)
        {
            return new LibrarySnapshot
            {
                AssetCount = state.MediaAssets.Count,
                SharedCount = state.MediaAssets.Count(item => item.SharedLibrary),
                ChannelSpecificCount = state.MediaAssets.Count(item => !item.SharedLibrary),
                VersionedAssets = state.MediaAssets.Count(item => item.Versions != null && item.Versions.Count > 1),
                ByType = state.MediaAssets.GroupBy(item => item.AssetType).OrderBy(item => item.Key).Select(item => new BucketCount { Label = item.Key, Count = item.Count() }).ToList(),
                ByCategory = state.MediaAssets.GroupBy(item => item.Category).OrderBy(item => item.Key).Select(item => new BucketCount { Label = item.Key, Count = item.Count() }).ToList(),
                Assets = state.MediaAssets.OrderBy(item => item.Category).ThenBy(item => item.Name).Select(item => new MediaAssetView
                {
                    Id = item.Id,
                    Name = item.Name,
                    Category = item.Category,
                    AssetType = item.AssetType,
                    Resolution = item.Resolution,
                    DurationSeconds = item.DurationSeconds,
                    SourceFormat = item.SourceFormat,
                    Status = item.Status,
                    ExternalSource = item.ExternalSource,
                    PreviewLabel = item.PreviewLabel,
                    Tags = item.Tags
                }).ToList()
            };
        }

        private static ChannelSnapshot BuildChannelSnapshot(PlatformState state, ChannelDefinition channel, DateTime generatedUtc)
        {
            var assetMap = state.MediaAssets.ToDictionary(item => item.Id, item => item);
            var channelSchedule = state.Schedule.Where(item => item.ChannelId == channel.Id).OrderBy(item => item.StartUtc).ToList();
            var nowForPlayout = generatedUtc.AddSeconds(-channel.DelaySeconds);
            var liveEvent = state.LiveEvents.FirstOrDefault(item => item.ChannelId == channel.Id && item.StartUtc <= generatedUtc && item.EndUtc >= generatedUtc);
            var poll = state.Polls.FirstOrDefault(item => item.ChannelId == channel.Id && item.IsLive && item.EndsUtc >= generatedUtc);
            var messages = state.ViewerMessages.Where(item => item.ChannelId == channel.Id && item.Approved).ToList();
            var currentEntry = channelSchedule.FirstOrDefault(item => item.StartUtc <= nowForPlayout && item.StartUtc.AddSeconds(item.DurationSeconds) > nowForPlayout);

            DateTime onAirStartUtc;
            DateTime onAirEndUtc;
            string onAirTitle;
            string onAirType;
            string onAirSource;
            string transition;
            var overlays = new List<string>();

            if (channel.EmergencyOverrideActive)
            {
                onAirStartUtc = generatedUtc.AddMinutes(-1);
                onAirEndUtc = generatedUtc.AddMinutes(5);
                onAirTitle = "Emergency Override / Breaking News";
                onAirType = "Emergency";
                onAirSource = "Override";
                transition = "cut";
                overlays.Add("LIVE Bug");
                overlays.Add("Ticker");
            }
            else if (channel.ManualTakeoverActive)
            {
                onAirStartUtc = generatedUtc.AddMinutes(-2);
                onAirEndUtc = generatedUtc.AddMinutes(20);
                onAirTitle = String.IsNullOrEmpty(channel.CurrentManualTitle) ? "Manual Live Control" : channel.CurrentManualTitle;
                onAirType = liveEvent != null ? "Live" : "Manual";
                onAirSource = "Control Room";
                transition = "cut";
                overlays.Add("Lower Third");
            }
            else if (channel.LiveAssistEnabled && liveEvent != null)
            {
                onAirStartUtc = liveEvent.StartUtc;
                onAirEndUtc = liveEvent.EndUtc;
                onAirTitle = liveEvent.Title;
                onAirType = "Live";
                onAirSource = liveEvent.SourceProtocol;
                transition = "cut";
                overlays.AddRange(ResolveOverlayNames(state, liveEvent.OverlayTemplateIds));
            }
            else if (currentEntry != null)
            {
                onAirStartUtc = currentEntry.StartUtc;
                onAirEndUtc = currentEntry.StartUtc.AddSeconds(currentEntry.DurationSeconds);
                onAirTitle = currentEntry.Title;
                onAirType = assetMap.ContainsKey(currentEntry.AssetId) ? assetMap[currentEntry.AssetId].AssetType : "Scheduled";
                onAirSource = currentEntry.FixedStart ? "Fixed Start" : "Schedule";
                transition = currentEntry.Transition;

                if (assetMap.ContainsKey(currentEntry.AssetId) && assetMap[currentEntry.AssetId].Category == "Commercials")
                {
                    overlays.Add("Sponsor Bug");
                }
            }
            else
            {
                var fillerAsset = ResolveFillerAsset(state, channel, nowForPlayout);
                onAirStartUtc = generatedUtc.AddMinutes(-5);
                onAirEndUtc = generatedUtc.AddMinutes(10);
                onAirTitle = fillerAsset.Name;
                onAirType = "Filler";
                onAirSource = "Auto Filler";
                transition = "fade";
            }

            overlays.AddRange(ResolveOverlayNames(state, channel.ActiveOverlayTemplateIds));
            overlays = overlays.Distinct().ToList();

            var totalSeconds = Math.Max(1, (int)(onAirEndUtc - onAirStartUtc).TotalSeconds);
            var progressPercent = (int)Math.Min(100, Math.Max(0, ((generatedUtc - onAirStartUtc).TotalSeconds / totalSeconds) * 100));
            var alerts = BuildAlerts(channel, channelSchedule, generatedUtc);
            var analytics = BuildAnalytics(channel, poll, messages, onAirType, state.Campaigns.Where(item => item.ChannelId == channel.Id).ToList());
            var timeZone = ResolveTimeZone(channel.TimeZoneId);

            return new ChannelSnapshot
            {
                Id = channel.Id,
                Name = channel.Name,
                Slug = channel.Slug,
                Visibility = channel.Visibility,
                IsPremium = channel.IsPremium,
                ThemeColor = channel.ThemeColor,
                AccentColor = channel.AccentColor,
                BackgroundColor = channel.BackgroundColor,
                EraTemplate = channel.EraTemplate,
                TimeZoneLabel = timeZone.Id,
                LocalClock = TimeZoneInfo.ConvertTimeFromUtc(generatedUtc, timeZone).ToString("dd MMM yyyy HH:mm", CultureInfo.InvariantCulture),
                ManualTakeoverActive = channel.ManualTakeoverActive,
                LiveAssistEnabled = channel.LiveAssistEnabled,
                EmergencyOverrideActive = channel.EmergencyOverrideActive,
                FailoverActive = !channel.PrimaryOnline && channel.BackupOnline,
                DelaySeconds = channel.DelaySeconds,
                OnAirTitle = onAirTitle,
                OnAirType = onAirType,
                OnAirSource = onAirSource,
                StartUtc = ToIso(onAirStartUtc),
                EndUtc = ToIso(onAirEndUtc),
                ProgressPercent = progressPercent,
                CurrentTransition = transition,
                ActiveOverlays = overlays,
                Outputs = channel.Outputs,
                TimelineSlots = BuildTimeline(channelSchedule, assetMap, generatedUtc),
                UpcomingItems = channelSchedule.Where(item => item.StartUtc >= nowForPlayout).Take(8).Select(item => ToScheduleView(item, assetMap)).ToList(),
                Alerts = alerts,
                AsRunLogs = BuildAsRun(channelSchedule, assetMap, nowForPlayout, channel.DelaySeconds),
                Poll = ToPollView(poll),
                Analytics = analytics
            };
        }

        private static List<string> ResolveOverlayNames(PlatformState state, List<string> overlayIds)
        {
            if (overlayIds == null)
            {
                return new List<string>();
            }

            var nameMap = state.OverlayTemplates.ToDictionary(item => item.Id, item => item.Name);
            return overlayIds.Where(item => nameMap.ContainsKey(item)).Select(item => nameMap[item]).ToList();
        }

        private static MediaAsset ResolveFillerAsset(PlatformState state, ChannelDefinition channel, DateTime atUtc)
        {
            var fillers = state.MediaAssets.Where(item => item.IsFiller).OrderBy(item => item.Name).ToList();
            if (!fillers.Any())
            {
                return state.MediaAssets.First();
            }

            var seed = Math.Abs(channel.Id.GetHashCode()) + atUtc.Hour + atUtc.Minute;
            return fillers[seed % fillers.Count];
        }

        private static List<TimelineSlot> BuildTimeline(List<ScheduleEntry> channelSchedule, IDictionary<string, MediaAsset> assetMap, DateTime generatedUtc)
        {
            var start = new DateTime(generatedUtc.Year, generatedUtc.Month, generatedUtc.Day, generatedUtc.Hour, 0, 0, DateTimeKind.Utc);
            var slots = new List<TimelineSlot>();
            var cursor = start;

            for (var i = 0; i < 12; i++)
            {
                var next = cursor.AddHours(1);
                var entry = channelSchedule.FirstOrDefault(item => item.StartUtc < next && item.StartUtc.AddSeconds(item.DurationSeconds) > cursor);
                slots.Add(new TimelineSlot
                {
                    StartUtc = ToIso(cursor),
                    EndUtc = ToIso(next),
                    Label = cursor.ToString("HH:mm", CultureInfo.InvariantCulture),
                    ItemTitle = entry != null ? entry.Title : "Free / filler",
                    ItemType = entry != null && assetMap.ContainsKey(entry.AssetId) ? assetMap[entry.AssetId].AssetType : "Gap",
                    ScheduleEntryId = entry != null ? entry.Id : String.Empty,
                    IsCurrent = generatedUtc >= cursor && generatedUtc < next,
                    IsFixedStart = entry != null && entry.FixedStart
                });
                cursor = next;
            }

            return slots;
        }

        private static ScheduleView ToScheduleView(ScheduleEntry item, IDictionary<string, MediaAsset> assetMap)
        {
            var assetType = assetMap.ContainsKey(item.AssetId) ? assetMap[item.AssetId].AssetType : "Scheduled";
            return new ScheduleView
            {
                Id = item.Id,
                Title = item.Title,
                StartUtc = ToIso(item.StartUtc),
                EndUtc = ToIso(item.StartUtc.AddSeconds(item.DurationSeconds)),
                Transition = item.Transition,
                AssetType = assetType,
                FixedStart = item.FixedStart,
                IsLiveWindow = item.IsLiveWindow,
                Notes = item.Notes
            };
        }

        private static List<AsRunLogView> BuildAsRun(List<ScheduleEntry> schedule, IDictionary<string, MediaAsset> assetMap, DateTime nowForPlayout, int delaySeconds)
        {
            return schedule.Where(item => item.StartUtc <= nowForPlayout.AddHours(1))
                .OrderByDescending(item => item.StartUtc)
                .Take(6)
                .OrderBy(item => item.StartUtc)
                .Select(item => new AsRunLogView
                {
                    Title = item.Title,
                    ScheduledStartUtc = ToIso(item.StartUtc),
                    ActualStartUtc = ToIso(item.StartUtc.AddSeconds(delaySeconds)),
                    Status = item.StartUtc.AddSeconds(item.DurationSeconds) <= nowForPlayout ? "Played" : (item.StartUtc <= nowForPlayout ? "On Air" : "Queued"),
                    Source = assetMap.ContainsKey(item.AssetId) ? assetMap[item.AssetId].SourceFormat : "Signal"
                }).ToList();
        }

        private static PollView ToPollView(PollDefinition poll)
        {
            if (poll == null)
            {
                return null;
            }

            return new PollView
            {
                Id = poll.Id,
                Question = poll.Question,
                EndsUtc = ToIso(poll.EndsUtc),
                IsLive = poll.IsLive,
                Options = poll.Options
            };
        }

        private static AnalyticsView BuildAnalytics(ChannelDefinition channel, PollDefinition poll, List<ViewerMessage> messages, string onAirType, List<AdCampaign> campaigns)
        {
            var voteCount = poll != null ? poll.Options.Sum(item => item.Votes) : 0;
            var messageCount = messages.Count;
            var currentViewers = channel.Analytics.BaseAudience + (onAirType == "Live" ? 750 : 220) + (channel.IsPremium ? 180 : 90) + voteCount / 2 + (messageCount * 6);
            var peak = Math.Max(channel.Analytics.PeakAudience, currentViewers + 120);

            return new AnalyticsView
            {
                CurrentViewers = currentViewers,
                PeakViewers = peak,
                Subscribers = channel.Analytics.Subscribers,
                EngagementScore = Math.Round(channel.Analytics.EngagementScore + (voteCount * 0.02) + (messageCount * 0.11), 1),
                RevenueToday = campaigns.Sum(item => item.Revenue),
                PollVotes = voteCount,
                MessageCount = messageCount
            };
        }

        private static List<AlertNotice> BuildAlerts(ChannelDefinition channel, List<ScheduleEntry> schedule, DateTime generatedUtc)
        {
            var alerts = new List<AlertNotice>();

            if (!channel.PrimaryOnline && channel.BackupOnline)
            {
                alerts.Add(new AlertNotice { ChannelId = channel.Id, Severity = "Medium", Title = "Failover active", Detail = "Primary output is offline and backup simulation is carrying the channel." });
            }

            if (!channel.BackupOnline)
            {
                alerts.Add(new AlertNotice { ChannelId = channel.Id, Severity = "High", Title = "Backup unavailable", Detail = "The backup playout path is offline for this channel." });
            }

            if (!schedule.Any(item => item.StartUtc >= generatedUtc && item.StartUtc < generatedUtc.AddHours(2)))
            {
                alerts.Add(new AlertNotice { ChannelId = channel.Id, Severity = "Medium", Title = "Free time ahead", Detail = "There is unscheduled time inside the next two hours. Auto filler will be used unless you drop content into the grid." });
            }

            var ordered = schedule.OrderBy(item => item.StartUtc).ToList();
            for (var i = 0; i < ordered.Count - 1; i++)
            {
                var current = ordered[i];
                var next = ordered[i + 1];
                if (current.StartUtc.AddSeconds(current.DurationSeconds) > next.StartUtc)
                {
                    alerts.Add(new AlertNotice { ChannelId = channel.Id, Severity = "High", Title = "Schedule clash", Detail = "Two events overlap around " + current.StartUtc.ToString("HH:mm", CultureInfo.InvariantCulture) + " UTC." });
                    break;
                }
            }

            var fixedStartUpcoming = ordered.FirstOrDefault(item => item.FixedStart && item.StartUtc >= generatedUtc && item.StartUtc <= generatedUtc.AddHours(4));
            if (fixedStartUpcoming != null)
            {
                alerts.Add(new AlertNotice { ChannelId = channel.Id, Severity = "Low", Title = "Fixed start pending", Detail = fixedStartUpcoming.Title + " is locked for " + fixedStartUpcoming.StartUtc.ToString("HH:mm", CultureInfo.InvariantCulture) + " UTC." });
            }

            if (channel.DelaySeconds > 10)
            {
                alerts.Add(new AlertNotice { ChannelId = channel.Id, Severity = "Low", Title = "High delay configured", Detail = "Output delay is set to " + channel.DelaySeconds + " seconds." });
            }

            return alerts;
        }

        private static int SeverityRank(string severity)
        {
            if (String.Equals(severity, "High", StringComparison.OrdinalIgnoreCase))
            {
                return 3;
            }

            if (String.Equals(severity, "Medium", StringComparison.OrdinalIgnoreCase))
            {
                return 2;
            }

            return 1;
        }
    }
}
