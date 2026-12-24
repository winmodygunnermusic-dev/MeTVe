/* MeTVe database schema v1. Run in the target database before configuring SQL mode. */
IF OBJECT_ID('dbo.PlatformStateStore','U') IS NULL
 CREATE TABLE dbo.PlatformStateStore(StateKey nvarchar(32) NOT NULL PRIMARY KEY,StateJson nvarchar(max) NOT NULL,UpdatedUtc datetime2(0) NOT NULL);
GO
IF TYPE_ID('dbo.ChannelIdList') IS NULL EXEC('CREATE TYPE dbo.ChannelIdList AS TABLE(ChannelId nvarchar(32) NOT NULL PRIMARY KEY)');
GO
IF OBJECT_ID('dbo.Channels','U') IS NULL
BEGIN
 CREATE TABLE dbo.Channels(ChannelId nvarchar(32) NOT NULL PRIMARY KEY,Name nvarchar(60) NOT NULL,Slug nvarchar(80) NOT NULL,Description nvarchar(1000) NULL,Visibility nvarchar(20) NOT NULL DEFAULT('Private'),IsPremium bit NOT NULL DEFAULT(0),TimeZoneId nvarchar(100) NOT NULL DEFAULT('UTC'),AspectRatioMode nvarchar(20) NULL,EraTemplate nvarchar(30) NULL,BrandingLogo nvarchar(200) NULL,IsActive bit NOT NULL DEFAULT(1),CreatedUtc datetime2(0) NOT NULL,UpdatedUtc datetime2(0) NOT NULL,CONSTRAINT UQ_Channels_Name UNIQUE(Name),CONSTRAINT UQ_Channels_Slug UNIQUE(Slug));
 CREATE INDEX IX_Channels_Active_Name ON dbo.Channels(IsActive,Name);
