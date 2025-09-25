namespace FocusFlow.Core.Application.Abstractions;

public interface ICurrentUserService
{
    string? UserId { get; }
    string? DisplayName { get; }
}
