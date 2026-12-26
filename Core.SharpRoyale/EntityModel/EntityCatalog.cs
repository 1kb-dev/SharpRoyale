namespace Core.SharpRoyale.EntityModel;

public static class EntityCatalog
{
    private static readonly IReadOnlyList<CatalogEntry> Catalog = CreateCatalog();
    private static readonly IReadOnlyDictionary<int, Type> EntityTypes =
        Catalog.ToDictionary(entry => entry.EntityId, entry => entry.EntityType);

    public static readonly IReadOnlyList<EntityInfoDto> EntityInformation =
        [..Catalog.Select(entry => entry.Information)];

    public static (int Width, int Height) GetSize(int entityId)
    {
        var entityInfo = EntityInformation.FirstOrDefault(e => e.EntityId == entityId);
        if (entityInfo == null)
            throw new ArgumentException($"Entity with ID {entityId} not found in the catalog.");

        return (entityInfo.Width, entityInfo.Height);
    }

    public static Entity CreateEntity(int entityId, int playerId, Match match)
    {
        if (!EntityTypes.TryGetValue(entityId, out var entityType))
            throw new ArgumentOutOfRangeException(nameof(entityId), entityId, "Unknown entity id.");

        return Activator.CreateInstance(entityType, new object?[] { playerId, match }) as Entity
            ?? throw new InvalidOperationException(
                $"Could not create entity with ID '{entityId}' from type '{entityType.FullName}'.");
    }

    private static IReadOnlyList<CatalogEntry> CreateCatalog()
    {
        var entityTypes = typeof(Entity).Assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(Entity).IsAssignableFrom(t));

        return [..entityTypes
            .Select(CreateCatalogEntry)
            .OrderBy(entry => entry.EntityId)];
    }

    private static CatalogEntry CreateCatalogEntry(Type entityType)
    {
        var entity = Activator.CreateInstance(entityType, new object?[] { null, null }) as Entity
            ?? throw new InvalidOperationException(
                $"Could not create metadata instance for entity type '{entityType.FullName}'.");

        var information = new EntityInfoDto(
            (int)entity.EntityId,
            entityType.Name,
            entity.Width,
            entity.Height,
            entity.HitboxRadius,
            entity.ElixirCost,
            entity.IsConstruction,
            entity.RestrictedDeployment,
            entity.Speed,
            entity.AttackDistance,
            entity.Damage);

        return new CatalogEntry((int)entity.EntityId, entityType, information);
    }

    private sealed record CatalogEntry(int EntityId, Type EntityType, EntityInfoDto Information);

    public sealed record EntityInfoDto(
        int EntityId,
        string Name,
        int Width,
        int Height,
        float HitboxRadius,
        int ElixirCost,
        bool IsConstruction,
        bool RestrictedDeployment,
        int Speed,
        float AttackDistance,
        int Damage
    );
}
