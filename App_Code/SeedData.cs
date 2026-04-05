using System;
using System.Collections.Generic;
using System.Linq;

namespace VirtualTvPlatform
{
    public static class SeedData
    {
        public static PlatformState Create()
        {
            var utcNow = DateTime.UtcNow;
            var today = utcNow.Date;
            var assets = BuildAssets();
            var assetMap = assets.ToDictionary(a => a.Id, a => a);
            var channels = BuildChannels();
            var schedule = new List<ScheduleEntry>();

            SeedLoop(schedule, assetMap, "retro-wave", today, today.AddHours(24), new[]
            {
                "songs-vault",
                "retro-cartoons",
                "archive-doc",
                "game-night",
                "promo-block",
                "commercial-pod",
                "songs-vault",
                "retro-bumper"
            });

            SeedLoop(schedule, assetMap, "city-live", today, today.AddHours(24), new[]
            {
                "city-ident",
                "morning-news",
                "weather-loop",
                "sports-recap",
                "community-quiz",
                "archive-clip",
                "commercial-pod",
                "promo-block"
            });

            SeedLoop(schedule, assetMap, "prime-cinema", today, today.AddHours(18), new[]
            {
                "promo-block",
                "archive-doc",
                "commercial-pod",
                "city-gallery"
            });

            AddFixedStart(schedule, assetMap, "prime-cinema", "movie-skyline", today.AddHours(18), "fade", "Prime movie block");
            AddFixedStart(schedule, assetMap, "prime-cinema", "commercial-pod", today.AddHours(20), "cut", "Mid-roll sponsor pod");
            AddFixedStart(schedule, assetMap, "prime-cinema", "movie-arcade", today.AddHours(20).AddMinutes(2), "fade", "Second feature");
            AddFixedStart(schedule, assetMap, "prime-cinema", "late-movie", today.AddHours(22), "wipe", "Late show fixed start");

            return new PlatformState
            {
                PlatformName = "MeTVe",
                Version = "1.0",
                CreatedUtc = utcNow,
                LastUpdatedUtc = utcNow,
                SystemHealth = new SystemHealthState
                {
                    DatabaseOnline = true,
                    CloudSyncOnline = true,
                    PrimaryAutomationOnline = true,
                    BackupAutomationOnline = true,
                    DisasterRecoveryMode = false,
                    AlertsEnabled = true,
                    FailoverState = "Primary"
                },
                Channels = channels,
                MediaAssets = assets,
                Schedule = schedule.OrderBy(item => item.StartUtc).ToList(),
                LiveEvents = BuildLiveEvents(utcNow),
                OverlayTemplates = BuildOverlays(),
                ViewerMessages = BuildMessages(utcNow),
                Polls = BuildPolls(utcNow),
                Campaigns = BuildCampaigns(),
                Users = BuildUsers(),
                AuditLog = BuildAuditLog(utcNow),
                AutomationRules = BuildAutomationRules(),
                SyncJobs = BuildSyncJobs(utcNow)
            };
        }

        private static List<LiveEvent> BuildLiveEvents(DateTime utcNow)
        {
            return new List<LiveEvent>
            {
                new LiveEvent
                {
                    Id = "live-city-now",
                    ChannelId = "city-live",
                    Title = "City Live Plaza Feed",
                    StartUtc = utcNow.AddMinutes(-20),
                    EndUtc = utcNow.AddMinutes(45),
                    SourceProtocol = "WebRTC",
                    LowLatencyMode = true,
                    AudioMixEnabled = true,
                    AlertOperators = true,
                    Destinations = new List<string> { "YouTube", "VidLii", "RTMP Master" },
                    OverlayTemplateIds = new List<string> { "overlay-live-bug", "overlay-countdown" }
                },
                new LiveEvent
                {
                    Id = "retro-special",
                    ChannelId = "retro-wave",
                    Title = "Retro Request Hour",
                    StartUtc = utcNow.AddHours(2),
                    EndUtc = utcNow.AddHours(3),
                    SourceProtocol = "RTMP",
                    LowLatencyMode = false,
                    AudioMixEnabled = true,
                    AlertOperators = true,
                    Destinations = new List<string> { "HLS", "Retro Web Embed" },
                    OverlayTemplateIds = new List<string> { "overlay-lower-third" }
                }
            };
        }

