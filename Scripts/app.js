(function () {
    var dashboardState = null;
    var refreshTimer = null;
    var selectedAssetId = "";
    var overlayCatalog = [
        { id: "overlay-ticker", label: "Ticker" },
        { id: "overlay-live-bug", label: "Live Bug" },
        { id: "overlay-lower-third", label: "Lower Third" },
        { id: "overlay-sponsor", label: "Sponsor" }
    ];

    function apiCall(params, callback, method) {
        var xhr = new XMLHttpRequest();
        var payload = serialize(params || {});
        var url = "Api/PlatformApi.ashx";
        var verb = method || "POST";

        if (verb === "GET" && payload) {
            url += "?" + payload;
        }

        xhr.open(verb, url, true);
        xhr.onreadystatechange = function () {
            if (xhr.readyState !== 4) {
                return;
            }

            if (xhr.status < 200 || xhr.status >= 300) {
                alert("Request failed: " + xhr.status);
                return;
            }

            var data;
            try {
                data = JSON.parse(xhr.responseText);
            } catch (error) {
                alert("Invalid JSON response.");
                return;
            }

            if (!data.success) {
                alert(data.error || "Server error.");
                return;
            }

            if (callback) {
                callback(data);
            }
        };

        if (verb === "GET") {
            xhr.send(null);
        } else {
            xhr.setRequestHeader("Content-Type", "application/x-www-form-urlencoded; charset=UTF-8");
            xhr.send(payload);
        }
    }

    function serialize(params) {
        var parts = [];
        var key;
        for (key in params) {
            if (params.hasOwnProperty(key)) {
                parts.push(encodeURIComponent(key) + "=" + encodeURIComponent(params[key]));
            }
        }
        return parts.join("&");
    }

    function escapeHtml(value) {
        if (value === null || value === undefined) {
            return "";
        }

        return String(value)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;");
    }

    function formatUtc(value) {
        if (!value) {
            return "";
        }

        return value.replace("T", " ").replace("Z", " UTC");
    }

    function formatDuration(seconds) {
        var mins = Math.round(seconds / 60);
        if (mins < 60) {
            return mins + "m";
        }

        return Math.floor(mins / 60) + "h " + (mins % 60) + "m";
    }

    function formatMoney(value) {
        return "$" + Number(value || 0).toFixed(2);
    }

    function metric(value, label) {
        return '<div class="metric-card"><strong>' + escapeHtml(value) + "</strong><span>" + escapeHtml(label) + "</span></div>";
    }

    function labelPill(label, mode) {
        return '<span class="status-pill ' + mode + '">' + escapeHtml(label) + "</span>";
    }

    function loadDashboard() {
        apiCall({ action: "dashboard" }, function (response) {
            dashboardState = response.data;
            renderDashboard();
        }, "GET");
    }

    function renderDashboard() {
        if (!dashboardState) {
            return;
        }

        renderSummary();
        renderChannels();
        renderTimeline();
        renderLibrary();
        renderInteractive();
        renderSystem();
        renderCampaigns();
        renderAlerts();
        renderAudit();
        populateChannelSelect();
    }

    function renderSummary() {
        var summary = dashboardState.Summary;
        var html = "";
        html += metric(summary.ChannelCount, "Channels");
        html += metric(summary.LiveChannelCount, "Live / Manual");
        html += metric(summary.AssetCount, "Media Assets");
        html += metric(summary.ScheduledHours, "Scheduled Hours");
        html += metric(summary.ViewerCount, "Simulated Viewers");
        html += metric(formatMoney(summary.RevenueToday), "Revenue Today");
        html += metric(summary.ActiveAlerts, "Active Alerts");
        html += metric(formatUtc(dashboardState.GeneratedUtc), "Snapshot");
        document.getElementById("summaryCards").innerHTML = html;
    }

    function renderChannels() {
        var html = "";
        var i;
        for (i = 0; i < dashboardState.Channels.length; i++) {
            html += renderChannelCard(dashboardState.Channels[i]);
        }
        document.getElementById("channelCards").innerHTML = html;
    }

    function renderChannelCard(channel) {
        var outputs = "";
        var overlays = "";
        var upcoming = "";
        var actionButtons = "";
        var outputButtons = "";
        var i;

        for (i = 0; i < channel.Outputs.length; i++) {
            outputs += '<span class="status-pill ' + (channel.Outputs[i].Enabled ? "good" : "bad") + '">' + escapeHtml(channel.Outputs[i].Protocol + " " + channel.Outputs[i].Resolution) + "</span>";
            outputButtons += '<button class="mini-btn" onclick="toggleOutput(\'' + channel.Id + '\',\'' + channel.Outputs[i].Id + '\');">' + escapeHtml(channel.Outputs[i].Name) + "</button>";
        }

        for (i = 0; i < channel.ActiveOverlays.length; i++) {
            overlays += labelPill(channel.ActiveOverlays[i], "good");
        }

        for (i = 0; i < Math.min(3, channel.UpcomingItems.length); i++) {
            upcoming += '<div class="small-copy">' + escapeHtml(channel.UpcomingItems[i].Title) + " | " + escapeHtml(formatUtc(channel.UpcomingItems[i].StartUtc)) + "</div>";
        }

        actionButtons += '<button class="mini-btn" onclick="toggleManual(\'' + channel.Id + '\');">Manual</button>';
        actionButtons += '<button class="mini-btn hot" onclick="toggleEmergency(\'' + channel.Id + '\');">Emergency</button>';
        actionButtons += '<button class="mini-btn" onclick="toggleLiveAssist(\'' + channel.Id + '\');">Live Assist</button>';
        actionButtons += '<button class="mini-btn" onclick="quickFill(\'' + channel.Id + '\');">Quick Fill</button>';
        actionButtons += '<button class="mini-btn gold" onclick="setDelayPrompt(\'' + channel.Id + '\',' + channel.DelaySeconds + ');">Delay</button>';
        actionButtons += '<button class="mini-btn" onclick="cloneChannel(\'' + channel.Id + '\');">Clone</button>';
        actionButtons += '<button class="mini-btn" onclick="exportChannel(\'' + channel.Id + '\');">Export</button>';
        actionButtons += '<button class="mini-btn" onclick="openViewer(\'' + channel.Slug + '\');">Viewer</button>';
        for (i = 0; i < overlayCatalog.length; i++) {
            actionButtons += '<button class="mini-btn" onclick="toggleOverlay(\'' + channel.Id + '\',\'' + overlayCatalog[i].id + '\');">' + overlayCatalog[i].label + "</button>";
        }

        return '' +
            '<div class="channel-card" style="border-color:' + escapeHtml(channel.ThemeColor) + ';">' +
                '<div class="channel-head" style="background:' + escapeHtml(channel.BackgroundColor) + ';">' +
                    '<h3>' + escapeHtml(channel.Name) + "</h3>" +
                    '<div class="channel-meta">' +
                        labelPill(channel.Visibility, channel.IsPremium ? "warn" : "good") +
                        labelPill(channel.EraTemplate, "") +
                        labelPill(channel.OnAirType, channel.OnAirType === "Live" ? "good" : (channel.OnAirType === "Emergency" ? "bad" : "")) +
                        labelPill(channel.DelaySeconds + "s delay", "warn") +
                    "</div>" +
                "</div>" +
                '<div class="card-body">' +
                    '<div class="on-air-title">' + escapeHtml(channel.OnAirTitle) + "</div>" +
                    '<div class="small-copy">Source: ' + escapeHtml(channel.OnAirSource) + " | Transition: " + escapeHtml(channel.CurrentTransition) + "</div>" +
                    '<div class="small-copy">Local Clock: ' + escapeHtml(channel.LocalClock) + " (" + escapeHtml(channel.TimeZoneLabel) + ")</div>" +
                    '<div class="progress-wrap"><div class="progress-bar" style="width:' + channel.ProgressPercent + '%; background:' + escapeHtml(channel.ThemeColor) + ';"></div></div>' +
                    '<div class="small-copy">On air: ' + escapeHtml(formatUtc(channel.StartUtc)) + " to " + escapeHtml(formatUtc(channel.EndUtc)) + "</div>" +
                    '<div class="list-tight">' + outputs + "</div>" +
                    '<div class="list-tight">' + overlays + "</div>" +
                    '<div class="list-tight small-copy"><strong>Analytics</strong><br />Viewers ' + escapeHtml(channel.Analytics.CurrentViewers) + " | Peak " + escapeHtml(channel.Analytics.PeakViewers) + " | Revenue " + escapeHtml(formatMoney(channel.Analytics.RevenueToday)) + "</div>" +
                    '<div class="list-tight small-copy"><strong>Upcoming</strong><br />' + upcoming + "</div>" +
                    '<div class="action-row">' + actionButtons + "</div>" +
                    '<div class="action-row">' + outputButtons + "</div>" +
                "</div>" +
            "</div>";
    }

    function renderTimeline() {
        var channels = dashboardState.Channels;
        var hours = channels.length ? channels[0].TimelineSlots : [];
        var html = '<table class="timeline-table"><thead><tr><th class="timeline-channel">Channel</th>';
        var i;
        var j;

        for (i = 0; i < hours.length; i++) {
            html += "<th>" + escapeHtml(hours[i].Label) + "</th>";
        }
        html += "</tr></thead><tbody>";

        for (i = 0; i < channels.length; i++) {
            html += "<tr><td class=\"timeline-channel\">" + escapeHtml(channels[i].Name) + "</td>";
            for (j = 0; j < channels[i].TimelineSlots.length; j++) {
                html += renderTimelineCell(channels[i], channels[i].TimelineSlots[j]);
            }
            html += "</tr>";
        }

        html += "</tbody></table>";
        document.getElementById("timeline").innerHTML = html;
    }

    function renderTimelineCell(channel, slot) {
        var className = "timeline-cell";
        if (slot.IsCurrent) {
            className += " current";
        }
        if (slot.IsFixedStart) {
            className += " fixed";
        }

        return '<td class="' + className + '" onclick="clickSlot(\'' + channel.Id + '\',\'' + slot.StartUtc + '\');" ondragover="allowDrop(event);" ondragleave="leaveDrop(event);" ondrop="dropAsset(event,\'' + channel.Id + '\',\'' + slot.StartUtc + '\');">' +
            '<strong>' + escapeHtml(slot.ItemTitle) + "</strong>" +
            '<div class="small-copy">' + escapeHtml(slot.ItemType) + "</div>" +
            '<div class="small-copy">' + escapeHtml(slot.Label) + "</div>" +
            "</td>";
    }

    function renderLibrary() {
        var filter = (document.getElementById("librarySearch").value || "").toLowerCase();
        var assets = dashboardState.Library.Assets;
        var html = "";
        var visible = 0;
        var i;

        for (i = 0; i < assets.length; i++) {
            if (filter && !matchesAsset(assets[i], filter)) {
                continue;
            }

            visible++;
            html += '<div class="asset-card' + (selectedAssetId === assets[i].Id ? " selected" : "") + '" draggable="true" onclick="selectAsset(\'' + assets[i].Id + '\');" ondragstart="dragAsset(event,\'' + assets[i].Id + '\');">' +
                '<strong>' + escapeHtml(assets[i].Name) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(assets[i].Category + " | " + assets[i].AssetType + " | " + assets[i].SourceFormat + " | " + assets[i].Resolution) + "</div>" +
                '<div class="small-copy">Duration: ' + escapeHtml(formatDuration(assets[i].DurationSeconds)) + " | Status: " + escapeHtml(assets[i].Status) + "</div>" +
                '<div class="small-copy">Source: ' + escapeHtml(assets[i].ExternalSource) + " | Preview: " + escapeHtml(assets[i].PreviewLabel) + "</div>" +
                renderTags(assets[i].Tags) +
            "</div>";
        }

        document.getElementById("libraryStats").innerHTML =
            'Showing <strong>' + visible + "</strong> of <strong>" + dashboardState.Library.AssetCount + "</strong> assets | Shared <strong>" +
            dashboardState.Library.SharedCount + "</strong> | Versioned <strong>" + dashboardState.Library.VersionedAssets + "</strong>";
        document.getElementById("libraryList").innerHTML = html;
    }

    function renderTags(tags) {
        var html = "";
        var i;
        for (i = 0; i < tags.length; i++) {
            html += '<span class="tag">' + escapeHtml(tags[i]) + "</span>";
        }
        return html;
    }

    function matchesAsset(asset, filter) {
        var text = (asset.Name + " " + asset.Category + " " + asset.AssetType + " " + asset.Tags.join(" ")).toLowerCase();
        return text.indexOf(filter) >= 0;
    }

    function renderInteractive() {
        var html = "";
        var i;
        var j;
        for (i = 0; i < dashboardState.Channels.length; i++) {
            if (!dashboardState.Channels[i].Poll) {
                continue;
            }

            html += '<div class="asset-card"><strong>' + escapeHtml(dashboardState.Channels[i].Name) + "</strong>";
            html += '<div class="small-copy">' + escapeHtml(dashboardState.Channels[i].Poll.Question) + "</div>";
            for (j = 0; j < dashboardState.Channels[i].Poll.Options.length; j++) {
                html += '<button class="mini-btn" onclick="votePoll(\'' + dashboardState.Channels[i].Poll.Id + "','" + dashboardState.Channels[i].Poll.Options[j].Id + '\');">' +
                    escapeHtml(dashboardState.Channels[i].Poll.Options[j].Label + " (" + dashboardState.Channels[i].Poll.Options[j].Votes + ")") + "</button>";
            }
            html += "</div>";
        }

        if (!html) {
            html = '<div class="small-copy">No active polls.</div>';
        }
        document.getElementById("pollBoard").innerHTML = html;
    }

    function renderSystem() {
        var system = dashboardState.SystemHealth;
        var html = '<div class="asset-card"><strong>System Status</strong><div class="health-grid">' +
            labelPill(system.DatabaseOnline ? "Database Online" : "Database Offline", system.DatabaseOnline ? "good" : "bad") +
            labelPill(system.CloudSyncOnline ? "Cloud Sync Online" : "Cloud Sync Offline", system.CloudSyncOnline ? "good" : "bad") +
            labelPill(system.PrimaryAutomationOnline ? "Primary Ready" : "Primary Down", system.PrimaryAutomationOnline ? "good" : "bad") +
            labelPill(system.BackupAutomationOnline ? "Backup Ready" : "Backup Down", system.BackupAutomationOnline ? "good" : "bad") +
            labelPill(system.FailoverState, "warn") +
            '</div></div>';
        document.getElementById("systemHealth").innerHTML = html;
        document.getElementById("automationRules").innerHTML = renderRuleCards();
        document.getElementById("syncJobs").innerHTML = renderSyncCards();
        document.getElementById("usersList").innerHTML = renderUsers();
    }

    function renderRuleCards() {
        var rules = dashboardState.AutomationRules;
        var html = '<div class="panel-title sub-title">Automation Rules</div>';
        var i;
        for (i = 0; i < rules.length; i++) {
            html += '<div class="rule-card"><strong>' + escapeHtml(rules[i].Name) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(rules[i].Description) + "</div>" +
                '<div class="small-copy">Trigger: ' + escapeHtml(rules[i].Trigger) + " | Outcome: " + escapeHtml(rules[i].Outcome) + "</div>" +
                '<div class="small-copy">Status: ' + escapeHtml(rules[i].Status) + "</div></div>";
        }
        return html;
    }

    function renderSyncCards() {
        var jobs = dashboardState.SyncJobs;
        var html = '<div class="panel-title sub-title">Sync Jobs</div>';
        var i;
        for (i = 0; i < jobs.length; i++) {
            html += '<div class="sync-card"><strong>' + escapeHtml(jobs[i].Name) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(jobs[i].Direction + " | " + jobs[i].Platform + " | " + jobs[i].Status) + "</div>" +
                '<div class="small-copy">Last run: ' + escapeHtml(formatUtc(jobs[i].LastRunUtc)) + "</div></div>";
        }
        return html;
    }

    function renderUsers() {
        var users = dashboardState.Users;
        var html = '<div class="panel-title sub-title">Roles</div>';
        var i;
        for (i = 0; i < users.length; i++) {
            html += '<div class="user-chip"><strong>' + escapeHtml(users[i].DisplayName) + "</strong> " +
                escapeHtml(users[i].Role + " | " + users[i].Scope + " | " + (users[i].Active ? "Active" : "Disabled")) + "</div>";
        }
        return html;
    }

    function renderCampaigns() {
        var html = "";
        var i;
        for (i = 0; i < dashboardState.Campaigns.length; i++) {
            html += '<div class="campaign-card"><strong>' + escapeHtml(dashboardState.Campaigns[i].Name) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(dashboardState.Campaigns[i].Sponsor + " | " + dashboardState.Campaigns[i].CampaignType + " | " + dashboardState.Campaigns[i].Status) + "</div>" +
                '<div class="small-copy">Revenue ' + escapeHtml(formatMoney(dashboardState.Campaigns[i].Revenue)) + " | Impressions " + escapeHtml(dashboardState.Campaigns[i].Impressions) + "</div>" +
                '<div class="small-copy">Placement: ' + escapeHtml(dashboardState.Campaigns[i].PlacementRule) + "</div></div>";
        }
        document.getElementById("campaignsList").innerHTML = html;
    }

    function renderAlerts() {
        var html = "";
        var i;
        if (!dashboardState.Alerts.length) {
            html = '<div class="small-copy">No active alerts.</div>';
        }
        for (i = 0; i < dashboardState.Alerts.length; i++) {
            html += '<div class="alert-card ' + dashboardState.Alerts[i].Severity.toLowerCase() + '"><strong>' + escapeHtml(dashboardState.Alerts[i].Title) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(dashboardState.Alerts[i].ChannelId || "Network") + " | " + escapeHtml(dashboardState.Alerts[i].Severity) + "</div>" +
                '<div class="small-copy">' + escapeHtml(dashboardState.Alerts[i].Detail) + "</div></div>";
        }
        document.getElementById("alertsList").innerHTML = html;
    }

    function renderAudit() {
        var html = "";
        var i;
        for (i = 0; i < dashboardState.AuditLog.length; i++) {
            html += '<div class="log-entry"><strong>' + escapeHtml(dashboardState.AuditLog[i].Action) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(dashboardState.AuditLog[i].UserName + " | " + dashboardState.AuditLog[i].Severity) + "</div>" +
                '<div class="small-copy">' + escapeHtml(dashboardState.AuditLog[i].Detail) + "</div>" +
                '<div class="small-copy">' + escapeHtml(formatUtc(dashboardState.AuditLog[i].TimestampUtc)) + "</div></div>";
        }
        document.getElementById("auditList").innerHTML = html;
    }

    function populateChannelSelect() {
        var select = document.getElementById("messageChannel");
        var current = select.value;
        var html = "";
        var i;
        for (i = 0; i < dashboardState.Channels.length; i++) {
            html += '<option value="' + dashboardState.Channels[i].Id + '">' + escapeHtml(dashboardState.Channels[i].Name) + "</option>";
        }
        select.innerHTML = html;
        if (current) {
            select.value = current;
        }
    }

    function postAndReload(params) {
        apiCall(params, function () {
            loadDashboard();
        }, "POST");
    }

    window.createChannel = function () {
        var name = prompt("Channel name:", "My TV Channel");
        if (!name) {
            return;
        }
        postAndReload({ action: "createChannel", name: name });
    };

    window.cloneChannel = function (channelId) {
        postAndReload({ action: "cloneChannel", channelId: channelId });
    };

    window.toggleManual = function (channelId) {
        var title = prompt("Manual takeover title:", "Studio Live Desk");
        apiCall({ action: "toggleManual", channelId: channelId, title: title || "" }, function () {
            loadDashboard();
        }, "POST");
    };

    window.toggleEmergency = function (channelId) {
        postAndReload({ action: "toggleEmergency", channelId: channelId });
    };

    window.toggleLiveAssist = function (channelId) {
        postAndReload({ action: "toggleLiveAssist", channelId: channelId });
    };

    window.quickFill = function (channelId) {
        postAndReload({ action: "quickFillChannel", channelId: channelId });
    };

    window.setDelayPrompt = function (channelId, currentDelay) {
        var delay = prompt("Set channel delay in seconds:", currentDelay);
        if (delay === null) {
            return;
        }
        postAndReload({ action: "setDelay", channelId: channelId, delay: delay });
    };

    window.toggleOverlay = function (channelId, overlayId) {
        postAndReload({ action: "triggerOverlay", channelId: channelId, overlayId: overlayId });
    };

    window.toggleOutput = function (channelId, outputId) {
        postAndReload({ action: "toggleOutput", channelId: channelId, outputId: outputId });
    };

    window.exportChannel = function (channelId) {
        apiCall({ action: "exportChannel", channelId: channelId }, function (response) {
            document.getElementById("exportBox").value = response.exportJson;
        }, "POST");
    };

    window.votePoll = function (pollId, optionId) {
        postAndReload({ action: "votePoll", pollId: pollId, optionId: optionId });
    };

    window.submitMessage = function () {
        postAndReload({
            action: "addMessage",
            channelId: document.getElementById("messageChannel").value,
            userName: document.getElementById("messageUser").value,
            text: document.getElementById("messageText").value,
            sms: document.getElementById("messageSms").checked ? "true" : "false"
        });
        document.getElementById("messageText").value = "";
    };

    window.openViewer = function (slug) {
        window.open("Viewer.aspx?channel=" + encodeURIComponent(slug), "_blank");
    };

    window.dragAsset = function (event, assetId) {
        selectedAssetId = assetId;
        event.dataTransfer.setData("text/plain", assetId);
    };

    window.selectAsset = function (assetId) {
        selectedAssetId = assetId;
        renderLibrary();
    };

    window.clickSlot = function (channelId, startUtc) {
        if (!selectedAssetId) {
            return;
        }
        postAndReload({ action: "scheduleAsset", channelId: channelId, assetId: selectedAssetId, startUtc: startUtc });
    };

    window.allowDrop = function (event) {
        event.preventDefault();
        if (event.currentTarget && event.currentTarget.className.indexOf("over") < 0) {
            event.currentTarget.className += " over";
        }
    };

    window.leaveDrop = function (event) {
        if (event.currentTarget) {
            event.currentTarget.className = event.currentTarget.className.replace(" over", "");
        }
    };

    window.dropAsset = function (event, channelId, startUtc) {
        var assetId;
        event.preventDefault();
        assetId = event.dataTransfer.getData("text/plain");
        if (!assetId) {
            return;
        }
        if (event.currentTarget) {
            event.currentTarget.className = event.currentTarget.className.replace(" over", "");
        }
        postAndReload({ action: "scheduleAsset", channelId: channelId, assetId: assetId, startUtc: startUtc });
    };

    window.onload = function () {
        loadDashboard();
        if (refreshTimer) {
            window.clearInterval(refreshTimer);
        }
        refreshTimer = window.setInterval(loadDashboard, 8000);
    };
}());
