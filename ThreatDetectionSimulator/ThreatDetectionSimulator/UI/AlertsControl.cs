using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models.Alerts;

namespace ThreatDetectionSimulator.UI;

public class AlertsControl : UserControl
{
    private readonly IAlertRepository _alertRepository;
    private ListView _listView = null!;
    private System.Windows.Forms.Timer _refreshTimer = null!;

    public AlertsControl(IAlertRepository alertRepository)
    {
        _alertRepository = alertRepository;
        InitializeComponent();
        SetupTimer();
    }

    private void InitializeComponent()
    {
        _listView = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            OwnerDraw = false
        };
        _listView.Columns.Add("ID", 50);
        _listView.Columns.Add("Severity", 80);
        _listView.Columns.Add("Title", 200);
        _listView.Columns.Add("Message", 350);
        _listView.Columns.Add("Timestamp", 170);

        Controls.Add(_listView);
    }

    private void SetupTimer()
    {
        _refreshTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _refreshTimer.Tick += (_, _) => RefreshAlerts();
        _refreshTimer.Start();
    }

    public void RefreshAlerts()
    {
        var alerts = _alertRepository.GetAll().ToList();

        _listView.BeginUpdate();
        _listView.Items.Clear();
        foreach (var alert in alerts)
        {
            var item = new ListViewItem(alert.Id.ToString());
            item.SubItems.Add(alert.GetSeverityLabel());
            item.SubItems.Add(alert.Title);
            item.SubItems.Add(alert.Message);
            item.SubItems.Add(alert.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
            item.BackColor = alert.GetDisplayColor();
            _listView.Items.Add(item);
        }
        _listView.EndUpdate();
    }
}