        private static List<OverlayTemplate> BuildOverlays()
        {
            return new List<OverlayTemplate>
            {
                new OverlayTemplate { Id = "overlay-live-bug", Name = "LIVE Bug", TemplateType = "Animated Logo", Position = "Top Right", Layer = 5, Animation = "Pulse", TextTemplate = "LIVE", TriggerMode = "Auto", AutoTriggerRule = "OnLiveEvent" },
                new OverlayTemplate { Id = "overlay-lower-third", Name = "Lower Third", TemplateType = "Lower Third", Position = "Bottom Left", Layer = 6, Animation = "Slide", TextTemplate = "{title}", TriggerMode = "Manual", AutoTriggerRule = "None" },
                new OverlayTemplate { Id = "overlay-countdown", Name = "Countdown", TemplateType = "Countdown", Position = "Bottom Right", Layer = 4, Animation = "Tick", TextTemplate = "Up next in {minutes}m", TriggerMode = "Auto", AutoTriggerRule = "BeforeFixedStart" },
                new OverlayTemplate { Id = "overlay-sponsor", Name = "Sponsor Bug", TemplateType = "Promo", Position = "Top Left", Layer = 3, Animation = "Fade", TextTemplate = "Presented by Skyline Cola", TriggerMode = "Auto", AutoTriggerRule = "DuringCommercial" },
                new OverlayTemplate { Id = "overlay-ticker", Name = "Ticker", TemplateType = "Ticker", Position = "Bottom Full", Layer = 2, Animation = "Scroll", TextTemplate = "Breaking updates | Viewer dedications | Poll results", TriggerMode = "Manual", AutoTriggerRule = "None" }
            };
        }

        private static List<PollDefinition> BuildPolls(DateTime utcNow)
        {
            return new List<PollDefinition>
            {
                new PollDefinition
                {
                    Id = "poll-city-top-story",
                    ChannelId = "city-live",
                    Question = "Which topic should open tonight's bulletin?",
                    EndsUtc = utcNow.AddHours(2),
                    IsLive = true,
                    Options = new List<PollOption>
                    {
                        new PollOption { Id = "story-transit", Label = "Transit upgrades", Votes = 132 },
                        new PollOption { Id = "story-sports", Label = "Weekend sports", Votes = 88 },
                        new PollOption { Id = "story-tech", Label = "Creator tech expo", Votes = 104 }
                    }
                },
                new PollDefinition
                {
                    Id = "poll-retro-bumper",
                    ChannelId = "retro-wave",
                    Question = "Pick the next ident style",
                    EndsUtc = utcNow.AddHours(4),
                    IsLive = true,
                    Options = new List<PollOption>
                    {
                        new PollOption { Id = "ident-arcade", Label = "Arcade neon", Votes = 45 },
                        new PollOption { Id = "ident-vhs", Label = "VHS glitch", Votes = 51 }
                    }
                }
            };
        }

