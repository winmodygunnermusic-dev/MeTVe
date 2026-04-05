<%@ Page Language="C#" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>MeTVe</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" type="text/css" href="Content/app.css" />
</head>
<body class="operator-body">
    <div class="shell">
        <div class="masthead">
            <div class="brand-block">
                <div class="brand-kicker">Legacy Virtual TV Network Suite</div>
                <h1>MeTVe</h1>
                <p>Legacy Windows-ready browser TV platform for channel playout, live assist, monetization, interactivity, and multi-channel broadcasting.</p>
            </div>
            <div class="toolbar">
                <a class="btn secondary" href="Viewer.aspx" target="_blank">Open Viewer</a>
                <a class="btn secondary" href="Api/PlatformApi.ashx?action=dashboard" target="_blank">Raw API</a>
                <button type="button" class="btn" onclick="createChannel();">Create Channel</button>
                <button type="button" class="btn accent" onclick="loadDashboard();">Refresh</button>
            </div>
        </div>

        <div class="panel summary-panel">
            <div class="panel-title">Network Summary</div>
            <div id="summaryCards" class="metric-row"></div>
        </div>

        <div class="panel">
            <div class="panel-title">Operator Console</div>
            <div id="channelCards"></div>
        </div>

        <div class="panel">
            <div class="panel-title">24/7 Schedule Grid</div>
            <div class="panel-hint">Drag assets from the library into any hour slot. Fixed-start content stays locked; gaps can be filled automatically.</div>
            <div id="timeline"></div>
        </div>

        <div class="split-row">
            <div class="panel split-panel">
                <div class="panel-title">Global Media Library</div>
                <div class="panel-hint">Formats: MP4, MOV, AVI, MPEG-2, TS, MKV, WebM. Includes videos, songs, promos, ads, archive clips, flash content, and image reels.</div>
                <input type="text" id="librarySearch" class="text-input" placeholder="Filter library by name, category, or tag" onkeyup="renderLibrary();" />
                <div id="libraryStats" class="mini-summary"></div>
                <div id="libraryList" class="asset-list"></div>
            </div>
            <div class="panel split-panel">
                <div class="panel-title">Interactive Control</div>
                <div class="field-row">
                    <select id="messageChannel" class="text-input"></select>
                </div>
                <div class="field-row">
                    <input type="text" id="messageUser" class="text-input" value="Studio Operator" />
                </div>
                <div class="field-row">
                    <textarea id="messageText" class="text-input tall" placeholder="Send a chat or SMS-style message to on-air overlays"></textarea>
                </div>
                <label class="checkbox-row"><input type="checkbox" id="messageSms" /> Simulate premium SMS billing</label>
                <button type="button" class="btn accent" onclick="submitMessage();">Send Message</button>
                <div id="pollBoard"></div>
            </div>
        </div>

        <div class="split-row">
            <div class="panel split-panel">
                <div class="panel-title">System Health, Automation, and Sync</div>
                <div id="systemHealth"></div>
                <div id="automationRules"></div>
                <div id="syncJobs"></div>
                <div id="usersList"></div>
            </div>
            <div class="panel split-panel">
                <div class="panel-title">Campaigns and Revenue</div>
                <div id="campaignsList"></div>
                <div class="panel-title sub-title">Export Payload</div>
                <textarea id="exportBox" class="text-input export-box" readonly="readonly"></textarea>
            </div>
        </div>

        <div class="split-row">
            <div class="panel split-panel">
                <div class="panel-title">Alerts</div>
                <div id="alertsList"></div>
            </div>
            <div class="panel split-panel">
                <div class="panel-title">Audit Trail</div>
                <div id="auditList"></div>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="Scripts/app.js"></script>
</body>
</html>
