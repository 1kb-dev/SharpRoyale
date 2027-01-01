using Core.SharpRoyale.GameServices.ActionListService;
using Core.SharpRoyale.EntityModel;
using System.Text.Json;

namespace Core.SharpRoyale.GameServices.UserInteractionService;

public static class UserInteractionService
{
    public static void AppendUserInteraction(UserInteractionElement userInteractionElement)
    {
        switch (userInteractionElement.action)
        {
            case UserInteractionOption.Spawn:
                AppendUserSpawnAction(userInteractionElement);
                break;
        }
    }

    private static void AppendUserSpawnAction(UserInteractionElement userInteractionElement)
    {
        int cardId;
        if (userInteractionElement.values.TryGetProperty("cardId", out JsonElement cardIdProperty))
        {
            cardId = cardIdProperty.GetInt32();
        }
        else
        {
            cardId = userInteractionElement.values.GetProperty("entityId").GetInt32();
        }

        if (cardId < 0)
            return;

        Match match = userInteractionElement.match;
        Player player = match.GetPlayerFromId(userInteractionElement.playerid);
        // I dont recall why I create an entity here, likely to check if its legal move or not, but im not sure yet if that should be done here
        //Entity entity = EntityCatalog.CreateEntity(entityId.Value, player.Id, match);

        var position = userInteractionElement.values.GetProperty("Position");

        ActionListService.ActionListService.AppendActionListSpawnCard(
            new ActionListValueSpawn(
                new Position(
                    position.GetProperty("x").GetDouble(),
                    position.GetProperty("y").GetDouble()
                ),
                cardId,
                player
            ),
            match
        );
    }
}
