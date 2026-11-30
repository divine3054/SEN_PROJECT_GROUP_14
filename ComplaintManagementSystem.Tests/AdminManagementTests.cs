using ComplaintManagementSystem.Models;
using ComplaintManagementSystem.Services;
using Xunit;

namespace ComplaintManagementSystem.Tests;

public sealed class AdminManagementTests : IDisposable
{
    private readonly TestWorkspace _workspace = new();
    private readonly ComplaintService _service = new();
    private readonly User _admin;
    private readonly User _agent;

    public AdminManagementTests()
    {
        _admin = _service.Authenticate("admin1", "admin123")!;
        _agent = _service.Authenticate("agent1", "agent123")!;
    }

    [Fact]
    public void ADMIN01_CreateAgentStoresHashAndSurvivesServiceRestart()
    {
        var created = _service.CreateSupportAgent(_admin, "  new.agent  ", "safe-pass-2026");

        Assert.Equal("new.agent", created.Username);
        Assert.Equal(UserRole.SupportAgent, created.Role);
        Assert.NotEqual("safe-pass-2026", created.PasswordHash);
        Assert.Equal(UserRole.SupportAgent, new ComplaintService().Authenticate("NEW.AGENT", "safe-pass-2026")?.Role);
    }

    [Fact]
    public void ADMIN02_DuplicateNamesAndShortPasswordsAreRejected()
    {
        Assert.Throws<InvalidOperationException>(() => _service.CreateSupportAgent(_admin, "AGENT1", "safe-pass-2026"));
        Assert.Throws<ArgumentException>(() => _service.CreateSupportAgent(_admin, "new.agent", "short"));
        Assert.DoesNotContain(_service.GetSupportAgents(_admin), user => user.Username == "new.agent");
    }

    [Fact]
    public void ADMIN03_ListAndRemoveAgentKeepsAtLeastOneAgent()
    {
        var created = _service.CreateSupportAgent(_admin, "second.agent", "safe-pass-2026");
        Assert.Equal(2, _service.GetSupportAgents(_admin).Count);
        Assert.True(_service.DeleteSupportAgent(_admin, created.Id));
        Assert.Single(_service.GetSupportAgents(_admin));
        Assert.Throws<InvalidOperationException>(() => _service.DeleteSupportAgent(_admin, _service.GetSupportAgents(_admin).Single().Id));
    }

    [Fact]
    public void ADMIN04_NonAdminCannotUseAdministratorOperations()
    {
        Assert.Throws<UnauthorizedAccessException>(() => _service.GetSupportAgents(_agent));
        Assert.Throws<UnauthorizedAccessException>(() => _service.CreateSupportAgent(_agent, "new.agent", "safe-pass-2026"));
        Assert.Throws<UnauthorizedAccessException>(() => _service.DeleteSupportAgent(_agent, _agent.Id));
        Assert.Throws<UnauthorizedAccessException>(() => _service.GetComplaintSummary(_agent));
    }

    [Fact]
    public void ADMIN05_TicketSummaryGroupsByStatusAndCategory()
    {
        var pending = _service.SubmitComplaint("customer1", "Billing issue", ComplaintCategory.Billing, "Details");
        var resolved = _service.SubmitComplaint("customer1", "Service issue", ComplaintCategory.Service, "Details");
        Assert.True(_service.UpdateComplaintStatus(resolved.ReferenceNumber, ComplaintStatus.Resolved, ComplaintCategory.Service, "Fixed"));

        var summary = _service.GetComplaintSummary(_admin);
        Assert.Equal(2, summary.Total);
        Assert.Equal(1, summary.Pending);
        Assert.Equal(1, summary.Resolved);
        Assert.Equal(1, summary.ByCategory[ComplaintCategory.Billing]);
        Assert.Equal(1, summary.ByCategory[ComplaintCategory.Service]);
        Assert.Equal(ComplaintStatus.Pending, _service.TrackByReference(pending.ReferenceNumber)!.Status);
    }

    public void Dispose() => _workspace.Dispose();
}
