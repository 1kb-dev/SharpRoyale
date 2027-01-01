namespace Core.SharpRoyale.EntityModel;

// Wrapper for Entities. Mainly Exists to spawn multiple entities at once. Therefor some properities from
// the Entity class will be moved over here.
public abstract class Card
{
    public abstract CardId CardId { get; }
    public abstract EntityId ImageId { get; }
    public abstract EntityId[] Entities { get; }
    public abstract int ElixirCost { get; }

    public abstract int Width { get; }

    public abstract int Height { get; }

    public abstract bool RestrictedDeployment { get; }
}

public enum CardId
{
    Larries,
    Archers,
}
