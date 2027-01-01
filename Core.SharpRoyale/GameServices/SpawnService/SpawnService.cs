using Core.SharpRoyale.GameServices.ActionListService;
using Core.SharpRoyale.GameServices.UserInteractionService;
using Core.SharpRoyale.EntityModel;

namespace Core.SharpRoyale.GameServices.SpawnService;

public static class SpawnService
{
    public static Entity SpawnSingularEntity(
        int entityId,
        Player player,
        Match match,
        Position position
    )
    {
        Entity entity = EntityCatalog.CreateEntity(entityId, player.Id, match);
        entity.IsMirrored = player.IsMirrored;
        entity.Pos = position;
        match.Map.Entities.Add(entity);
        return entity;
    }

    public static void DespawnSingularEntity(int id, Match match)
    {
        Entity? entity = match.Map.Entities.FirstOrDefault(x => x.Id == id);
        if (entity != null)
        {
            match.Map.Entities.Remove(entity);
        }
    }

    public static Entity[] SpawnCard(
        int cardId,
        Player player,
        Match match,
        Position position
    )
    {
        Card card = CardCatalog.CreateCard(cardId);

        int count = card.Entities.Length;

        if (count == 0)
            return [];

        float radius = 0.5f;

        Entity[] spawnedEntities = new Entity[count];

        for (int i = 0; i < count; i++)
        {
            double angle = (2 * Math.PI * i / count) - Math.PI / 2;

            Position spawnPosition = new Position
            {
                X = position.X + (float)(Math.Cos(angle) * radius),
                Y = position.Y + (float)(Math.Sin(angle) * radius)
            };

            spawnedEntities[i] = SpawnSingularEntity(
                (int)card.Entities[i],
                player,
                match,
                spawnPosition
            );
        }

        return spawnedEntities;
    }
}
