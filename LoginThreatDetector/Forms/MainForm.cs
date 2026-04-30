using LoginThreatDetector.Factory;
using LoginThreatDetector.Models;
using LoginThreatDetector.Template;

namespace LoginThreatDetector.Forms;

public class MainForm : Form
{
    private readonly List<LoginLog> _logs = [];

    // ── Colour palette ───────────────────────────────────────────────
    private static readonly Color BgDeep       = Color.FromArgb(13,  17,  23);
    private static readonly Color BgPanel      = Color.FromArgb(22,  27,  34);
    private static readonly Color BgHeader     = Color.FromArgb(12,  44,  84);
    private static readonly Color BgInput      = Color.FromArgb(33,  38,  45);
    private static readonly Color BgGridHeader = Color.FromArgb(28,  33,  40);
    private static readonly Color BgSelected   = Color.FromArgb(31,  77,  120);
    private static readonly Color TextPrimary  = Color.FromArgb(230, 237, 243);
    private static readonly Color TextMuted    = Color.FromArgb(139, 148, 158);
    private static readonly Color AccentBlue   = Color.FromArgb(31,  111, 235);
    private static readonly Color BtnFailed    = Color.FromArgb(163,  32,  32);
    private static readonly Color BtnSuccess   = Color.FromArgb( 28, 120,  50);
    private static readonly Color GridBorder   = Color.FromArgb(48,   54,  61);
    private static readonly Color ThreatRed    = Color.FromArgb(255,  85,  85);
    private static readonly Color SafeGreen    = Color.FromArgb( 50, 215,  75);

    private TextBox      usernameTextBox  = null!;
    private Button       addFailedButton  = null!;
    private Button       addSuccessButton = null!;
    private Button       analyzeButton    = null!;
    private DataGridView logsGrid         = null!;
    private Label        resultLabel      = null!;

    public MainForm()
    {
        Text            = "Login Threat Detector";
        Size            = new Size(780, 580);
        MinimumSize     = new Size(620, 480);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = BgDeep;
        ForeColor       = TextPrimary;
        Font            = new Font("Segoe UI", 9.5f);
        InitializeControls();
    }

    private void InitializeControls()
    {
        BuildTitlePanel();
        BuildInputPanel();
        BuildResultLabel();
        BuildGrid();
    }

    // ── Title bar ────────────────────────────────────────────────────

