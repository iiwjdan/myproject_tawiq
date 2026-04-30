using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Models;

namespace ThreatDetectionSimulator.UI;

public class MainForm : Form
{
    private readonly IEventLogService _eventLogService;
    private readonly IAlertRepository _alertRepository;

    private TabControl _tabControl = null!;
    private TabPage _tabDashboard = null!;
    private TabPage _tabEventLog = null!;
    private TabPage _tabAlerts = null!;

    private DashboardControl _dashboardControl = null!;
    private EventLogControl _eventLogControl = null!;
    private AlertsControl _alertsControl = null!;

    public MainForm(IEventLogService eventLogService, IAlertRepository alertRepository)
    {
        _eventLogService = eventLogService;
        _alertRepository = alertRepository;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Threat Detection Simulator";
        Size = new Size(1000, 700);
        MinimumSize = new Size(800, 600);
        StartPosition = FormStartPosition.CenterScreen;

        _tabControl = new TabControl { Dock = DockStyle.Fill };

        _tabDashboard = new TabPage("Dashboard");
        _tabEventLog = new TabPage("Event Log");
        _tabAlerts = new TabPage("Alerts");

        _dashboardControl = new DashboardControl(_eventLogService, _alertRepository) { Dock = DockStyle.Fill };
        _eventLogControl = new EventLogControl(_eventLogService) { Dock = DockStyle.Fill };
        _alertsControl = new AlertsControl(_alertRepository) { Dock = DockStyle.Fill };

        _tabDashboard.Controls.Add(_dashboardControl);
        _tabEventLog.Controls.Add(_eventLogControl);
        _tabAlerts.Controls.Add(_alertsControl);

        _tabControl.TabPages.AddRange(new[] { _tabDashboard, _tabEventLog, _tabAlerts });
        Controls.Add(_tabControl);

        Load += (_, _) => RefreshAll();
        Application.ThreadException += (_, e) =>
            MessageBox.Show($"An error occurred: {e.Exception.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public void RefreshAll()
    {
        _dashboardControl.Refresh();
        _eventLogControl.RefreshLog();
        _alertsControl.RefreshAlerts();
    }

    public void RunSimulation()
    {
        // US6: simulate burst to trigger all three detection rules
        var sources = new[] { "sim-host-01", "sim-host-02" };

        // Trigger ConsecutiveFailedLoginsRule (5+ LOGIN_FAILED from same source)
        for (int i = 0; i < 6; i++)
            _eventLogService.Log(EventType.LOGIN_FAILED, sources[0]);

        // Trigger ExcessiveActionsRule (16 ACTION_EXECUTED in 2 min)
        for (int i = 0; i < 16; i++)
            _eventLogService.Log(EventType.ACTION_EXECUTED, sources[1]);

        // Trigger EventFloodRule (total events > 20 in 1 min — already done above)
        for (int i = 0; i < 3; i++)
            _eventLogService.Log(EventType.LOGIN_SUCCESS, sources[0]);

        RefreshAll();
        MessageBox.Show("Simulation complete. Check the Alerts tab.", "Simulation Done",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
