using Microsoft.Azure.NotificationHubs;
using Microsoft.Extensions.Logging;
using Soenneker.Azure.NotificationHubs.Service.Abstract;
using Soenneker.Azure.NotificationHubs.Installations.Abstract;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Extensions.Task;
using Soenneker.Extensions.ValueTask;

namespace Soenneker.Azure.NotificationHubs.Installations;

/// <inheritdoc cref="IAzureNotificationHubInstallationService"/>
public sealed class AzureNotificationHubInstallationService : IAzureNotificationHubInstallationService
{
    private readonly IAzureNotificationHubService _notificationHubService;
    private readonly ILogger<AzureNotificationHubInstallationService> _logger;

    public AzureNotificationHubInstallationService(IAzureNotificationHubService notificationHubService,
        ILogger<AzureNotificationHubInstallationService> logger)
    {
        _notificationHubService = notificationHubService;
        _logger = logger;
    }

    public async ValueTask CreateOrUpdate(Installation installation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(installation);
        ArgumentException.ThrowIfNullOrWhiteSpace(installation.InstallationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(installation.PushChannel);

        NotificationHubClient client = await _notificationHubService.Get(cancellationToken).NoSync();

        if (_logger.IsEnabled(LogLevel.Debug))
            _logCreateOrUpdate(_logger, installation.InstallationId, null);

        await client.CreateOrUpdateInstallationAsync(installation, cancellationToken).NoSync();
    }

    public ValueTask CreateOrUpdate(string installationId, NotificationPlatform platform, string pushChannel,
        IReadOnlyCollection<string>? tags = null, string? userId = null,
        IDictionary<string, InstallationTemplate>? templates = null, IDictionary<string, string>? pushVariables = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(pushChannel);

        var installation = new Installation
        {
            InstallationId = installationId,
            Platform = platform,
            PushChannel = pushChannel,
            UserId = userId,
            Tags = tags is null ? null : new List<string>(tags),
            Templates = templates,
            PushVariables = pushVariables
        };

        return CreateOrUpdate(installation, cancellationToken);
    }

    public async ValueTask<Installation> Get(string installationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationId);

        NotificationHubClient client = await _notificationHubService.Get(cancellationToken).NoSync();

        if (_logger.IsEnabled(LogLevel.Debug))
            _logGet(_logger, installationId, null);

        return await client.GetInstallationAsync(installationId, cancellationToken).NoSync();
    }

    public async ValueTask Patch(string installationId, IList<PartialUpdateOperation> operations,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationId);
        ArgumentNullException.ThrowIfNull(operations);

        if (operations.Count == 0)
            throw new ArgumentException("At least one patch operation must be provided.", nameof(operations));

        NotificationHubClient client = await _notificationHubService.Get(cancellationToken).NoSync();

        if (_logger.IsEnabled(LogLevel.Debug))
            _logPatch(_logger, installationId, null);

        await client.PatchInstallationAsync(installationId, operations, cancellationToken).NoSync();
    }

    public async ValueTask Delete(string installationId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationId);

        NotificationHubClient client = await _notificationHubService.Get(cancellationToken).NoSync();

        if (_logger.IsEnabled(LogLevel.Debug))
            _logDelete(_logger, installationId, null);

        await client.DeleteInstallationAsync(installationId, cancellationToken).NoSync();
    }

    private static readonly Action<ILogger, string?, Exception?> _logCreateOrUpdate =
        LoggerMessage.Define<string?>(LogLevel.Debug, default, "Creating or updating Azure Notification Hubs installation ({installationId})...",
            new LogDefineOptions { SkipEnabledCheck = true });

    private static readonly Action<ILogger, string?, Exception?> _logGet =
        LoggerMessage.Define<string?>(LogLevel.Debug, default, "Getting Azure Notification Hubs installation ({installationId})...",
            new LogDefineOptions { SkipEnabledCheck = true });

    private static readonly Action<ILogger, string?, Exception?> _logPatch =
        LoggerMessage.Define<string?>(LogLevel.Debug, default, "Patching Azure Notification Hubs installation ({installationId})...",
            new LogDefineOptions { SkipEnabledCheck = true });

    private static readonly Action<ILogger, string?, Exception?> _logDelete =
        LoggerMessage.Define<string?>(LogLevel.Debug, default, "Deleting Azure Notification Hubs installation ({installationId})...",
            new LogDefineOptions { SkipEnabledCheck = true });
}
