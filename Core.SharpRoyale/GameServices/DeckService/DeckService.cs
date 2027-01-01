using Core.SharpRoyale.EntityModel;

namespace Core.SharpRoyale.GameServices.DeckService;

public static class DeckService
{
    public static int[] CreatePlayerDeck(int playerId)
    {
        // Imagine DB call here
        return [(int)CardId.Larries, (int)CardId.Archers, (int)CardId.Larries, (int)CardId.Archers, (int)CardId.Larries, (int)CardId.Larries, (int)CardId.Archers, (int)CardId.Archers];
    }

    public static void DeployPlayerDeck(Player player, Match match)
    {
        player.Deck = new Deck(CreatePlayerDeck(player.Id))
        {
            PlayerId = player.Id,
            AssociatedMatch = match,
        };
    }

    public static Deck ShuffleDeck(Deck deck)
    { /*
        // Select random entities
        int[] numbers = Enumerable.Range(0, 9).OrderBy(_ => Random.Shared.Next()).Take(4).ToArray();

        for (int i = 0; i < 4; i++)
        {
            deck.AvailableEntities[i] = GetEntityFromId(
                deck.AllEntities[i],
                deck.PlayerId,
                deck.AssociatedMatch
            );
        }

        return deck;
        */ //TODO: Fix this (low priority), issue happens because AvailableEntities now contain types directly
        throw new NotImplementedException();
    }
}
