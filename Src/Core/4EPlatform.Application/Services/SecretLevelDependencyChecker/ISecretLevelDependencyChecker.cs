namespace _4EPlatform.Application.Services.SecretLevelDependencyChecker;

public interface ISecretLevelDependencyChecker
{
    Task<SecretLevelDependencyResult> CheckDependenciesAsync(Guid secretLevelId, CancellationToken cancellationToken = default);
}

public record SecretLevelDependencyResult(
    bool IsUsed, 
    bool HasError = false, 
    string? UsedInService = null, 
    string? ErrorMessage = null);