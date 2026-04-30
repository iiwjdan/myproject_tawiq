using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.UI;

public class EventLogControl : UserControl
{
    private readonly IEventLogService _eventLogService;

    private TextBox _txtSource = null!;
    private TextBox _txtDetail = null!;
    private Button _btnLoginSuccess = null!;
    private Button _btnLoginFailed = null!;
    private Button _btnActionExecuted = null!;
    private TextBox _txtTypeFilter = null!;
    private TextBox _txtSourceFilter = null!;
    private Button _btnSearch = null!;
    private Button _btnExport = null!;
    private ListView _listView = null!;
    private System.Windows.Forms.Timer _refreshTimer = null!;

    public EventLogControl(IEventLogService eventLogService)
    {
        _eventLogService = eventLogService;
        InitializeComponent();
        SetupTimer();
    }

    private void InitializeComponent()
    {
        var topPanel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(8) };

        _txtSource = new TextBox { PlaceholderText = "Source ID (e.g. workstation-01)", Width = 200 };
        _txtDetail = new TextBox { PlaceholderText = "Detail (optional)", Width = 200 };
        _btnLoginSuccess = CreateEventButton("Log LOGIN_SUCCESS", Color.LightGreen);
        _btnLoginFailed = CreateEventButton("Log LOGIN_FAILED", Color.LightCoral);
        _btnActionExecuted = CreateEventButton("Log ACTION_EXECUTED", Color.LightBlue);

        var sourceLabel = new Label { Text = "Source:", AutoSize = true, Top = 8 };
        _txtSource.Top = 5; _txtSource.Left = 55;
        _txtDetail.Top = 5; _txtDetail.Left = 270;
        _btnLoginSuccess.Top = 35; _btnLoginSuccess.Left = 5;
        _btnLoginFailed.Top = 35; _btnLoginFailed.Left = 175;
        _btnActionExecuted.Top = 35; _btnActionExecuted.Left = 345;

        topPanel.Controls.AddRange(new Control[]
        {
            sourceLabel, _txtSource, _txtDetail,
            _btnLoginSuccess, _btnLoginFailed, _btnActionExecuted
        });

        var filterPanel = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8) };
        _txtTypeFilter = new TextBox { PlaceholderText = "Filter by type", Width = 150, Top = 8, Left = 5 };
        _txtSourceFilter = new TextBox { PlaceholderText = "Filter by source", Width = 150, Top = 8, Left = 165 };
        _btnSearch = new Button { Text = "Search", Top = 5, Left = 325, Width = 80 };
        _btnExport = new Button { Text = "Export to CSV", Top = 5, Left = 415, Width = 110 };
        _btnSearch.Click += (_, _) => RefreshLog();
        _btnExport.Click += BtnExport_Click;
        filterPanel.Controls.AddRange(new Control[] { _txtTypeFilter, _txtSourceFilter, _btnSearch, _btnExport });

        _listView = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true
        };
        _listView.Columns.Add("ID", 50);
        _listView.Columns.Add("Type", 130);
        _listView.Columns.Add("Source", 160);
        _listView.Columns.Add("Detail", 200);
        _listView.Columns.Add("Timestamp", 170);

        Controls.Add(_listView);
        Controls.Add(filterPanel);
        Controls.Add(topPanel);
    }

    private Button CreateEventButton(string text, Color color)
    {
        var btn = new Button { Text = text, Width = 165, Height = 28, BackColor = color, FlatStyle = FlatStyle.Flat };
        btn.Click += EventButton_Click;
        return btn;
    }

    private void EventButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        var source = _txtSource.Text.Trim();
        if (string.IsNullOrEmpty(source)) { MessageBox.Show("Please enter a Source ID."); return; }

        var type = btn.Text switch
        {
            var t when t.Contains("LOGIN_SUCCESS") => EventType.LOGIN_SUCCESS,
            var t when t.Contains("LOGIN_FAILED") => EventType.LOGIN_FAILED,
            _ => EventType.ACTION_EXECUTED
        };

        _eventLogService.Log(type, source, string.IsNullOrWhiteSpace(_txtDetail.Text) ? null : _txtDetail.Text.Trim());
        RefreshLog();
        (FindForm() as MainForm)?.RefreshAll();
    }

    private void SetupTimer()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 2000 };
        _refreshTimer.Tick += (_, _) => RefreshLog();
        _refreshTimer.Start();
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "events.csv" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        var events = _eventLogService.Search(
            string.IsNullOrWhiteSpace(_txtTypeFilter.Text) ? null : _txtTypeFilter.Text.Trim(),
            string.IsNullOrWhiteSpace(_txtSourceFilter.Text) ? null : _txtSourceFilter.Text.Trim());
        _eventLogService.ExportToCsv(dlg.FileName, events);
        MessageBox.Show($"Exported to {dlg.FileName}");
    }

    public void RefreshLog()
    {
        var events = _eventLogService.Search(
            string.IsNullOrWhiteSpace(_txtTypeFilter.Text) ? null : _txtTypeFilter.Text.Trim(),
            string.IsNullOrWhiteSpace(_txtSourceFilter.Text) ? null : _txtSourceFilter.Text.Trim());

        _listView.BeginUpdate();
        _listView.Items.Clear();
        foreach (var e in events)
        {
            var item = new ListViewItem(e.Id.ToString());
            item.SubItems.Add(e.EventType.ToString());
            item.SubItems.Add(e.SourceId);
            item.SubItems.Add(e.Detail ?? string.Empty);
            item.SubItems.Add(e.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            _listView.Items.Add(item);
        }
        _listView.EndUpdate();
    }
}
