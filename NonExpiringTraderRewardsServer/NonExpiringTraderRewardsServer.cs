using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Servers;
using SemVerVersion = SemanticVersioning.Version;
using SemVerRange = SemanticVersioning.Range;

namespace NonExpiringTraderRewardsServer;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.passass.nonexpiringtraderrewardsserver";
    public string Name { get; init; } = "Non Expiring Trader Rewards Server";
    public string Author { get; init; } = "Passass";
    public List<string>? Contributors { get; init; } = [];
    public SemVerVersion Version { get; init; } = new(typeof(ModMetadata).Assembly.GetName().Version?.ToString(3));
    public SemVerRange SptVersion { get; init; } = new("~5.0.0-0");
    public string? Url { get; init; } = "";
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemVerRange>? ModDependencies { get; init; }
    public bool? IsBundleMod { get; init; } = false;
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; } = false;
}


public sealed record Svc(
    ISptLogger<NonExpiringTraderRewardsServer> Logger,
    SaveServer SaveServer);

[Injectable(TypePriority = OnLoadOrder.PostLoad + 4)]
public class NonExpiringTraderRewardsServer(
    ISptLogger<NonExpiringTraderRewardsServer> logger,
    SaveServer saveServer
) : IOnLoad
{
    public static NonExpiringTraderRewardsServer? Instance;
    public Svc Services { get; } = new(logger, saveServer);
    public MailHistoryReader? mailHistoryReader;
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        Instance = this;
        mailHistoryReader = new();

        // 3 years
        long storageTime = 60 * 60 * 24 * 365 * 15;

        foreach (var profile in saveServer.GetProfiles().Values)
        {
            foreach (var message in mailHistoryReader.GetAllMessages(profile))
            {
                message.MaxStorageTime = storageTime;
            }
        }

        return Task.CompletedTask;
    }
}
