namespace Core.SharpRoyale;

public class Deck
{
    public required int PlayerId;
    public required Match AssociatedMatch;
    public int[] AllEntities { get; }
    public int[] AvailableEntities { get; set; }
    public int[] PoolEntities { get; set; }

    public Deck(int[] allEntities)
    {
        AllEntities = allEntities;

        int[] shuffled = [.. allEntities];
        Random.Shared.Shuffle(shuffled);

        AvailableEntities = shuffled[..4];
        PoolEntities = shuffled[4..];
    }
}
