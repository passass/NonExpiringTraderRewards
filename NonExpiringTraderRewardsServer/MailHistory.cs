using System.Net;
using FikaServer.Models.Fika.SendItem;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Servers;

namespace NonExpiringTraderRewardsServer;

public class MailHistoryReader
{
    private static NonExpiringTraderRewardsServer Instance =>
        NonExpiringTraderRewardsServer.Instance
        ?? throw new InvalidOperationException(
            $"{nameof(NonExpiringTraderRewardsServer)} is not initialized.");

    public List<Message> GetAllMessages(MongoId profileId)
    {
        var profile = Instance.Services.SaveServer.GetProfile(profileId);
        return GetAllMessages(profile);
    }

    public List<Message> GetAllMessages(SptProfile profile)
    {
        var result = new List<Message>();
        if (profile?.DialogueRecords == null)
            return result;

        foreach (var dialog in profile.DialogueRecords.Values)
        {
            if (dialog.Messages == null) continue;

            foreach (var message in dialog.Messages)
            {
                if (message.RewardCollected == true)
                    continue;

                if (message.Items?.Data is { Count: > 0 })
                {
                    result.Add(message);
                }
            }
        }

        return result;
    }
}