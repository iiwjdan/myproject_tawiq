using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.UI;

public class DashboardControl : UserControl
{
    private readonly IEventLogService _eventLogService;
    private readonly IAlertRepository _alertRepository;

    private Label _lblStatusValue = null!;
    private Label _lblEventCount = null!;
    private Label _lblAlertCount = null!;
    private ListBox _recentEventsList = null!;
    private System.Windows.Forms.Timer _refreshTimer = null!;

    public DashboardControl(IEventLogService eventLogService, IAlertRepository alertRepository)
    {
        _eventLogService = eventLogService;
        _alertRepository = alertRepository;
        InitializeComponent();
        SetupTimer();
    }

    private void InitializeComponent()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            Padding = new Padding(16)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var lblStatusTitle = new Label { Text = "Threat Status:", Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };
        _lblStatusValue = new Label { Text = "Normal", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Green, AutoSize = true };
        _lblEventCount = new Label { Text = "Total Events: 0", Font = new Font("Segoe UI", 10), AutoSize = true };
        _lblAlertCount = new Label { Text = "Total Alerts: 0", Font = new Font("Segoe UI", 10), AutoSize = true };

        var lblRecent = new Label { Text = "Recent Events (last 10):", Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
        _recentEventsList = new ListBox { Height = 150, Dock = DockStyle.Fill };

        layout.Controls.Add(lblStatusTitle, 0, 0);
        layout.Controls.Add(_lblStatusValue, 1, 0);
        layout.Controls.Add(_lblEventCount, 0, 1);
        layout.Controls.Add(_lblAlertCount, 0, 2);
        layout.Controls.Add(lblRecent, 0, 3);
        layout.SetColumnSpan(_recentEventsList, 2);
        layout.Controls.Add(_recentEventsList, 0, 4);

        Controls.Add(layout);
    }

    private void SetupTimer()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _refreshTimer.Tick += (_, _) => RefreshDashboard();
        _refreshTimer.Start();
    }

    public new void Refresh() => RefreshDashboard();

    private void RefreshDashboard()
    {
        var alerts = _alertRepository.GetAll().ToList();
        var events = _eventLogService.GetAll().ToList();

        _lblEventCount.Text = $"Total Events: {events.Count}";
        _lblAlertCount.Text = $"Total Alerts: {alerts.Count}";
        UpdateThreatStatus(alerts);
        UpdateRecentEvents(events);
    }

    private void UpdateThreatStatus(List<Alert> alerts)
    {
        if (alerts.Any(a => a is HighAlert))
        {
            _lblStatusValue.Text = "Critical";
            _lblStatusValue.ForeColor = Color.Red;
        }
        else if (alerts.Any(a => a is MediumAlert))
        {
            _lblStatusValue.Text = "Warning";
            _lblStatusValue.ForeColor = Color.Orange;
        }
        else
        {
            _lblStatusValue.Text = "Normal";
            _lblStatusValue.ForeColor = Color.Green;
        }
    }

    private void UpdateRecentEvents(List<Models.SystemEvent> events)
    {
        _recentEventsList.BeginUpdate();
        _recentEventsList.Items.Clear();
        foreach (var e in events.Take(10))
            _recentEventsList.Items.Add($"{e.CreatedAt.ToLocalTime():HH:mm:ss}  {e.EventType,-20}  {e.SourceId}");
        _recentEventsList.EndUpdate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _refreshTimer?.Dispose();
        base.Dispose(disposing);
    }
}
