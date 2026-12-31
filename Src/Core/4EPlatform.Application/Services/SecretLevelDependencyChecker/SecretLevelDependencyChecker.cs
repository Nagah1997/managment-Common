using _4EPlatform.Application.IClientGrpc.RelatedLKSecretLevel;
using Grpc.Core;

namespace _4EPlatform.Application.Services.SecretLevelDependencyChecker;

public class SecretLevelDependencyChecker : ISecretLevelDependencyChecker
{
    private readonly IRelatedLKSecretLevel _relatedLKSecretLevel;

    public SecretLevelDependencyChecker(IRelatedLKSecretLevel relatedLKSecretLevel)
    {
        _relatedLKSecretLevel = relatedLKSecretLevel;
    }

    public async Task<SecretLevelDependencyResult> CheckDependenciesAsync(
        Guid secretLevelId,
        CancellationToken cancellationToken = default)
    {
        var idList = new List<string> { secretLevelId.ToString() };

        try
        {
            var checkTasks = new List<Task<(bool isUsed, bool hasError, string serviceName, string? errorMessage)>>
            {
                Task.Run(() => CheckStudy(idList), cancellationToken),
                Task.Run(() => CheckDocumentArchive(idList), cancellationToken),
                //Task.Run(() => CheckTasks(idList), cancellationToken),
                //Task.Run(() => CheckShares(idList), cancellationToken),
                Task.Run(() => CheckUserManagement(idList), cancellationToken)
            };

            var results = await Task.WhenAll(checkTasks);

            var errorResult = results.FirstOrDefault(r => r.hasError);
            if (errorResult.hasError)
            {
                return new SecretLevelDependencyResult(
                    IsUsed: false,
                    HasError: true,
                    UsedInService: errorResult.serviceName,
                    ErrorMessage: errorResult.errorMessage);
            }

            // Check if used in any service
            var usedIn = results.FirstOrDefault(r => r.isUsed);
            if (usedIn.isUsed)
            {
                return new SecretLevelDependencyResult(
                    IsUsed: true,
                    HasError: false,
                    UsedInService: usedIn.serviceName);
            }

            return new SecretLevelDependencyResult(IsUsed: false);
        }
        catch (Exception ex)
        {
            return new SecretLevelDependencyResult(
                IsUsed: false,
                HasError: true,
                ErrorMessage: ex.Message);
        }
    }

    private (bool isUsed, bool hasError, string serviceName, string? errorMessage) CheckStudy(List<string> ids)
    {
        try
        {
            var result = _relatedLKSecretLevel.GetAllRelatedLKSecretLevelForStudy(ids);
            
            // If result is null, treat as service unavailable
            if (result is null)
                return (false, true, "Study", "Service unavailable");
                
            return (result.Count > 0, false, "Study", null);
        }
        catch (RpcException ex)
        {
            return (false, true, "Study", $"gRPC error: {ex.Status.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, true, "Study", ex.Message);
        }
    }

    private (bool isUsed, bool hasError, string serviceName, string? errorMessage) CheckDefenses(List<string> ids)
    {
        try
        {
            var result = _relatedLKSecretLevel.GetAllRelatedLKSecretLevelForDefenses(ids);
            
            if (result is null)
                return (false, true, "Defenses", "Service unavailable");
                
            return (result.Count > 0, false, "Defenses", null);
        }
        catch (RpcException ex)
        {
            return (false, true, "Defenses", $"gRPC error: {ex.Status.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, true, "Defenses", ex.Message);
        }
    }

    private (bool isUsed, bool hasError, string serviceName, string? errorMessage) CheckDocumentArchive(List<string> ids)
    {
        try
        {
            var result = _relatedLKSecretLevel.GetAllRelatedLKSecretLevelForDocumentArchive(ids);
            
            if (result is null)
                return (false, true, "DocumentArchive", "Service unavailable");
                
            return (result.Count > 0, false, "DocumentArchive", null);
        }
        catch (RpcException ex)
        {
            return (false, true, "DocumentArchive", $"gRPC error: {ex.Status.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, true, "DocumentArchive", ex.Message);
        }
    }

    private (bool isUsed, bool hasError, string serviceName, string? errorMessage) CheckTasks(List<string> ids)
    {
        try
        {
            var result = _relatedLKSecretLevel.GetAllRelatedLKSecretLevelForTasks(ids);
            
            if (result is null)
                return (false, true, "Tasks", "Service unavailable");
                
            return (result.Count > 0, false, "Tasks", null);
        }
        catch (RpcException ex)
        {
            return (false, true, "Tasks", $"gRPC error: {ex.Status.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, true, "Tasks", ex.Message);
        }
    }

    private (bool isUsed, bool hasError, string serviceName, string? errorMessage) CheckShares(List<string> ids)
    {
        try
        {
            var result = _relatedLKSecretLevel.GetAllRelatedLKSecretLevelForShares(ids);
            
            if (result is null)
                return (false, true, "Shares", "Service unavailable");
                
            return (result.Count > 0, false, "Shares", null);
        }
        catch (RpcException ex)
        {
            return (false, true, "Shares", $"gRPC error: {ex.Status.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, true, "Shares", ex.Message);
        }
    }

    private (bool isUsed, bool hasError, string serviceName, string? errorMessage) CheckUserManagement(List<string> ids)
    {
        try
        {
            var result = _relatedLKSecretLevel.GetAllRelatedLKSecretLevelForUserMangment(ids);
            
            if (result is null)
                return (false, true, "UserManagement", "Service unavailable");
                
            return (result.Count > 0, false, "UserManagement", null);
        }
        catch (RpcException ex)
        {
            return (false, true, "UserManagement", $"gRPC error: {ex.Status.StatusCode}");
        }
        catch (Exception ex)
        {
            return (false, true, "UserManagement", ex.Message);
        }
    }
}