        private static List<ViewerMessage> BuildMessages(DateTime utcNow)
        {
            return new List<ViewerMessage>
            {
                new ViewerMessage { Id = "msg-1", ChannelId = "city-live", CreatedUtc = utcNow.AddMinutes(-4), UserName = "Mona", Text = "Shout-out to Studio B from Alexandria!", IsSms = true, Approved = true, BilledPremium = true, BillingAmount = 0.99m },
                new ViewerMessage { Id = "msg-2", ChannelId = "city-live", CreatedUtc = utcNow.AddMinutes(-2), UserName = "Karim", Text = "Vote tech expo. Great coverage today.", IsSms = false, Approved = true, BilledPremium = false, BillingAmount = 0m },
                new ViewerMessage { Id = "msg-3", ChannelId = "retro-wave", CreatedUtc = utcNow.AddMinutes(-11), UserName = "Nadia", Text = "Please play the VHS ident package next.", IsSms = true, Approved = true, BilledPremium = true, BillingAmount = 0.99m },
                new ViewerMessage { Id = "msg-4", ChannelId = "prime-cinema", CreatedUtc = utcNow.AddMinutes(-7), UserName = "Sam", Text = "Premium lounge unlocked for the late movie.", IsSms = false, Approved = true, BilledPremium = false, BillingAmount = 0m },
                new ViewerMessage { Id = "msg-5", ChannelId = "city-live", CreatedUtc = utcNow.AddMinutes(-1), UserName = "Filter", Text = "spam link removed", IsSms = false, Approved = false, BilledPremium = false, BillingAmount = 0m }
            };
        }

        private static List<AdCampaign> BuildCampaigns()
        {
            return new List<AdCampaign>
            {
                new AdCampaign { Id = "ad-1", ChannelId = "retro-wave", Name = "Retro Cola Spring", CampaignType = "Overlay", Sponsor = "Skyline Cola", Budget = 2500m, Revenue = 840m, Impressions = 18400, Status = "Active", PlacementRule = "During bumpers and songs" },
                new AdCampaign { Id = "ad-2", ChannelId = "city-live", Name = "Metro Mobile Live", CampaignType = "Pre-roll", Sponsor = "Metro Mobile", Budget = 6000m, Revenue = 2150m, Impressions = 44100, Status = "Active", PlacementRule = "Before live windows and clips" },
                new AdCampaign { Id = "ad-3", ChannelId = "prime-cinema", Name = "Cinema Club Premium", CampaignType = "Mid-roll", Sponsor = "Cinema Club", Budget = 7200m, Revenue = 3180m, Impressions = 16220, Status = "Optimizing", PlacementRule = "At fixed-start movie pods" }
            };
        }

        private static List<UserAccount> BuildUsers()
        {
            return new List<UserAccount>
            {
                new UserAccount { Id = "user-admin", DisplayName = "Master Control", Role = "Administrator", Scope = "Global", Active = true },
                new UserAccount { Id = "user-ops", DisplayName = "Channel Producer", Role = "Operator", Scope = "Retro / City", Active = true },
                new UserAccount { Id = "user-sales", DisplayName = "Ad Sales", Role = "Monetization", Scope = "Campaigns", Active = true },
                new UserAccount { Id = "user-mod", DisplayName = "Viewer Moderator", Role = "Moderator", Scope = "SMS + Chat", Active = true }
            };
        }

        private static List<AuditEntry> BuildAuditLog(DateTime utcNow)
        {
            return new List<AuditEntry>
            {
                new AuditEntry { Id = "audit-1", TimestampUtc = utcNow.AddMinutes(-35), UserName = "Master Control", Action = "Failover drill", Detail = "Backup automation confirmed online.", Severity = "Info" },
                new AuditEntry { Id = "audit-2", TimestampUtc = utcNow.AddMinutes(-14), UserName = "Channel Producer", Action = "Schedule update", Detail = "Inserted sponsor pod into prime movie block.", Severity = "Warning" },
                new AuditEntry { Id = "audit-3", TimestampUtc = utcNow.AddMinutes(-5), UserName = "Viewer Moderator", Action = "Message blocked", Detail = "Filtered viewer message with spam keyword.", Severity = "Warning" },
                new AuditEntry { Id = "audit-4", TimestampUtc = utcNow.AddMinutes(-2), UserName = "Master Control", Action = "Live assist ready", Detail = "City Live source switched to low-latency mix.", Severity = "Info" }
            };
        }

