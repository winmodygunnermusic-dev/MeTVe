<%@ Page Language="C#" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>MeTVe Viewer</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" type="text/css" href="Content/app.css" />
</head>
<body class="viewer-body">
    <div class="shell viewer-shell">
        <div class="masthead viewer-head">
            <div class="brand-block">
                <div class="brand-kicker">Interactive Channel Viewer</div>
                <h1 id="viewerTitle">Loading Channel...</h1>
                <p id="viewerMeta">Simulated channel output with branding, overlays, chat, poll, and upcoming schedule.</p>
            </div>
            <div class="toolbar">
                <a class="btn secondary" href="Default.aspx">Back To Control</a>
                <button type="button" class="btn accent" onclick="loadViewer();">Refresh</button>
            </div>
        </div>

        <div class="split-row">
            <div class="panel split-panel wide">
                <div id="playerStage" class="player-stage"></div>
                <div id="onAirMeta"></div>
            </div>
            <div class="panel split-panel narrow">
                <div class="panel-title">Vote and Chat</div>
                <div id="viewerPoll"></div>
                <div class="field-row">
                    <input type="text" id="viewerUser" class="text-input" value="Viewer" />
                </div>
                <div class="field-row">
                    <textarea id="viewerMessage" class="text-input tall" placeholder="Send a dedication or message to the channel"></textarea>
                </div>
                <label class="checkbox-row"><input type="checkbox" id="viewerSms" /> Premium SMS simulation</label>
                <button type="button" class="btn accent" onclick="sendViewerMessage();">Submit</button>
            </div>
        </div>

        <div class="split-row">
            <div class="panel split-panel">
                <div class="panel-title">Live Messages</div>
                <div id="viewerMessages"></div>
            </div>
            <div class="panel split-panel">
                <div class="panel-title">Upcoming Schedule</div>
                <div id="viewerSchedule"></div>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="Scripts/viewer.js"></script>
</body>
</html>
