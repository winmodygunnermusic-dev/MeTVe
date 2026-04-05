using System;
using System.Collections.Generic;

namespace VirtualTvPlatform
{
    [Serializable]
    public class PlatformState
    {
        public string PlatformName { get; set; }
        public string Version { get; set; }
        public DateTime CreatedUtc { get; set; }
        public DateTime LastUpdatedUtc { get; set; }
        public SystemHealthState SystemHealth { get; set; }
        public List<ChannelDefinition> Channels { get; set; }
        public List<MediaAsset> MediaAssets { get; set; }
        public List<ScheduleEntry> Schedule { get; set; }
        public List<LiveEvent> LiveEvents { get; set; }
        public List<OverlayTemplate> OverlayTemplates { get; set; }
        public List<ViewerMessage> ViewerMessages { get; set; }
        public List<PollDefinition> Polls { get; set; }
        public List<AdCampaign> Campaigns { get; set; }
        public List<UserAccount> Users { get; set; }
        public List<AuditEntry> AuditLog { get; set; }
        public List<AutomationRule> AutomationRules { get; set; }
        public List<SyncJob> SyncJobs { get; set; }
    }

    [Serializable]
    public class ChannelDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public string Visibility { get; set; }
        public bool IsPremium { get; set; }
        public string ThemeColor { get; set; }
        public string AccentColor { get; set; }
        public string BackgroundColor { get; set; }
        public string TimeZoneId { get; set; }
        public string EraTemplate { get; set; }
        public bool LiveAssistEnabled { get; set; }
        public bool ManualTakeoverActive { get; set; }
        public bool EmergencyOverrideActive { get; set; }
        public bool AutoFillerEnabled { get; set; }
        public bool AutoTelevsionEnabled { get; set; }
        public bool FailoverEnabled { get; set; }
        public bool PrimaryOnline { get; set; }
        public bool BackupOnline { get; set; }
        public bool SafeAreaEnabled { get; set; }
        public string AspectRatioMode { get; set; }
        public string VideoStandard { get; set; }
        public int DelaySeconds { get; set; }
        public string CurrentManualTitle { get; set; }
        public string BrandingLogo { get; set; }
        public List<string> SharedLibraryTags { get; set; }
        public List<string> OperatorRoles { get; set; }
        public List<OutputProfile> Outputs { get; set; }
        public ChannelAnalytics Analytics { get; set; }
        public List<string> ActiveOverlayTemplateIds { get; set; }
    }

    [Serializable]
    public class OutputProfile
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Protocol { get; set; }
        public string Target { get; set; }
        public bool LowLatency { get; set; }
        public bool AdaptiveBitrate { get; set; }
        public bool Enabled { get; set; }
        public string Resolution { get; set; }
        public string AudioMode { get; set; }
    }

    [Serializable]
    public class ChannelAnalytics
    {
        public int BaseAudience { get; set; }
        public int PeakAudience { get; set; }
        public decimal RevenueToday { get; set; }
        public int Subscribers { get; set; }
        public double EngagementScore { get; set; }
    }

    [Serializable]
    public class MediaAsset
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string AssetType { get; set; }
        public string SourceFormat { get; set; }
        public string Resolution { get; set; }
        public int DurationSeconds { get; set; }
        public bool IsFiller { get; set; }
        public bool FixedStartOnly { get; set; }
        public bool SharedLibrary { get; set; }
        public string Status { get; set; }
        public string ExternalSource { get; set; }
        public string PreviewLabel { get; set; }
        public List<string> Tags { get; set; }
        public List<string> AudioTracks { get; set; }
        public List<string> SubtitleLanguages { get; set; }
        public List<MediaVersion> Versions { get; set; }
    }

    [Serializable]
    public class MediaVersion
    {
        public int Number { get; set; }
        public DateTime CreatedUtc { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class ScheduleEntry
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string AssetId { get; set; }
        public string Title { get; set; }
        public DateTime StartUtc { get; set; }
        public int DurationSeconds { get; set; }
        public string Transition { get; set; }
        public bool FixedStart { get; set; }
        public bool IsLiveWindow { get; set; }
        public bool LockedAfterPublish { get; set; }
        public string PlaylistGroup { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class LiveEvent
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Title { get; set; }
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public string SourceProtocol { get; set; }
        public bool LowLatencyMode { get; set; }
        public bool AudioMixEnabled { get; set; }
        public bool AlertOperators { get; set; }
        public List<string> Destinations { get; set; }
        public List<string> OverlayTemplateIds { get; set; }
    }

    [Serializable]
    public class OverlayTemplate
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string TemplateType { get; set; }
        public string Position { get; set; }
        public int Layer { get; set; }
        public string Animation { get; set; }
        public string TextTemplate { get; set; }
        public string TriggerMode { get; set; }
        public string AutoTriggerRule { get; set; }
    }

    [Serializable]
    public class ViewerMessage
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public DateTime CreatedUtc { get; set; }
        public string UserName { get; set; }
        public string Text { get; set; }
        public bool IsSms { get; set; }
        public bool Approved { get; set; }
        public bool BilledPremium { get; set; }
        public decimal BillingAmount { get; set; }
    }

    [Serializable]
    public class PollDefinition
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Question { get; set; }
        public DateTime EndsUtc { get; set; }
        public bool IsLive { get; set; }
        public List<PollOption> Options { get; set; }
    }

    [Serializable]
    public class PollOption
    {
        public string Id { get; set; }
        public string Label { get; set; }
        public int Votes { get; set; }
    }

    [Serializable]
    public class AdCampaign
    {
        public string Id { get; set; }
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string CampaignType { get; set; }
        public string Sponsor { get; set; }
        public decimal Budget { get; set; }
        public decimal Revenue { get; set; }
        public int Impressions { get; set; }
        public string Status { get; set; }
        public string PlacementRule { get; set; }
    }

    [Serializable]
    public class UserAccount
    {
        public string Id { get; set; }
        public string DisplayName { get; set; }
        public string Role { get; set; }
        public string Scope { get; set; }
        public bool Active { get; set; }
    }

    [Serializable]
    public class AuditEntry
    {
        public string Id { get; set; }
        public DateTime TimestampUtc { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }
        public string Detail { get; set; }
        public string Severity { get; set; }
    }

    [Serializable]
    public class AutomationRule
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Trigger { get; set; }
        public string Outcome { get; set; }
    }

    [Serializable]
    public class SyncJob
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Direction { get; set; }
        public string Platform { get; set; }
        public string Status { get; set; }
        public DateTime LastRunUtc { get; set; }
    }

    [Serializable]
    public class SystemHealthState
    {
        public bool DatabaseOnline { get; set; }
        public bool CloudSyncOnline { get; set; }
        public bool PrimaryAutomationOnline { get; set; }
        public bool BackupAutomationOnline { get; set; }
        public bool DisasterRecoveryMode { get; set; }
        public bool AlertsEnabled { get; set; }
        public string FailoverState { get; set; }
    }

    [Serializable]
    public class DashboardSnapshot
    {
        public string GeneratedUtc { get; set; }
        public PlatformSummary Summary { get; set; }
        public SystemHealthState SystemHealth { get; set; }
        public LibrarySnapshot Library { get; set; }
        public List<ChannelSnapshot> Channels { get; set; }
        public List<AlertNotice> Alerts { get; set; }
        public List<AuditView> AuditLog { get; set; }
        public List<CampaignView> Campaigns { get; set; }
        public List<UserAccount> Users { get; set; }
        public List<AutomationRule> AutomationRules { get; set; }
        public List<SyncJobView> SyncJobs { get; set; }
    }

    [Serializable]
    public class ViewerSnapshot
    {
        public string GeneratedUtc { get; set; }
        public ChannelSnapshot Channel { get; set; }
        public List<MessageView> Messages { get; set; }
        public PollView Poll { get; set; }
        public List<ScheduleView> Upcoming { get; set; }
    }

    [Serializable]
    public class PlatformSummary
    {
        public int ChannelCount { get; set; }
        public int LiveChannelCount { get; set; }
        public int AssetCount { get; set; }
        public int ScheduledHours { get; set; }
        public int ActiveAlerts { get; set; }
        public int ViewerCount { get; set; }
        public decimal RevenueToday { get; set; }
    }

    [Serializable]
    public class LibrarySnapshot
    {
        public int AssetCount { get; set; }
        public int SharedCount { get; set; }
        public int ChannelSpecificCount { get; set; }
        public int VersionedAssets { get; set; }
        public List<BucketCount> ByType { get; set; }
        public List<BucketCount> ByCategory { get; set; }
        public List<MediaAssetView> Assets { get; set; }
    }

    [Serializable]
    public class BucketCount
    {
        public string Label { get; set; }
        public int Count { get; set; }
    }

    [Serializable]
    public class ChannelSnapshot
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Visibility { get; set; }
        public bool IsPremium { get; set; }
        public string ThemeColor { get; set; }
        public string AccentColor { get; set; }
        public string BackgroundColor { get; set; }
        public string EraTemplate { get; set; }
        public string TimeZoneLabel { get; set; }
        public string LocalClock { get; set; }
        public bool ManualTakeoverActive { get; set; }
        public bool LiveAssistEnabled { get; set; }
        public bool EmergencyOverrideActive { get; set; }
        public bool FailoverActive { get; set; }
        public int DelaySeconds { get; set; }
        public string OnAirTitle { get; set; }
        public string OnAirType { get; set; }
        public string OnAirSource { get; set; }
        public string StartUtc { get; set; }
        public string EndUtc { get; set; }
        public int ProgressPercent { get; set; }
        public string CurrentTransition { get; set; }
        public List<string> ActiveOverlays { get; set; }
        public List<OutputProfile> Outputs { get; set; }
        public List<TimelineSlot> TimelineSlots { get; set; }
        public List<ScheduleView> UpcomingItems { get; set; }
        public List<AlertNotice> Alerts { get; set; }
        public List<AsRunLogView> AsRunLogs { get; set; }
        public PollView Poll { get; set; }
        public AnalyticsView Analytics { get; set; }
    }

    [Serializable]
    public class TimelineSlot
    {
        public string StartUtc { get; set; }
        public string EndUtc { get; set; }
        public string Label { get; set; }
        public string ItemTitle { get; set; }
        public string ItemType { get; set; }
        public string ScheduleEntryId { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsFixedStart { get; set; }
    }

    [Serializable]
    public class ScheduleView
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string StartUtc { get; set; }
        public string EndUtc { get; set; }
        public string Transition { get; set; }
        public string AssetType { get; set; }
        public bool FixedStart { get; set; }
        public bool IsLiveWindow { get; set; }
        public string Notes { get; set; }
    }

    [Serializable]
    public class AsRunLogView
    {
        public string Title { get; set; }
        public string ScheduledStartUtc { get; set; }
        public string ActualStartUtc { get; set; }
        public string Status { get; set; }
        public string Source { get; set; }
    }

    [Serializable]
    public class AnalyticsView
    {
        public int CurrentViewers { get; set; }
        public int PeakViewers { get; set; }
        public int Subscribers { get; set; }
        public double EngagementScore { get; set; }
        public decimal RevenueToday { get; set; }
        public int PollVotes { get; set; }
        public int MessageCount { get; set; }
    }

    [Serializable]
    public class AlertNotice
    {
        public string ChannelId { get; set; }
        public string Severity { get; set; }
        public string Title { get; set; }
        public string Detail { get; set; }
    }

    [Serializable]
    public class AuditView
    {
        public string TimestampUtc { get; set; }
        public string UserName { get; set; }
        public string Action { get; set; }
        public string Detail { get; set; }
        public string Severity { get; set; }
    }

    [Serializable]
    public class CampaignView
    {
        public string ChannelId { get; set; }
        public string Name { get; set; }
        public string Sponsor { get; set; }
        public string Status { get; set; }
        public string CampaignType { get; set; }
        public decimal Revenue { get; set; }
        public int Impressions { get; set; }
        public string PlacementRule { get; set; }
    }

    [Serializable]
    public class SyncJobView
    {
        public string Name { get; set; }
        public string Platform { get; set; }
        public string Direction { get; set; }
        public string Status { get; set; }
        public string LastRunUtc { get; set; }
    }

    [Serializable]
    public class PollView
    {
        public string Id { get; set; }
        public string Question { get; set; }
        public string EndsUtc { get; set; }
        public bool IsLive { get; set; }
        public List<PollOption> Options { get; set; }
    }

    [Serializable]
    public class MessageView
    {
        public string UserName { get; set; }
        public string Text { get; set; }
        public string CreatedUtc { get; set; }
        public bool IsSms { get; set; }
        public bool BilledPremium { get; set; }
    }

    [Serializable]
    public class MediaAssetView
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string AssetType { get; set; }
        public string Resolution { get; set; }
        public int DurationSeconds { get; set; }
        public string SourceFormat { get; set; }
        public string Status { get; set; }
        public string ExternalSource { get; set; }
        public string PreviewLabel { get; set; }
        public List<string> Tags { get; set; }
    }
}