        private static List<AutomationRule> BuildAutomationRules()
        {
            return new List<AutomationRule>
            {
                new AutomationRule { Id = "auto-1", Name = "Gap Filler", Description = "Auto-fills unscheduled gaps with channel-specific bumpers, songs, and promos.", Status = "Active", Trigger = "Free slot detected", Outcome = "Schedule filler pod" },
                new AutomationRule { Id = "auto-2", Name = "Moderation Filter", Description = "Rule-based word filter for SMS, chat, and text-to-TV submissions.", Status = "Active", Trigger = "Inbound viewer text", Outcome = "Approve or hold for review" },
                new AutomationRule { Id = "auto-3", Name = "Highlight Cutter", Description = "Creates highlight markers from live-event timing and poll spikes without external AI services.", Status = "Monitoring", Trigger = "Live audience spike", Outcome = "Create archive clip marker" }
            };
        }

        private static List<SyncJob> BuildSyncJobs(DateTime utcNow)
        {
            return new List<SyncJob>
            {
                new SyncJob { Id = "sync-1", Name = "Archive Export", Direction = "Export", Platform = "Internet Archive", Status = "Queued", LastRunUtc = utcNow.AddHours(-8) },
                new SyncJob { Id = "sync-2", Name = "Promo Mirror", Direction = "Publish", Platform = "YouTube", Status = "Healthy", LastRunUtc = utcNow.AddMinutes(-42) },
                new SyncJob { Id = "sync-3", Name = "Clip Mirror", Direction = "Publish", Platform = "VidLii", Status = "Healthy", LastRunUtc = utcNow.AddMinutes(-18) }
            };
        }

