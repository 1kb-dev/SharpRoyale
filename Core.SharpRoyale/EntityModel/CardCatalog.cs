namespace Core.SharpRoyale.EntityModel;

public static class CardCatalog
{
    private static readonly IReadOnlyList<CatalogEntry> Catalog = CreateCatalog();
    private static readonly IReadOnlyDictionary<CardId, Type> CardTypes =
        Catalog.ToDictionary(entry => entry.CardId, entry => entry.CardType);

    public static readonly IReadOnlyList<CardInfoDto> CardInformation =
        [..Catalog.Select(entry => entry.Information)];

    public static (int Width, int Height) GetSize(CardId cardId)
    {
        var cardInfo = CardInformation.FirstOrDefault(card => card.CardId == cardId);
        if (cardInfo == null)
            throw new ArgumentException($"Card with ID '{cardId}' not found in the catalog.");

        return (cardInfo.Width, cardInfo.Height);
    }

    public static (int Width, int Height) GetSize(int cardId) =>
        GetSize((CardId)cardId);

    public static Card CreateCard(CardId cardId)
    {
        if (!CardTypes.TryGetValue(cardId, out var cardType))
            throw new ArgumentOutOfRangeException(nameof(cardId), cardId, "Unknown card id.");

        return Activator.CreateInstance(cardType) as Card
            ?? throw new InvalidOperationException(
                $"Could not create card with ID '{cardId}' from type '{cardType.FullName}'.");
    }

    public static Card CreateCard(int cardId) =>
        CreateCard((CardId)cardId);

    private static IReadOnlyList<CatalogEntry> CreateCatalog()
    {
        var cardTypes = typeof(Card).Assembly
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } &&
                           typeof(Card).IsAssignableFrom(type));

        return [..cardTypes
            .Select(CreateCatalogEntry)
            .OrderBy(entry => (int)entry.CardId)];
    }

    private static CatalogEntry CreateCatalogEntry(Type cardType)
    {
        var card = Activator.CreateInstance(cardType) as Card
            ?? throw new InvalidOperationException(
                $"Could not create metadata instance for card type '{cardType.FullName}'.");

        var information = new CardInfoDto(
            card.CardId,
            cardType.Name,
            card.ImageId,
            card.Entities,
            card.ElixirCost,
            card.Width,
            card.Height,
            card.RestrictedDeployment);

        return new CatalogEntry(card.CardId, cardType, information);
    }

    private sealed record CatalogEntry(CardId CardId, Type CardType, CardInfoDto Information);

    public sealed record CardInfoDto(
        CardId CardId,
        string Name,
        EntityId ImageId,
        EntityId[] Entities,
        int ElixirCost,
        int Width,
        int Height,
        bool RestrictedDeployment
    );
}
