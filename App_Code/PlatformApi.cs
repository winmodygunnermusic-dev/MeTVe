using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace VirtualTvPlatform
{
    public class PlatformApi : IHttpHandler
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            var action = (context.Request["action"] ?? "dashboard").Trim().ToLowerInvariant();
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            if (IsWriteAction(action) && !String.Equals(context.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 405;
                context.Response.AddHeader("Allow", "POST");
                JsonUtil.WriteJson(context, new { success = false, error = "This operation requires an HTTP POST request." });
                return;
            }

            try
            {
                PlatformRepository.Initialize();
                switch (action)
                {
                    case "dashboard":
                        JsonUtil.WriteJson(context, new { success = true, data = PlatformEngine.GetDashboardSnapshot() });
                        return;
                    case "viewer":
                        JsonUtil.WriteJson(context, new { success = true, data = PlatformEngine.GetViewerSnapshot(Param(context, "channelId")) });
                        return;
                    case "epgjson":
                        HandleEpgJson(context);
                        return;
                    case "epgxmltv":
                        HandleEpgXmlTv(context);
                        return;
                    case "createchannel":
                        HandleCreateChannel(context);
                        return;
                    case "clonechannel":
                        HandleCloneChannel(context);
                        return;
                    case "toggleliveassist":
                        ToggleChannelFlag(context, delegate(ChannelDefinition channel) { channel.LiveAssistEnabled = !channel.LiveAssistEnabled; }, "Live assist toggled");
                        return;
                    case "togglemanual":
                        HandleToggleManual(context);
                        return;
                    case "toggleemergency":
                        ToggleChannelFlag(context, delegate(ChannelDefinition channel) { channel.EmergencyOverrideActive = !channel.EmergencyOverrideActive; }, "Emergency override toggled");
                        return;
                    case "setdelay":
                        HandleSetDelay(context);
                        return;
                    case "scheduleasset":
                        HandleScheduleAsset(context);
                        return;
                    case "quickfillchannel":
                        HandleQuickFill(context);
                        return;
                    case "triggeroverlay":
                        HandleTriggerOverlay(context);
                        return;
                    case "toggleoutput":
                        HandleToggleOutput(context);
                        return;
                    case "addmessage":
                        HandleAddMessage(context);
                        return;
                    case "votepoll":
                        HandleVote(context);
                        return;
                    case "exportchannel":
                        HandleExport(context);
                        return;
                    default:
                        JsonUtil.WriteJson(context, new { success = false, error = "Unknown action: " + action });
                        return;
                }
            }
            catch (InvalidOperationException ex)
            {
                context.Response.StatusCode = 400;
                JsonUtil.WriteJson(context, new { success = false, error = ex.Message });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("MeTVe API failure ({0}): {1}", action, ex);
                context.Response.StatusCode = 500;
                JsonUtil.WriteJson(context, new { success = false, error = "The operation could not be completed. Check the server application log." });
            }
        }

        private static bool IsWriteAction(string action)
        {
            return action != "dashboard" && action != "viewer" && action != "epgjson" && action != "epgxmltv";
        }

        private static void HandleEpgJson(HttpContext context)
        {
            var state = PlatformRepository.GetStateClone();
            DateTime fromUtc;
            DateTime toUtc;
            GetEpgWindow(context, out fromUtc, out toUtc);
            var channelId = Param(context, "channelId");
            if (!String.IsNullOrEmpty(channelId) && PlatformEngine.FindChannel(state, channelId) == null)
            {
                throw new InvalidOperationException("Channel not found.");
            }

            JsonUtil.WriteJson(context, new
            {
                success = true,
                generatedUtc = PlatformEngine.ToIso(DateTime.UtcNow),
                fromUtc = PlatformEngine.ToIso(fromUtc),
                toUtc = PlatformEngine.ToIso(toUtc),
                programs = EpgExporter.GetPrograms(state, channelId, fromUtc, toUtc)
            });
        }

        private static void HandleEpgXmlTv(HttpContext context)
        {
            var state = PlatformRepository.GetStateClone();
            DateTime fromUtc;
            DateTime toUtc;
            GetEpgWindow(context, out fromUtc, out toUtc);
            var channelId = Param(context, "channelId");
            if (!String.IsNullOrEmpty(channelId) && PlatformEngine.FindChannel(state, channelId) == null)
            {
                throw new InvalidOperationException("Channel not found.");
            }

            context.Response.Clear();
            context.Response.ContentType = "application/xml";
            context.Response.ContentEncoding = System.Text.Encoding.UTF8;
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Write(EpgExporter.BuildXmlTv(state, channelId, fromUtc, toUtc));
        }

        private static void GetEpgWindow(HttpContext context, out DateTime fromUtc, out DateTime toUtc)
        {
            var now = DateTime.UtcNow;
            var fromValue = Param(context, "fromUtc");
            var toValue = Param(context, "toUtc");
            fromUtc = String.IsNullOrEmpty(fromValue)
                ? new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc)
                : ParseEpgDate(fromValue, "fromUtc");
            toUtc = String.IsNullOrEmpty(toValue)
                ? fromUtc.AddDays(7)
                : ParseEpgDate(toValue, "toUtc");
            if (toUtc <= fromUtc || toUtc > fromUtc.AddDays(31))
            {
                throw new InvalidOperationException("EPG date range must be positive and no longer than 31 days.");
            }
        }

        private static DateTime ParseEpgDate(string value, string parameterName)
        {
            DateTime parsed;
            if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
            {
                throw new InvalidOperationException("Invalid " + parameterName + " date. Use an ISO 8601 UTC timestamp.");
            }
            return parsed.ToUniversalTime();
        }

        private static void HandleCreateChannel(HttpContext context)
        {
            var name = (Param(context, "name") ?? String.Empty).Trim();
            if (name.Length < 2 || name.Length > 60)
                throw new InvalidOperationException("Channel name must contain between 2 and 60 characters.");

            var channelId = PlatformRepository.Update(delegate(PlatformState state)
            {
                if (state.Channels.Any(item => String.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("A channel with that name already exists.");

                var slug = Slugify(name);
                if (String.IsNullOrEmpty(slug))
                    throw new InvalidOperationException("Channel name must contain at least one letter or number.");
                if (state.Channels.Any(item => String.Equals(item.Slug, slug, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("A channel with that URL name already exists.");

                var channel = new ChannelDefinition
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Name = name,
                    Slug = slug,
                    Description = "User-created virtual channel",
                    Visibility = "Private",
                    IsPremium = false,
                    ThemeColor = "#1fd6d0",
                    AccentColor = "#ffbf3f",
                    BackgroundColor = "#12192d",
                    TimeZoneId = "UTC",
                    EraTemplate = "2003-2010",
                    LiveAssistEnabled = false,
                    ManualTakeoverActive = false,
                    EmergencyOverrideActive = false,
                    AutoFillerEnabled = true,
                    AutoTelevsionEnabled = true,
                    FailoverEnabled = false,
                    PrimaryOnline = false,
                    BackupOnline = false,
                    SafeAreaEnabled = true,
                    AspectRatioMode = "4:3",
                    VideoStandard = "PAL",
                    DelaySeconds = 5,
                    CurrentManualTitle = String.Empty,
                    BrandingLogo = name,
                    SharedLibraryTags = new List<string>(),
                    OperatorRoles = new List<string> { "Administrator", "Operator" },
                    Outputs = new List<OutputProfile>(),
                    ActiveOverlayTemplateIds = new List<string>(),
                    Analytics = new ChannelAnalytics()
                };
                state.Channels.Add(channel);
                AppendAudit(state, "Master Control", "Channel created", name, "Info");
                return channel.Id;
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Channel created and persisted.", channelId = channelId });
        }

        private static void HandleCloneChannel(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var clonedId = PlatformRepository.Update(delegate(PlatformState state)
            {
                var source = PlatformEngine.FindChannel(state, channelId);
                if (source == null)
                {
                    throw new InvalidOperationException("Channel not found.");
                }

                var clone = Clone(source);
                clone.Id = Guid.NewGuid().ToString("N");
                clone.Slug = source.Slug + "-copy-" + DateTime.UtcNow.ToString("HHmmss", CultureInfo.InvariantCulture);
                clone.Name = source.Name + " Copy";
                clone.ManualTakeoverActive = false;
                clone.EmergencyOverrideActive = false;
                state.Channels.Add(clone);

                var futureSchedule = state.Schedule.Where(item => item.ChannelId == source.Id && item.StartUtc >= DateTime.UtcNow.AddHours(-1)).ToList();
                foreach (var item in futureSchedule)
                {
                    var cloned = Clone(item);
                    cloned.Id = Guid.NewGuid().ToString("N");
                    cloned.ChannelId = clone.Id;
                    state.Schedule.Add(cloned);
                }

                AppendAudit(state, "Master Control", "Channel cloned", source.Name + " -> " + clone.Name, "Info");
                return clone.Id;
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Channel cloned.", channelId = clonedId });
        }

        private static void HandleToggleManual(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var title = Param(context, "title");

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                channel.ManualTakeoverActive = !channel.ManualTakeoverActive;
                if (!String.IsNullOrEmpty(title))
                {
                    channel.CurrentManualTitle = title;
                }

                AppendAudit(state, "Channel Producer", "Manual takeover toggled", channel.Name + " => " + channel.ManualTakeoverActive, "Warning");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Manual takeover updated." });
        }

        private static void HandleSetDelay(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var delaySeconds = ToInt(Param(context, "delay"), 0);

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                channel.DelaySeconds = Math.Max(0, Math.Min(120, delaySeconds));
                AppendAudit(state, "Master Control", "Delay changed", channel.Name + " => " + channel.DelaySeconds + "s", "Info");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Delay updated." });
        }

        private static void HandleScheduleAsset(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var assetId = Param(context, "assetId");
            var startUtc = ParseDate(Param(context, "startUtc"));

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                var asset = state.MediaAssets.FirstOrDefault(item => item.Id == assetId);
                if (asset == null)
                {
                    throw new InvalidOperationException("Asset not found.");
                }

                state.Schedule.Add(new ScheduleEntry
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channel.Id,
                    AssetId = asset.Id,
                    Title = asset.Name,
                    StartUtc = startUtc,
                    DurationSeconds = asset.DurationSeconds,
                    Transition = asset.Category == "Movies" ? "fade" : "cut",
                    FixedStart = asset.FixedStartOnly,
                    IsLiveWindow = false,
                    LockedAfterPublish = asset.FixedStartOnly,
                    PlaylistGroup = "Manual",
                    Notes = "Dropped from operator library"
                });

                AppendAudit(state, "Channel Producer", "Asset scheduled", channel.Name + " <= " + asset.Name + " @ " + PlatformEngine.ToIso(startUtc), "Info");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Asset scheduled." });
        }

        private static void HandleQuickFill(HttpContext context)
        {
            var channelId = Param(context, "channelId");

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                var fillers = state.MediaAssets.Where(item => item.IsFiller).OrderBy(item => item.Name).ToList();
                var schedule = state.Schedule.Where(item => item.ChannelId == channel.Id).ToList();
                var start = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, DateTime.UtcNow.Hour, 0, 0, DateTimeKind.Utc);

                for (var i = 0; i < 6; i++)
                {
                    var slotStart = start.AddHours(i);
                    var slotEnd = slotStart.AddHours(1);
                    var hasCoverage = schedule.Any(item => item.StartUtc < slotEnd && item.StartUtc.AddSeconds(item.DurationSeconds) > slotStart);
                    if (!hasCoverage && fillers.Any())
                    {
                        var filler = fillers[i % fillers.Count];
                        state.Schedule.Add(new ScheduleEntry
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            ChannelId = channel.Id,
                            AssetId = filler.Id,
                            Title = filler.Name,
                            StartUtc = slotStart,
                            DurationSeconds = filler.DurationSeconds,
                            Transition = "fade",
                            FixedStart = false,
                            IsLiveWindow = false,
                            LockedAfterPublish = false,
                            PlaylistGroup = "AutoFill",
                            Notes = "Inserted by quick fill"
                        });
                    }
                }

                AppendAudit(state, "Master Control", "Quick fill", "Filled gaps for " + channel.Name, "Info");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Gaps filled with filler content." });
        }

        private static void HandleTriggerOverlay(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var overlayId = Param(context, "overlayId");

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                if (channel.ActiveOverlayTemplateIds == null)
                {
                    channel.ActiveOverlayTemplateIds = new List<string>();
                }

                if (channel.ActiveOverlayTemplateIds.Contains(overlayId))
                {
                    channel.ActiveOverlayTemplateIds.Remove(overlayId);
                }
                else
                {
                    channel.ActiveOverlayTemplateIds.Add(overlayId);
                }

                AppendAudit(state, "Operator", "Overlay toggled", channel.Name + " => " + overlayId, "Info");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Overlay state updated." });
        }

        private static void HandleToggleOutput(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var outputId = Param(context, "outputId");

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                var output = channel.Outputs.FirstOrDefault(item => item.Id == outputId);
                if (output == null)
                {
                    throw new InvalidOperationException("Output not found.");
                }

                output.Enabled = !output.Enabled;
                AppendAudit(state, "Master Control", "Output toggled", channel.Name + " => " + output.Name + " (" + output.Enabled + ")", "Warning");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Output toggled." });
        }

        private static void HandleAddMessage(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var userName = String.IsNullOrEmpty(Param(context, "userName")) ? "Viewer" : Param(context, "userName");
            var text = Param(context, "text");
            var isSms = ToBool(Param(context, "sms"));

            PlatformRepository.Update(delegate(PlatformState state)
            {
                RequireChannel(state, channelId);
                var approved = !String.IsNullOrEmpty(text) && text.ToLowerInvariant().IndexOf("spam", StringComparison.Ordinal) < 0;
                state.ViewerMessages.Add(new ViewerMessage
                {
                    Id = Guid.NewGuid().ToString("N"),
                    ChannelId = channelId,
                    CreatedUtc = DateTime.UtcNow,
                    UserName = userName,
                    Text = text,
                    IsSms = isSms,
                    Approved = approved,
                    BilledPremium = isSms,
                    BillingAmount = isSms ? 0.99m : 0m
                });

                AppendAudit(state, "Viewer Moderator", approved ? "Message approved" : "Message held", userName + ": " + text, approved ? "Info" : "Warning");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Message submitted." });
        }

        private static void HandleVote(HttpContext context)
        {
            var pollId = Param(context, "pollId");
            var optionId = Param(context, "optionId");

            PlatformRepository.Update(delegate(PlatformState state)
            {
                var poll = state.Polls.FirstOrDefault(item => item.Id == pollId);
                if (poll == null)
                {
                    throw new InvalidOperationException("Poll not found.");
                }

                var option = poll.Options.FirstOrDefault(item => item.Id == optionId);
                if (option == null)
                {
                    throw new InvalidOperationException("Poll option not found.");
                }

                option.Votes++;
                AppendAudit(state, "Audience", "Poll vote", poll.Question + " => " + option.Label, "Info");
            });

            JsonUtil.WriteJson(context, new { success = true, message = "Vote recorded." });
        }

        private static void HandleExport(HttpContext context)
        {
            var channelId = Param(context, "channelId");
            var export = PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                var assetIds = state.Schedule.Where(item => item.ChannelId == channel.Id).Select(item => item.AssetId).Distinct().ToList();
                var payload = new
                {
                    channel = channel,
                    schedule = state.Schedule.Where(item => item.ChannelId == channel.Id).OrderBy(item => item.StartUtc).ToList(),
                    assets = state.MediaAssets.Where(item => assetIds.Contains(item.Id)).ToList(),
                    liveEvents = state.LiveEvents.Where(item => item.ChannelId == channel.Id).ToList(),
                    overlays = state.OverlayTemplates.Where(item => channel.ActiveOverlayTemplateIds != null && channel.ActiveOverlayTemplateIds.Contains(item.Id)).ToList()
                };

                AppendAudit(state, "Master Control", "Channel exported", channel.Name + " to portable JSON", "Info");
                return JsonUtil.Serialize(payload);
            });

            JsonUtil.WriteJson(context, new { success = true, exportJson = export });
        }

        private static void ToggleChannelFlag(HttpContext context, Action<ChannelDefinition> update, string auditAction)
        {
            var channelId = Param(context, "channelId");
            PlatformRepository.Update(delegate(PlatformState state)
            {
                var channel = RequireChannel(state, channelId);
                update(channel);
                AppendAudit(state, "Master Control", auditAction, channel.Name, "Info");
            });

            JsonUtil.WriteJson(context, new { success = true, message = auditAction + "." });
        }

        private static ChannelDefinition RequireChannel(PlatformState state, string channelId)
        {
            var channel = PlatformEngine.FindChannel(state, channelId);
            if (channel == null)
            {
                throw new InvalidOperationException("Channel not found.");
            }

            return channel;
        }

        private static void AppendAudit(PlatformState state, string userName, string action, string detail, string severity)
        {
            state.AuditLog.Add(new AuditEntry
            {
                Id = Guid.NewGuid().ToString("N"),
                TimestampUtc = DateTime.UtcNow,
                UserName = userName,
                Action = action,
                Detail = detail,
                Severity = severity
            });
        }

        private static string Param(HttpContext context, string key)
        {
            return (context.Request[key] ?? String.Empty).Trim();
        }

        private static int ToInt(string value, int fallback)
        {
            int parsed;
            return Int32.TryParse(value, out parsed) ? parsed : fallback;
        }

        private static bool ToBool(string value)
        {
            return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        private static DateTime ParseDate(string value)
        {
            DateTime parsed;
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
            {
                return parsed.ToUniversalTime();
            }

            return DateTime.UtcNow;
        }

        private static string Slugify(string value)
        {
            var slug = new System.Text.StringBuilder();
            var previousDash = false;
            foreach (var character in value.Trim().ToLowerInvariant())
            {
                if (Char.IsLetterOrDigit(character))
                {
                    slug.Append(character);
                    previousDash = false;
                }
                else if (!previousDash && slug.Length > 0)
                {
                    slug.Append('-');
                    previousDash = true;
                }
            }
            return slug.ToString().Trim('-');
        }

        private static T Clone<T>(T value)
        {
            return JsonUtil.Deserialize<T>(JsonUtil.Serialize(value));
        }
    }
}