        private static List<ChannelDefinition> BuildChannels()
        {
            return new List<ChannelDefinition>
            {
                new ChannelDefinition
                {
                    Id = "retro-wave",
                    Name = "RetroWave TV",
                    Slug = "retrowave-tv",
                    Description = "A branded nostalgia channel with music, idents, archive clips, and creator interactivity.",
                    Visibility = "Public",
                    IsPremium = false,
                    ThemeColor = "#1fd6d0",
                    AccentColor = "#ffbf3f",
                    BackgroundColor = "#12192d",
                    TimeZoneId = "UTC",
                    EraTemplate = "2003-2010",
                    LiveAssistEnabled = true,
                    ManualTakeoverActive = false,
                    EmergencyOverrideActive = false,
                    AutoFillerEnabled = true,
                    AutoTelevsionEnabled = true,
                    FailoverEnabled = true,
                    PrimaryOnline = true,
                    BackupOnline = true,
                    SafeAreaEnabled = true,
                    AspectRatioMode = "4:3",
                    VideoStandard = "PAL",
                    DelaySeconds = 7,
                    CurrentManualTitle = "Manual Music Mix",
                    BrandingLogo = "RETROWAVE",
                    SharedLibraryTags = new List<string> { "retro", "music", "idents" },
                    OperatorRoles = new List<string> { "Administrator", "Operator", "Moderator" },
                    ActiveOverlayTemplateIds = new List<string> { "overlay-ticker" },
                    Analytics = new ChannelAnalytics { BaseAudience = 980, PeakAudience = 1900, RevenueToday = 840m, Subscribers = 2400, EngagementScore = 71.4 },
                    Outputs = new List<OutputProfile>
                    {
                        new OutputProfile { Id = "out-r1", Name = "RTMP Master", Protocol = "RTMP", Target = "rtmp://uplink/retrowave", LowLatency = false, AdaptiveBitrate = true, Enabled = true, Resolution = "Full HD", AudioMode = "Stereo" },
                        new OutputProfile { Id = "out-r2", Name = "HLS Adaptive", Protocol = "HLS", Target = "https://edge/retrowave.m3u8", LowLatency = false, AdaptiveBitrate = true, Enabled = true, Resolution = "HD", AudioMode = "Stereo" },
                        new OutputProfile { Id = "out-r3", Name = "Studio NDI", Protocol = "NDI", Target = "Retrowave_NDI", LowLatency = true, AdaptiveBitrate = false, Enabled = true, Resolution = "UHD", AudioMode = "Stereo" }
                    }
                },
                new ChannelDefinition
                {
                    Id = "city-live",
                    Name = "CityLive 24",
                    Slug = "citylive-24",
                    Description = "A rolling live and scheduled channel with alerts, poll overlays, and low-latency social simulcasting.",
                    Visibility = "Public",
                    IsPremium = false,
                    ThemeColor = "#6f7eff",
                    AccentColor = "#ff6f5e",
                    BackgroundColor = "#111623",
                    TimeZoneId = "UTC",
                    EraTemplate = "2011-2020",
                    LiveAssistEnabled = true,
                    ManualTakeoverActive = false,
                    EmergencyOverrideActive = false,
                    AutoFillerEnabled = true,
                    AutoTelevsionEnabled = false,
                    FailoverEnabled = true,
                    PrimaryOnline = true,
                    BackupOnline = true,
                    SafeAreaEnabled = true,
                    AspectRatioMode = "16:9",
                    VideoStandard = "NTSC",
                    DelaySeconds = 3,
                    CurrentManualTitle = "Studio Live Desk",
                    BrandingLogo = "CITYLIVE",
                    SharedLibraryTags = new List<string> { "news", "live", "events" },
                    OperatorRoles = new List<string> { "Administrator", "Operator", "Moderator", "Monetization" },
                    ActiveOverlayTemplateIds = new List<string> { "overlay-ticker", "overlay-live-bug" },
                    Analytics = new ChannelAnalytics { BaseAudience = 1550, PeakAudience = 3200, RevenueToday = 2150m, Subscribers = 4100, EngagementScore = 84.1 },
                    Outputs = new List<OutputProfile>
                    {
                        new OutputProfile { Id = "out-c1", Name = "Low-Latency WebRTC", Protocol = "WebRTC", Target = "wss://edge/citylive", LowLatency = true, AdaptiveBitrate = true, Enabled = true, Resolution = "HD", AudioMode = "Stereo" },
                        new OutputProfile { Id = "out-c2", Name = "YouTube Live", Protocol = "RTMP", Target = "YouTube Simulcast", LowLatency = true, AdaptiveBitrate = true, Enabled = true, Resolution = "Full HD", AudioMode = "Stereo" },
                        new OutputProfile { Id = "out-c3", Name = "VidLii Mirror", Protocol = "RTMP", Target = "VidLii Mirror", LowLatency = false, AdaptiveBitrate = false, Enabled = true, Resolution = "SD", AudioMode = "Stereo" }
                    }
                },
                new ChannelDefinition
                {
                    Id = "prime-cinema",
                    Name = "Prime Cinema",
                    Slug = "prime-cinema",
                    Description = "A premium movie service with fixed-start playout, sponsor pods, and subscriber analytics.",
                    Visibility = "Premium",
                    IsPremium = true,
                    ThemeColor = "#ffb648",
                    AccentColor = "#ff6d48",
                    BackgroundColor = "#1a1310",
                    TimeZoneId = "UTC",
                    EraTemplate = "2011-2020",
                    LiveAssistEnabled = false,
                    ManualTakeoverActive = false,
                    EmergencyOverrideActive = false,
                    AutoFillerEnabled = true,
                    AutoTelevsionEnabled = false,
                    FailoverEnabled = true,
                    PrimaryOnline = true,
                    BackupOnline = false,
                    SafeAreaEnabled = true,
                    AspectRatioMode = "Letterbox",
                    VideoStandard = "PAL",
                    DelaySeconds = 12,
                    CurrentManualTitle = "Premium Intermission",
                    BrandingLogo = "PRIME CINEMA",
                    SharedLibraryTags = new List<string> { "movies", "premium", "archive" },
                    OperatorRoles = new List<string> { "Administrator", "Operator", "Monetization" },
                    ActiveOverlayTemplateIds = new List<string> { "overlay-sponsor" },
                    Analytics = new ChannelAnalytics { BaseAudience = 1225, PeakAudience = 2800, RevenueToday = 3180m, Subscribers = 6200, EngagementScore = 68.8 },
                    Outputs = new List<OutputProfile>
                    {
                        new OutputProfile { Id = "out-p1", Name = "Premium HLS", Protocol = "HLS", Target = "https://edge/primecinema.m3u8", LowLatency = false, AdaptiveBitrate = true, Enabled = true, Resolution = "UHD", AudioMode = "5.1" },
                        new OutputProfile { Id = "out-p2", Name = "SRT Uplink", Protocol = "SRT", Target = "srt://uplink/prime", LowLatency = true, AdaptiveBitrate = false, Enabled = true, Resolution = "Full HD", AudioMode = "Stereo" },
                        new OutputProfile { Id = "out-p3", Name = "Satellite Ready", Protocol = "UDP", Target = "udp://satellite/prime", LowLatency = false, AdaptiveBitrate = false, Enabled = true, Resolution = "HD", AudioMode = "Stereo" }
                    }
                }
            };
        }

