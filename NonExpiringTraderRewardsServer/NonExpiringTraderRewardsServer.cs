using System.Reflection;
using FikaServer.Models.Fika.SendItem;
using FikaServer.Models.Fika.WebSocket.Notifications;
using FikaServer.WebSockets;
using Spectre.Console;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Reflection.Patching;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Items;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Ws;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Utils;
using Path = System.IO.Path;
using Range = SemanticVersioning.Range;

namespace NonExpiringTraderRewardsServer;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.passass.nonexpiringtraderrewardsserver";
    public string Name { get; init; } = "Non Expiring Trader Rewards Server";
    public string Author { get; init; } = "Passass";
    public List<string>? Contributors { get; init; } = [];
    public SemanticVersioning.Version Version { get; init; } = new(typeof(ModMetadata).Assembly.GetName().Version?.ToString(3));
    public Range SptVersion { get; init; } = new("~4.1.6");
    public string? Url { get; init; } = "";
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
    };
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
