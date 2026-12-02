using System.Text.Json;
using ComplaintManagementSystem.Models;
using ComplaintManagementSystem.Services;

namespace ComplaintManagementSystem.Forms;

/// <summary>Administrator dashboard for agent accounts and ticket totals.</summary>
public sealed class AdminForm : Form
{
    private readonly ComplaintService _service;
    private readonly User _administrator;
    private readonly IFormFeedback _feedback;
    private readonly IAdminConfirmation _confirmation;
    private readonly DataGridView _agents = new()
    {
        Name = "dgvAgents", Dock = DockStyle.Fill, ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoGenerateColumns = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = SystemColors.Window
    };
    private readonly TextBox _username = new() { Name = "txtAgentUsername", Width = 190, PlaceholderText = "New agent username" };
    private readonly TextBox _password = new() { Name = "txtAgentPassword", Width = 190, UseSystemPasswordChar = true, PlaceholderText = "Temporary password (8+ chars)" };
    private readonly Button _add = new() { Name = "btnAddAgent", Text = "Add agent", AutoSize = true };
    private readonly Button _delete = new() { Name = "btnDeleteAgent", Text = "Remove selected agent", AutoSize = true };
    private readonly Button _refreshAgents = new() { Name = "btnRefreshAgents", Text = "Refresh", AutoSize = true };
    private readonly Label _summary = new() { Name = "lblTicketSummary", Dock = DockStyle.Top, AutoSize = true, Font = new Font("Segoe UI", 12F), Padding = new Padding(12), MaximumSize = new Size(820, 0) };
    private readonly Label _categories = new() { Name = "lblCategorySummary", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12), MaximumSize = new Size(820, 0) };

    public AdminForm(ComplaintService service, User administrator, IFormFeedback? feedback = null, IAdminConfirmation? confirmation = null)
    {
        if (administrator.Role != UserRole.Admin) throw new UnauthorizedAccessException("Administrator access is required.");
        _service = service;
        _administrator = administrator;
        _feedback = feedback ?? MessageBoxFeedback.Default;
        _confirmation = confirmation ?? MessageBoxAdminConfirmation.Default;
        Text = $"Administrator Workspace - {administrator.Username}";
        Name = "AdminForm";
        Font = new Font("Segoe UI", 10F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(900, 620);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterScreen;

        var tabs = new TabControl { Name = "tabAdmin", Dock = DockStyle.Fill };
        var summaryTab = new TabPage("Ticket Summary");
        var agentsTab = new TabPage("Agent Accounts");
        tabs.TabPages.AddRange([summaryTab, agentsTab]);
        var refreshSummary = new Button { Name = "btnRefreshSummary", Text = "Refresh summary", AutoSize = true, Margin = new Padding(12) };
        refreshSummary.Click += (_, _) => LoadSummary();
        var summaryLayout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(18), ColumnCount = 1 };
        summaryLayout.Controls.Add(new Label { Text = "Complaint overview", AutoSize = true, Font = new Font(Font, FontStyle.Bold), Padding = new Padding(12) });
        summaryLayout.Controls.Add(_summary);
        summaryLayout.Controls.Add(_categories);
        summaryLayout.Controls.Add(refreshSummary);
        summaryTab.Controls.Add(summaryLayout);

        _agents.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUsername", HeaderText = "Username", DataPropertyName = nameof(User.Username), FillWeight = 70 });
        _agents.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRole", HeaderText = "Role", DataPropertyName = nameof(User.Role), FillWeight = 30 });
        _agents.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Account ID", DataPropertyName = nameof(User.Id), Visible = false });
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(8) };
        actions.Controls.AddRange([_username, _password, _add, _delete, _refreshAgents]);
        var agentLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(12) };
        agentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        agentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        agentLayout.Controls.Add(actions, 0, 0);
        agentLayout.Controls.Add(_agents, 0, 1);
        agentsTab.Controls.Add(agentLayout);
        Controls.Add(tabs);

        _add.Click += (_, _) => AddAgent();
        _delete.Click += (_, _) => DeleteAgent();
        _refreshAgents.Click += (_, _) => LoadAgents();
        LoadSummary();
        LoadAgents();
    }

    private void LoadSummary()
    {
        try
        {
            var result = _service.GetComplaintSummary(_administrator);
            _summary.Text = $"Total tickets: {result.Total}\nPending: {result.Pending}  |  In progress: {result.InProgress}\nResolved: {result.Resolved}  |  Closed: {result.Closed}";
            _categories.Text = "By category\n" + string.Join("  |  ", Enum.GetValues<ComplaintCategory>()
                .Select(category => $"{category}: {result.ByCategory.GetValueOrDefault(category)}"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _summary.Text = "Ticket summary could not be loaded.";
            _feedback.Show(this, ex.Message, "Summary unavailable", MessageBoxIcon.Error);
        }
    }

    private void LoadAgents(string? selectId = null)
    {
        try
        {
            var agents = _service.GetSupportAgents(_administrator);
            _agents.DataSource = agents;
            if (selectId is not null)
                foreach (DataGridViewRow row in _agents.Rows)
                    if (row.DataBoundItem is User user && user.Id == selectId) row.Selected = true;
            _delete.Enabled = agents.Count > 1;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _feedback.Show(this, ex.Message, "Accounts unavailable", MessageBoxIcon.Error);
        }
    }

    private void AddAgent()
    {
        try
        {
            var agent = _service.CreateSupportAgent(_administrator, _username.Text, _password.Text);
            _username.Clear();
            _password.Clear();
            LoadAgents(agent.Id);
            _feedback.Show(this, $"Support Agent '{agent.Username}' was created.", "Agent added", MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or IOException or UnauthorizedAccessException or JsonException)
        {
            _feedback.Show(this, ex.Message, "Agent not added", MessageBoxIcon.Warning);
        }
    }

    private void DeleteAgent()
    {
        if (_agents.SelectedRows.Count != 1 || _agents.SelectedRows[0].DataBoundItem is not User selected) return;
        if (!_confirmation.ConfirmRemove(this, selected.Username)) return;
        try
        {
            if (_service.DeleteSupportAgent(_administrator, selected.Id))
            {
                LoadAgents();
                _feedback.Show(this, $"Support Agent '{selected.Username}' was removed.", "Agent removed", MessageBoxIcon.Information);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or UnauthorizedAccessException or JsonException)
        {
            _feedback.Show(this, ex.Message, "Agent not removed", MessageBoxIcon.Warning);
        }
    }
}

public interface IAdminConfirmation
{
    bool ConfirmRemove(IWin32Window owner, string username);
}

public sealed class MessageBoxAdminConfirmation : IAdminConfirmation
{
    public static IAdminConfirmation Default { get; } = new MessageBoxAdminConfirmation();

    public bool ConfirmRemove(IWin32Window owner, string username) =>
        MessageBox.Show(owner, $"Remove Support Agent '{username}'?", "Confirm account removal",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
}