        private static List<MediaAsset> BuildAssets()
        {
            return new List<MediaAsset>
            {
                Asset("retro-bumper", "Retro Neon Bumper", "Bumpers", "Bumper", "MP4", "HD", 20, true, false, true, "Ready", "Internal", "NEON 20", new[] { "retro", "ident", "transition" }),
                Asset("songs-vault", "Synthwave Vault", "Songs", "Music Block", "MKV", "Full HD", 2700, true, false, true, "Ready", "Internal", "MUSIC 45", new[] { "music", "shuffle", "night" }),
                Asset("retro-cartoons", "Retro Cartoons Block", "Shows", "Series", "AVI", "SD", 1800, false, false, false, "Ready", "Internet Archive", "CARTOONS", new[] { "kids", "archive", "retro" }),
                Asset("archive-doc", "Archive Documentary", "Archive", "Documentary", "MPEG-2", "HD", 3600, false, false, true, "Ready", "Internet Archive", "DOC 60", new[] { "archive", "history", "feature" }),
                Asset("game-night", "Game Night Challenge", "Games", "Show", "MOV", "HD", 2700, false, false, false, "Ready", "Internal", "GAME 45", new[] { "games", "interactive", "quiz" }),
                Asset("morning-news", "Morning News Wheel", "Shows", "News", "TS", "Full HD", 1800, false, false, false, "Ready", "Internal", "NEWS 30", new[] { "news", "bulletin", "live-assist" }),
                Asset("weather-loop", "Weather Loop", "Images", "Weather", "WebM", "HD", 300, true, false, false, "Ready", "Internal", "WX 5", new[] { "weather", "graphics", "filler" }),
                Asset("sports-recap", "Sports Recap", "Shows", "Highlights", "MP4", "HD", 1500, false, false, false, "Ready", "YouTube", "SPORTS 25", new[] { "sports", "recap", "highlights" }),
                Asset("community-quiz", "Community Quiz Hour", "Shows", "Quiz", "MP4", "Full HD", 1800, false, false, false, "Ready", "Internal", "QUIZ 30", new[] { "quiz", "poll", "live" }),
                Asset("archive-clip", "Archive City Clip", "Archive", "Clip", "AVI", "SD", 900, false, false, true, "Ready", "VidLii", "CLIP 15", new[] { "archive", "city", "clip" }),
                Asset("commercial-pod", "Commercial Pod", "Commercials", "Ad Break", "MP4", "HD", 120, true, false, true, "Ready", "Internal", "ADS 2", new[] { "ads", "sponsor", "monetization" }),
                Asset("promo-block", "Promo Carousel", "Promos", "Promo", "MOV", "HD", 60, true, false, true, "Ready", "Internal", "PROMO 1", new[] { "promo", "filler", "brand" }),
                Asset("city-ident", "City Ident Package", "Idents", "Ident", "WebM", "HD", 15, true, false, true, "Ready", "Internal", "IDENT 15", new[] { "ident", "city", "branding" }),
                Asset("city-gallery", "Still Gallery Loop", "Images", "Image Reel", "MP4", "UHD", 600, true, false, true, "Ready", "Internal", "STILLS 10", new[] { "images", "gallery", "safe-area" }),
                Asset("movie-skyline", "Skyline After Dark", "Movies", "Movie", "MKV", "UHD", 7200, false, true, false, "Ready", "Internal", "MOVIE A", new[] { "movie", "premium", "fixed-start" }),
                Asset("movie-arcade", "Arcade City", "Movies", "Movie", "TS", "Full HD", 6480, false, true, false, "Ready", "Internal", "MOVIE B", new[] { "movie", "night", "fixed-start" }),
                Asset("late-movie", "Last Train Home", "Movies", "Movie", "MPEG-2", "HD", 5400, false, true, false, "Ready", "Internal", "MOVIE C", new[] { "movie", "late-show", "fixed-start" }),
                Asset("breaking-slate", "Breaking News Slate", "Flash content", "Emergency", "MP4", "HD", 60, true, false, true, "Ready", "Internal", "BREAKING", new[] { "breaking", "override", "urgent" })
            };
        }

