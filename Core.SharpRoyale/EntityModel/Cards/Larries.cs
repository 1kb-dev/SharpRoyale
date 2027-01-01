namespace Core.SharpRoyale.EntityModel.Cards;

using EntityModel;

public class Larries: Card
{
    public override CardId CardId => CardId.Larries;
    public override EntityId ImageId => EntityId.Larry;
    public override EntityId[] Entities => [EntityId.Larry, EntityId.Larry, EntityId.Larry];

    public override int ElixirCost => 3;

    public override int Width => 1;

    public override int Height => 1;

    public override bool RestrictedDeployment => true;
}