    private void BuildTitlePanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = BgHeader };

        var title = new Label
        {
            Text      = "🔒  LOGIN THREAT DETECTOR",
            AutoSize  = false,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = TextPrimary,
            BackColor = Color.Transparent,
            Padding   = new Padding(18, 0, 0, 0)
        };

        var subtitle = new Label
        {
            Text      = "Monitor · Detect · Respond",
            AutoSize  = false,
            Dock      = DockStyle.Right,
            Width     = 220,
            TextAlign = ContentAlignment.MiddleRight,
            Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            ForeColor = TextMuted,
            BackColor = Color.Transparent,
            Padding   = new Padding(0, 0, 18, 0)
        };

        panel.Controls.Add(title);
        panel.Controls.Add(subtitle);
        Controls.Add(panel);
    }

    // ── Input row ────────────────────────────────────────────────────

    private void BuildInputPanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = BgPanel };

        usernameTextBox = new TextBox
        {
            Width       = 195,
            PlaceholderText = "Enter username…",
            BackColor   = BgInput,
            ForeColor   = TextPrimary,
            BorderStyle = BorderStyle.FixedSingle,
            Font        = new Font("Segoe UI", 10f)
        };

        addFailedButton  = MakeButton("Add Failed Login",  BtnFailed,  148);
        addSuccessButton = MakeButton("Add Success Login", BtnSuccess, 154);
        analyzeButton    = MakeButton("⚡  Analyze Logs",   AccentBlue, 140);

        addFailedButton.Click  += AddFailedButton_Click;
        addSuccessButton.Click += AddSuccessButton_Click;
        analyzeButton.Click    += AnalyzeButton_Click;

        // vertically centre controls in panel
        panel.SizeChanged += (_, _) => CentreInPanel(panel);
        panel.Controls.AddRange([usernameTextBox, addFailedButton, addSuccessButton, analyzeButton]);
        CentreInPanel(panel);

        // thin separator line below the input row
        var separator = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = GridBorder };
        panel.Controls.Add(separator);

        Controls.Add(panel);
    }

    private void CentreInPanel(Panel panel)
    {
        const int gap = 10;
        int x = 18;
        int panelH = panel.ClientSize.Height > 0 ? panel.ClientSize.Height : 62;
        foreach (Control ctrl in new Control[] { usernameTextBox, addFailedButton, addSuccessButton, analyzeButton })
        {
            ctrl.Location = new Point(x, (panelH - ctrl.Height) / 2);
            x += ctrl.Width + gap;
        }
    }

    // ── Result label ─────────────────────────────────────────────────

    private void BuildResultLabel()
    {
        resultLabel = new Label
        {
            Dock      = DockStyle.Bottom,
            Height    = 54,
            TextAlign = ContentAlignment.MiddleCenter,
            Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
            BackColor = BgPanel,
            ForeColor = TextMuted,
            Text      = "— run analysis to see result —"
        };

        // top border on result panel
        var topLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = GridBorder };

        Controls.Add(resultLabel);
        Controls.Add(topLine);
    }

    // ── Data grid ────────────────────────────────────────────────────

    private void BuildGrid()
    {
        logsGrid = new DataGridView
        {
            Dock         = DockStyle.Fill,
            ReadOnly     = true,
            AllowUserToAddRows    = false,
            AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible     = false,
            BorderStyle           = BorderStyle.None,
            CellBorderStyle       = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor             = GridBorder,
            BackgroundColor       = BgDeep,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = BgDeep,
                ForeColor          = TextPrimary,
                SelectionBackColor = BgSelected,
                SelectionForeColor = TextPrimary,
                Font               = new Font("Consolas", 9.5f),
                Padding            = new Padding(10, 0, 10, 0)
            },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = BgPanel,
                ForeColor          = TextPrimary,
                SelectionBackColor = BgSelected,
                SelectionForeColor = TextPrimary
            },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = BgGridHeader,
                ForeColor          = TextMuted,
                Font               = new Font("Segoe UI", 9f, FontStyle.Bold),
                SelectionBackColor = BgGridHeader,
                SelectionForeColor = TextMuted,
                Padding            = new Padding(10, 0, 10, 0)
            },
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight         = 38,
            RowTemplate                 = { Height = 36 }
        };
        logsGrid.EnableHeadersVisualStyles = false;

        logsGrid.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Username",  HeaderText = "USERNAME",  FillWeight = 120 });
        logsGrid.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Status",    HeaderText = "STATUS",    FillWeight = 55 });
        logsGrid.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Timestamp", HeaderText = "TIMESTAMP", FillWeight = 110 });

        // colour the Status cell: red for FAILED, green for SUCCESS
        logsGrid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex != 1 || e.Value is null) return;
            e.CellStyle.ForeColor = e.Value.ToString() == "FAILED" ? ThreatRed : SafeGreen;
            e.CellStyle.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            e.FormattingApplied   = true;
        };

        Controls.Add(logsGrid);
    }

    // ── Button factory ───────────────────────────────────────────────

    private static Button MakeButton(string text, Color back, int width)
    {
        var btn = new Button
        {
            Text      = text,
            Width     = width,
            Height    = 34,
            FlatStyle = FlatStyle.Flat,
            BackColor = back,
            ForeColor = Color.White,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize          = 0;
        btn.FlatAppearance.MouseOverBackColor  = Lighten(back, 30);
        btn.FlatAppearance.MouseDownBackColor  = Darken(back, 20);
        return btn;
    }

    private static Color Lighten(Color c, int delta) =>
        Color.FromArgb(Math.Min(c.R + delta, 255),
                       Math.Min(c.G + delta, 255),
                       Math.Min(c.B + delta, 255));

    private static Color Darken(Color c, int delta) =>
        Color.FromArgb(Math.Max(c.R - delta, 0),
                       Math.Max(c.G - delta, 0),
                       Math.Max(c.B - delta, 0));

    // ── Event handlers — logic unchanged ─────────────────────────────

    private void AddFailedButton_Click(object? sender, EventArgs e)
    {
        _logs.Add(new LoginLog(usernameTextBox.Text, "FAILED", DateTime.Now));
        RefreshGrid();
    }

    private void AddSuccessButton_Click(object? sender, EventArgs e)
    {
        _logs.Add(new LoginLog(usernameTextBox.Text, "SUCCESS", DateTime.Now));
        RefreshGrid();
    }

    private void AnalyzeButton_Click(object? sender, EventArgs e)
    {
        var strategy = StrategyFactory.Create("failed");
        var analyzer = new LoginLogAnalyzer(_logs, strategy);
        var result   = analyzer.AnalyzeLogs();

        resultLabel.Text      = result == "Threat Detected" ? "⚠   THREAT DETECTED" : "✔   SYSTEM SAFE";
        resultLabel.ForeColor = result == "Threat Detected" ? ThreatRed : SafeGreen;
    }

    private void RefreshGrid()
    {
        logsGrid.Rows.Clear();
        foreach (var log in _logs)
            logsGrid.Rows.Add(log.Username, log.Status, log.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));
    }
}