        private static MediaAsset Asset(string id, string name, string category, string assetType, string sourceFormat, string resolution, int durationSeconds, bool filler, bool fixedStartOnly, bool sharedLibrary, string status, string externalSource, string previewLabel, IEnumerable<string> tags)
        {
            return new MediaAsset
            {
                Id = id,
                Name = name,
                Category = category,
                AssetType = assetType,
                SourceFormat = sourceFormat,
                Resolution = resolution,
                DurationSeconds = durationSeconds,
                IsFiller = filler,
                FixedStartOnly = fixedStartOnly,
                SharedLibrary = sharedLibrary,
                Status = status,
                ExternalSource = externalSource,
                PreviewLabel = previewLabel,
                Tags = new List<string>(tags),
                AudioTracks = new List<string> { "Main", "Alt" },
                SubtitleLanguages = new List<string> { "EN", "AR" },
                Versions = new List<MediaVersion>
                {
                    new MediaVersion { Number = 1, CreatedUtc = DateTime.UtcNow.AddDays(-14), Notes = "Ingested master" },
                    new MediaVersion { Number = 2, CreatedUtc = DateTime.UtcNow.AddDays(-2), Notes = "Proxy and captions synced" }
                }
            };
        }

        private static void SeedLoop(List<ScheduleEntry> schedule, IDictionary<string, MediaAsset> assetMap, string channelId, DateTime startUtc, DateTime endUtc, string[] sequence)
        {
            var cursor = startUtc;
            var index = 0;
            while (cursor < endUtc)
            {
                var assetId = sequence[index % sequence.Length];
                AddEntry(schedule, assetMap, channelId, assetId, cursor, index % 3 == 0 ? "cut" : (index % 3 == 1 ? "fade" : "wipe"), false, false, "Auto", "Loop seeded content");
                cursor = cursor.AddSeconds(assetMap[assetId].DurationSeconds);
                index++;
            }
        }

        private static void AddFixedStart(List<ScheduleEntry> schedule, IDictionary<string, MediaAsset> assetMap, string channelId, string assetId, DateTime startUtc, string transition, string notes)
        {
            AddEntry(schedule, assetMap, channelId, assetId, startUtc, transition, true, false, "Fixed Start", notes);
        }

        private static void AddEntry(List<ScheduleEntry> schedule, IDictionary<string, MediaAsset> assetMap, string channelId, string assetId, DateTime startUtc, string transition, bool fixedStart, bool isLiveWindow, string group, string notes)
        {
            var asset = assetMap[assetId];
            schedule.Add(new ScheduleEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                ChannelId = channelId,
                AssetId = assetId,
                Title = asset.Name,
                StartUtc = startUtc,
                DurationSeconds = asset.DurationSeconds,
                Transition = transition,
                FixedStart = fixedStart,
                IsLiveWindow = isLiveWindow,
                LockedAfterPublish = fixedStart,
                PlaylistGroup = group,
                Notes = notes
            });
        }
    }
}
