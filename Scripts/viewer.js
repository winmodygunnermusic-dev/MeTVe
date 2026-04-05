(function () {
    var channelRef = "";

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
                alert("Request failed.");
                return;
            }

            var data = JSON.parse(xhr.responseText);
            if (!data.success) {
                alert(data.error || "Request failed.");
                return;
            }

            callback(data);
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

    function parseQuery() {
        var query = window.location.search.replace(/^\?/, "").split("&");
        var i;
        for (i = 0; i < query.length; i++) {
            var pair = query[i].split("=");
            if (decodeURIComponent(pair[0]) === "channel") {
                return decodeURIComponent(pair[1] || "");
            }
        }
        return "";
    }

    function formatUtc(value) {
        return value ? value.replace("T", " ").replace("Z", " UTC") : "";
    }

    function parseUtc(value) {
        if (!value || value.length < 19) {
            return new Date();
        }

        return new Date(Date.UTC(
            parseInt(value.substr(0, 4), 10),
            parseInt(value.substr(5, 2), 10) - 1,
            parseInt(value.substr(8, 2), 10),
            parseInt(value.substr(11, 2), 10),
            parseInt(value.substr(14, 2), 10),
            parseInt(value.substr(17, 2), 10)
        ));
    }

    function countdown(endUtc) {
        var diff = parseUtc(endUtc).getTime() - new Date().getTime();
        if (diff < 0) {
            return "Ended";
        }

        var mins = Math.floor(diff / 60000);
        var secs = Math.floor((diff % 60000) / 1000);
        return mins + "m " + secs + "s";
    }

    function loadViewer() {
        apiCall({ action: "viewer", channelId: channelRef }, function (response) {
            render(response.data);
        }, "GET");
    }

    function render(data) {
        var channel = data.Channel;
        document.getElementById("viewerTitle").innerHTML = escapeHtml(channel.Name);
        document.getElementById("viewerMeta").innerHTML = escapeHtml(channel.Visibility + " | " + channel.EraTemplate + " | " + channel.LocalClock);
        document.getElementById("onAirMeta").innerHTML =
            '<div class="asset-card"><strong>' + escapeHtml(channel.OnAirTitle) + "</strong>" +
            '<div class="small-copy">Type: ' + escapeHtml(channel.OnAirType) + " | Source: " + escapeHtml(channel.OnAirSource) + "</div>" +
            '<div class="small-copy">Time: ' + escapeHtml(formatUtc(channel.StartUtc)) + " to " + escapeHtml(formatUtc(channel.EndUtc)) + "</div>" +
            '<div class="small-copy">Overlays: ' + escapeHtml(channel.ActiveOverlays.join(", ")) + " | Delay " + escapeHtml(channel.DelaySeconds) + "s</div>" +
            "</div>";

        renderPlayer(channel);
        renderMessages(data.Messages);
        renderSchedule(data.Upcoming);
        renderPoll(data.Poll);
    }

    function renderPlayer(channel) {
        var html = "";
        html += '<div class="logo-bug">' + escapeHtml(channel.Name) + "</div>";
        html += '<div class="safe-area"></div>';
        html += '<div class="lower-third"><strong>' + escapeHtml(channel.OnAirTitle) + "</strong><br />' + escapeHtml(channel.OnAirType + " | " + channel.OnAirSource) + "</div>";
        html += '<div class="countdown">Ends in ' + escapeHtml(countdown(channel.EndUtc)) + "</div>";
        html += '<div class="ticker">LIVE CHAT | POLLS | PREMIUM SMS | SUBSCRIBER EVENTS | MULTI-CHANNEL SIMULATION</div>';
        document.getElementById("playerStage").innerHTML = html;
    }

    function renderMessages(messages) {
        var html = "";
        var i;
        for (i = 0; i < messages.length; i++) {
            html += '<div class="message-entry"><strong>' + escapeHtml(messages[i].UserName) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(messages[i].Text) + "</div>" +
                '<div class="small-copy">' + escapeHtml(formatUtc(messages[i].CreatedUtc)) + (messages[i].BilledPremium ? " | Premium SMS" : "") + "</div></div>";
        }
        document.getElementById("viewerMessages").innerHTML = html || '<div class="small-copy">No messages yet.</div>';
    }

    function renderSchedule(schedule) {
        var html = "";
        var i;
        for (i = 0; i < schedule.length; i++) {
            html += '<div class="schedule-entry"><strong>' + escapeHtml(schedule[i].Title) + "</strong>" +
                '<div class="small-copy">' + escapeHtml(schedule[i].AssetType + " | " + formatUtc(schedule[i].StartUtc)) + "</div>" +
                '<div class="small-copy">Transition ' + escapeHtml(schedule[i].Transition) + (schedule[i].FixedStart ? " | Fixed start" : "") + "</div></div>";
        }
        document.getElementById("viewerSchedule").innerHTML = html || '<div class="small-copy">No upcoming items.</div>';
    }

    function renderPoll(poll) {
        var html = "";
        var i;
        if (!poll) {
            document.getElementById("viewerPoll").innerHTML = '<div class="small-copy">No active poll.</div>';
            return;
        }

        html += '<div class="asset-card"><strong>' + escapeHtml(poll.Question) + "</strong>";
        for (i = 0; i < poll.Options.length; i++) {
            html += '<button class="mini-btn" onclick="votePoll(\'' + poll.Id + '\',\'' + poll.Options[i].Id + '\');">' + escapeHtml(poll.Options[i].Label + " (" + poll.Options[i].Votes + ")") + "</button>";
        }
        html += '<div class="small-copy">Poll closes in ' + escapeHtml(countdown(poll.EndsUtc)) + "</div></div>";
        document.getElementById("viewerPoll").innerHTML = html;
    }

    window.votePoll = function (pollId, optionId) {
        apiCall({ action: "votePoll", pollId: pollId, optionId: optionId }, function () {
            loadViewer();
        }, "POST");
    };

    window.sendViewerMessage = function () {
        apiCall({
            action: "addMessage",
            channelId: channelRef,
            userName: document.getElementById("viewerUser").value,
            text: document.getElementById("viewerMessage").value,
            sms: document.getElementById("viewerSms").checked ? "true" : "false"
        }, function () {
            document.getElementById("viewerMessage").value = "";
            loadViewer();
        }, "POST");
    };

    window.loadViewer = loadViewer;

    window.onload = function () {
        channelRef = parseQuery() || "city-live";
        loadViewer();
        window.setInterval(loadViewer, 8000);
    };
}());