END;
GO
IF OBJECT_ID('dbo.Roles','U') IS NULL CREATE TABLE dbo.Roles(RoleId int IDENTITY PRIMARY KEY,Name nvarchar(40) NOT NULL UNIQUE,Description nvarchar(250) NULL);
GO
IF OBJECT_ID('dbo.Users','U') IS NULL CREATE TABLE dbo.Users(UserId uniqueidentifier PRIMARY KEY,UserName nvarchar(100) NOT NULL UNIQUE,Email nvarchar(254) NOT NULL UNIQUE,PasswordHash nvarchar(500) NOT NULL,IsActive bit NOT NULL DEFAULT(1),CreatedUtc datetime2(0) NOT NULL,LastLoginUtc datetime2(0) NULL);
GO
IF OBJECT_ID('dbo.UserRoles','U') IS NULL CREATE TABLE dbo.UserRoles(UserId uniqueidentifier NOT NULL,RoleId int NOT NULL,PRIMARY KEY(UserId,RoleId),FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE,FOREIGN KEY(RoleId) REFERENCES dbo.Roles(RoleId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.UserSessions','U') IS NULL CREATE TABLE dbo.UserSessions(SessionId nvarchar(128) PRIMARY KEY,UserId uniqueidentifier NOT NULL,CreatedUtc datetime2(0) NOT NULL,ExpiresUtc datetime2(0) NOT NULL,LastSeenUtc datetime2(0) NOT NULL,FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.ChannelSettings','U') IS NULL CREATE TABLE dbo.ChannelSettings(ChannelId nvarchar(32) PRIMARY KEY,SettingsJson nvarchar(max) NOT NULL,UpdatedUtc datetime2(0) NOT NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.MediaCategories','U') IS NULL CREATE TABLE dbo.MediaCategories(CategoryId int IDENTITY PRIMARY KEY,Name nvarchar(80) NOT NULL UNIQUE,ParentCategoryId int NULL,FOREIGN KEY(ParentCategoryId) REFERENCES dbo.MediaCategories(CategoryId));
GO
IF OBJECT_ID('dbo.MediaFiles','U') IS NULL CREATE TABLE dbo.MediaFiles(MediaId uniqueidentifier PRIMARY KEY,CategoryId int NULL,FileName nvarchar(260) NOT NULL,StorageKey nvarchar(500) NOT NULL UNIQUE,MimeType nvarchar(100) NULL,FileSize bigint NOT NULL,DurationSeconds decimal(12,3) NULL,Sha256 char(64) NULL,Status nvarchar(30) NOT NULL,CreatedUtc datetime2(0) NOT NULL,FOREIGN KEY(CategoryId) REFERENCES dbo.MediaCategories(CategoryId));
GO
IF OBJECT_ID('dbo.MediaMetadata','U') IS NULL CREATE TABLE dbo.MediaMetadata(MediaId uniqueidentifier PRIMARY KEY,MetadataJson nvarchar(max) NOT NULL,UpdatedUtc datetime2(0) NOT NULL,FOREIGN KEY(MediaId) REFERENCES dbo.MediaFiles(MediaId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.Playlists','U') IS NULL CREATE TABLE dbo.Playlists(PlaylistId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,Name nvarchar(120) NOT NULL,Mode nvarchar(20) NOT NULL,IsActive bit NOT NULL DEFAULT(0),CreatedUtc datetime2(0) NOT NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.PlaylistItems','U') IS NULL CREATE TABLE dbo.PlaylistItems(PlaylistItemId uniqueidentifier PRIMARY KEY,PlaylistId uniqueidentifier NOT NULL,MediaId uniqueidentifier NULL,Position int NOT NULL,DurationSeconds decimal(12,3) NULL,FOREIGN KEY(PlaylistId) REFERENCES dbo.Playlists(PlaylistId) ON DELETE CASCADE,FOREIGN KEY(MediaId) REFERENCES dbo.MediaFiles(MediaId));
GO
IF OBJECT_ID('dbo.Schedules','U') IS NULL CREATE TABLE dbo.Schedules(ScheduleId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,Name nvarchar(120) NOT NULL,TimeZoneId nvarchar(100) NOT NULL,PublishedUtc datetime2(0) NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.ScheduleBlocks','U') IS NULL CREATE TABLE dbo.ScheduleBlocks(BlockId uniqueidentifier PRIMARY KEY,ScheduleId uniqueidentifier NOT NULL,PlaylistItemId uniqueidentifier NULL,MediaId uniqueidentifier NULL,StartUtc datetime2(3) NOT NULL,EndUtc datetime2(3) NOT NULL,IsFixedStart bit NOT NULL DEFAULT(0),CHECK(EndUtc>StartUtc),FOREIGN KEY(ScheduleId) REFERENCES dbo.Schedules(ScheduleId) ON DELETE CASCADE,FOREIGN KEY(MediaId) REFERENCES dbo.MediaFiles(MediaId));
GO
IF OBJECT_ID('dbo.BroadcastSessions','U') IS NULL CREATE TABLE dbo.BroadcastSessions(BroadcastSessionId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,Mode nvarchar(20) NOT NULL,StartedUtc datetime2(3) NOT NULL,EndedUtc datetime2(3) NULL,Status nvarchar(30) NOT NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.StreamConfigurations','U') IS NULL CREATE TABLE dbo.StreamConfigurations(StreamConfigurationId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,InputProtocol nvarchar(20) NULL,InputUrl nvarchar(1000) NULL,OutputProtocol nvarchar(20) NOT NULL,OutputUrl nvarchar(1000) NULL,SettingsJson nvarchar(max) NULL,IsEnabled bit NOT NULL DEFAULT(0),FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.StreamHealthLogs','U') IS NULL CREATE TABLE dbo.StreamHealthLogs(StreamHealthLogId bigint IDENTITY PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,CheckedUtc datetime2(3) NOT NULL,IsHealthy bit NOT NULL,Details nvarchar(1000) NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.AsRunLogs','U') IS NULL CREATE TABLE dbo.AsRunLogs(AsRunLogId bigint IDENTITY PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,MediaId uniqueidentifier NULL,ProgramTitle nvarchar(250) NOT NULL,StartUtc datetime2(3) NOT NULL,EndUtc datetime2(3) NULL,Status nvarchar(30) NOT NULL,ErrorText nvarchar(1000) NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.EPGPrograms','U') IS NULL CREATE TABLE dbo.EPGPrograms(EPGProgramId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,MediaId uniqueidentifier NULL,Title nvarchar(250) NOT NULL,Description nvarchar(2000) NULL,Category nvarchar(80) NULL,StartUtc datetime2(3) NOT NULL,EndUtc datetime2(3) NOT NULL,ThumbnailKey nvarchar(500) NULL,CHECK(EndUtc>StartUtc),FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.GraphicsTemplates','U') IS NULL CREATE TABLE dbo.GraphicsTemplates(GraphicsTemplateId uniqueidentifier PRIMARY KEY,Name nvarchar(120) NOT NULL,TemplateType nvarchar(40) NOT NULL,TemplateJson nvarchar(max) NOT NULL);
GO
IF OBJECT_ID('dbo.ChannelGraphics','U') IS NULL CREATE TABLE dbo.ChannelGraphics(ChannelId nvarchar(32) NOT NULL,GraphicsTemplateId uniqueidentifier NOT NULL,IsEnabled bit NOT NULL DEFAULT(1),SettingsJson nvarchar(max) NULL,PRIMARY KEY(ChannelId,GraphicsTemplateId),FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE,FOREIGN KEY(GraphicsTemplateId) REFERENCES dbo.GraphicsTemplates(GraphicsTemplateId));
GO
IF OBJECT_ID('dbo.SMSMessages','U') IS NULL CREATE TABLE dbo.SMSMessages(SMSMessageId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NULL,Sender nvarchar(100) NULL,CountryCode nvarchar(8) NULL,MessageText nvarchar(1000) NOT NULL,Status nvarchar(20) NOT NULL,ReceivedUtc datetime2(3) NOT NULL,ModeratedUtc datetime2(3) NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId));
GO
IF OBJECT_ID('dbo.ChatMessages','U') IS NULL CREATE TABLE dbo.ChatMessages(ChatMessageId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,UserId uniqueidentifier NULL,MessageText nvarchar(1000) NOT NULL,Status nvarchar(20) NOT NULL,CreatedUtc datetime2(3) NOT NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE,FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId));
GO
IF OBJECT_ID('dbo.Polls','U') IS NULL CREATE TABLE dbo.Polls(PollId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,Question nvarchar(500) NOT NULL,StartsUtc datetime2(3) NOT NULL,EndsUtc datetime2(3) NOT NULL,IsActive bit NOT NULL DEFAULT(1),FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.PollOptions','U') IS NULL CREATE TABLE dbo.PollOptions(PollOptionId uniqueidentifier PRIMARY KEY,PollId uniqueidentifier NOT NULL,Label nvarchar(250) NOT NULL,FOREIGN KEY(PollId) REFERENCES dbo.Polls(PollId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.PollVotes','U') IS NULL CREATE TABLE dbo.PollVotes(PollVoteId uniqueidentifier PRIMARY KEY,PollId uniqueidentifier NOT NULL,PollOptionId uniqueidentifier NOT NULL,UserId uniqueidentifier NULL,VotedUtc datetime2(3) NOT NULL,FOREIGN KEY(PollId) REFERENCES dbo.Polls(PollId) ON DELETE CASCADE,FOREIGN KEY(PollOptionId) REFERENCES dbo.PollOptions(PollOptionId),FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId));
GO
IF OBJECT_ID('dbo.QuizQuestions','U') IS NULL CREATE TABLE dbo.QuizQuestions(QuizQuestionId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,Question nvarchar(1000) NOT NULL,StartsUtc datetime2(3) NULL,EndsUtc datetime2(3) NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.QuizAnswers','U') IS NULL CREATE TABLE dbo.QuizAnswers(QuizAnswerId uniqueidentifier PRIMARY KEY,QuizQuestionId uniqueidentifier NOT NULL,AnswerText nvarchar(500) NOT NULL,IsCorrect bit NOT NULL DEFAULT(0),FOREIGN KEY(QuizQuestionId) REFERENCES dbo.QuizQuestions(QuizQuestionId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.Advertisers','U') IS NULL CREATE TABLE dbo.Advertisers(AdvertiserId uniqueidentifier PRIMARY KEY,Name nvarchar(200) NOT NULL,ContactEmail nvarchar(254) NULL,IsActive bit NOT NULL DEFAULT(1));
GO
IF OBJECT_ID('dbo.AdvertisingCampaigns','U') IS NULL CREATE TABLE dbo.AdvertisingCampaigns(CampaignId uniqueidentifier PRIMARY KEY,AdvertiserId uniqueidentifier NOT NULL,Name nvarchar(200) NOT NULL,StartsUtc datetime2(0) NOT NULL,EndsUtc datetime2(0) NOT NULL,Budget decimal(18,2) NOT NULL DEFAULT(0),Status nvarchar(30) NOT NULL,FOREIGN KEY(AdvertiserId) REFERENCES dbo.Advertisers(AdvertiserId));
GO
IF OBJECT_ID('dbo.AdvertisementPlacements','U') IS NULL CREATE TABLE dbo.AdvertisementPlacements(PlacementId uniqueidentifier PRIMARY KEY,CampaignId uniqueidentifier NOT NULL,ChannelId nvarchar(32) NOT NULL,MediaId uniqueidentifier NULL,PlacementType nvarchar(30) NOT NULL,ScheduledUtc datetime2(3) NOT NULL,FOREIGN KEY(CampaignId) REFERENCES dbo.AdvertisingCampaigns(CampaignId) ON DELETE CASCADE,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE);
GO
IF OBJECT_ID('dbo.Subscriptions','U') IS NULL CREATE TABLE dbo.Subscriptions(SubscriptionId uniqueidentifier PRIMARY KEY,UserId uniqueidentifier NOT NULL,ChannelId nvarchar(32) NOT NULL,StartsUtc datetime2(0) NOT NULL,ExpiresUtc datetime2(0) NOT NULL,Status nvarchar(20) NOT NULL,FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId),FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId));
GO
IF OBJECT_ID('dbo.Transactions','U') IS NULL CREATE TABLE dbo.Transactions(TransactionId uniqueidentifier PRIMARY KEY,UserId uniqueidentifier NULL,AdvertiserId uniqueidentifier NULL,Provider nvarchar(40) NULL,ProviderReference nvarchar(200) NULL,Amount decimal(18,2) NOT NULL,Currency char(3) NOT NULL,Status nvarchar(30) NOT NULL,CreatedUtc datetime2(3) NOT NULL);
GO
IF OBJECT_ID('dbo.ViewerSessions','U') IS NULL CREATE TABLE dbo.ViewerSessions(ViewerSessionId uniqueidentifier PRIMARY KEY,ChannelId nvarchar(32) NOT NULL,UserId uniqueidentifier NULL,StartedUtc datetime2(3) NOT NULL,LastSeenUtc datetime2(3) NOT NULL,EndedUtc datetime2(3) NULL,FOREIGN KEY(ChannelId) REFERENCES dbo.Channels(ChannelId) ON DELETE CASCADE,FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId));
GO
IF OBJECT_ID('dbo.SystemSettings','U') IS NULL CREATE TABLE dbo.SystemSettings(SettingKey nvarchar(120) PRIMARY KEY,SettingValue nvarchar(max) NULL,UpdatedUtc datetime2(0) NOT NULL);
GO
IF OBJECT_ID('dbo.AuditLogs','U') IS NULL CREATE TABLE dbo.AuditLogs(AuditLogId bigint IDENTITY PRIMARY KEY,UserId uniqueidentifier NULL,UserName nvarchar(100) NOT NULL,Action nvarchar(120) NOT NULL,Detail nvarchar(2000) NULL,CreatedUtc datetime2(3) NOT NULL,FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId));
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ScheduleBlocks_ScheduleStart' AND object_id = OBJECT_ID('dbo.ScheduleBlocks')) CREATE INDEX IX_ScheduleBlocks_ScheduleStart ON dbo.ScheduleBlocks(ScheduleId,StartUtc);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AsRunLogs_ChannelStart' AND object_id = OBJECT_ID('dbo.AsRunLogs')) CREATE INDEX IX_AsRunLogs_ChannelStart ON dbo.AsRunLogs(ChannelId,StartUtc DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ViewerSessions_ChannelSeen' AND object_id = OBJECT_ID('dbo.ViewerSessions')) CREATE INDEX IX_ViewerSessions_ChannelSeen ON dbo.ViewerSessions(ChannelId,LastSeenUtc);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_SMSMessages_StatusReceived' AND object_id = OBJECT_ID('dbo.SMSMessages')) CREATE INDEX IX_SMSMessages_StatusReceived ON dbo.SMSMessages(Status,ReceivedUtc DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ChatMessages_ChannelCreated' AND object_id = OBJECT_ID('dbo.ChatMessages')) CREATE INDEX IX_ChatMessages_ChannelCreated ON dbo.ChatMessages(ChannelId,CreatedUtc DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_EPGPrograms_ChannelStart' AND object_id = OBJECT_ID('dbo.EPGPrograms')) CREATE INDEX IX_EPGPrograms_ChannelStart ON dbo.EPGPrograms(ChannelId,StartUtc);
GO
