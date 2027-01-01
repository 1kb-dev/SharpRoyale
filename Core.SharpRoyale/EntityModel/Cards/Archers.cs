namespace Core.SharpRoyale.EntityModel.Cards;

using EntityModel;

public class Archers: Card
{
    public override CardId CardId => CardId.Archers;
    public override EntityId ImageId => EntityId.Archer;
    public override EntityId[] Entities => [EntityId.Archer, EntityId.Archer];

    public override int ElixirCost => 4;

    public override int Width => 1;

    public override int Height => 1;

    public override bool RestrictedDeployment => true;
}
