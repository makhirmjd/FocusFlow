using FocusFlow.Core.Application.Abstractions;

namespace FocusFlow.Infrastructure.Identity;

public class FakeCurrentUserService : ICurrentUserService
{
    public string? UserId => "dev-user-123";
    public string? DisplayName => "Developer";
}
