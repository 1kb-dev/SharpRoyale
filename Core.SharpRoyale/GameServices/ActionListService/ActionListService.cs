using Core.SharpRoyale.EntityModel;

namespace Core.SharpRoyale.GameServices.ActionListService;

public record ActionElement(ActionListOption Option, ActionListValue Values, DateTime Time);

public record ActionElementResult(
    Entity? Entity,
    ActionListOption Option,
    ActionResultValue Values,
    DateTime Time
);

public static class ActionListService
{
    public static void AppendActionListSpawnCard(ActionListValueSpawn values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        var normalizedPosition = NormalizeCardCenterForSize(values.Position, values.EntityId);
        var normalizedValues = values with { Position = normalizedPosition };

        match.ActionList.Add(
            new ActionElement(ActionListOption.SpawnCard, normalizedValues, DateTime.UtcNow)
        );
        SortActionList(match);
    }

    public static void AppendActionListSpawnEntity(ActionListValueSpawn values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        var normalizedPosition = NormalizeCenterForSize(values.Position, values.EntityId);
        var normalizedValues = values with { Position = normalizedPosition };

        match.ActionList.Add(
            new ActionElement(ActionListOption.SpawnEntity, normalizedValues, DateTime.UtcNow)
        );
        SortActionList(match);
    }

    public static void AppendActionListDespawn(ActionListValueDespawn values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        match.ActionList.Add(
            new ActionElement(ActionListOption.Despawn, values, DateTime.UtcNow)
        );
        SortActionList(match);
    }


    public static void AppendActionListMove(ActionListValueMove values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        match.ActionList.Add(new ActionElement(ActionListOption.Move, values, DateTime.UtcNow));
        SortActionList(match);
    }

    public static void AppendActionListAttackMelee(ActionListValueAttackMelee values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        match.ActionList.Add(new ActionElement(ActionListOption.AttackMelee, values, DateTime.UtcNow));
        SortActionList(match);
    }

    public static void AppendActionListVictory(ActionListValueVictory values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        match.ActionList.Add(new ActionElement(ActionListOption.Victory, values, DateTime.UtcNow));
        SortActionList(match);
    }


    public static void AppendActionListAttackRanged(ActionListValueAttackRanged values, Match match)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(match);

        match.ActionList.Add(new ActionElement(ActionListOption.AttackRanged, values, DateTime.UtcNow));
        SortActionList(match);
    }

    private static Position NormalizeCenterForSize(Position position, int entityId)
    {
        (int width, int height) = EntityCatalog.GetSize(entityId);
        double x = SnapToParity(position.X, width);
        double y = SnapToParity(position.Y, height);
        return new Position(x, y);
    }

    private static Position NormalizeCardCenterForSize(Position position, int cardId)
    {
        (int width, int height) = CardCatalog.GetSize(cardId);
        double x = SnapToParity(position.X, width);
        double y = SnapToParity(position.Y, height);
        return new Position(x, y);
    }

    private static double SnapToParity(double coordinate, int sizeDimension)
    {
        bool isOdd = sizeDimension % 2 != 0;
        double whole = Math.Floor(coordinate);
        return isOdd ? whole + 0.5 : whole;
    }

    public static void ApplyActionList(Match match)
    {
        ArgumentNullException.ThrowIfNull(match);

        match.ActionListResult.Clear();
        var actionList = GetResolvedActionList(match);

        foreach (var actionElement in actionList)
        {
            switch (actionElement.Option)
            {
                case ActionListOption.SpawnCard:
                    ApplySpawnCardAction(actionElement, match);
                    break;
                case ActionListOption.SpawnEntity:
                    ApplySpawnEntityAction(actionElement, match);
                    break;
                case ActionListOption.Move:
                    ApplyMoveAction(actionElement, match);
                    break;
                case ActionListOption.AttackMelee:
                    ApplyAttackMeleeAction(actionElement, match);
                    break;
                case ActionListOption.AttackRanged:
                    ApplyAttackRangedAction(actionElement, match);
                    break;
                case ActionListOption.Despawn:
                    ApplyDespawnAction(actionElement, match);
                    break;
                case ActionListOption.Exit:
                    ApplyExitAction(actionElement);
                    break;
                case ActionListOption.Victory:
                    ApplyVictoryAction(actionElement, match);
                    break;
            }
        }

        match.ActionList.Clear();
    }

    public static IReadOnlyList<ActionElement> GetResolvedActionList(Match match)
    {
        ArgumentNullException.ThrowIfNull(match);

        return match.ActionList.OrderBy(GetActionPhase).ToList();
    }

    private static void SortActionList(Match match)
    {
        // attack-style actions are processed before movement-style actions.
        var ordered = match.ActionList.OrderBy(GetActionPhase).ToList();

        match.ActionList.Clear();
        match.ActionList.AddRange(ordered);
    }

    private static int GetActionPhase(ActionElement actionElement)
    {
        return actionElement.Option switch
        {
            ActionListOption.SpawnCard => 0,
            ActionListOption.SpawnEntity => 0,
            ActionListOption.AttackMelee => 1,
            ActionListOption.Move => 2,
            ActionListOption.Despawn => 3,
            ActionListOption.Exit => 4,
            _ => 2,
        };
    }

    private static void ApplySpawnEntityAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueSpawn val)
        {
            throw new InvalidOperationException();
        }
        Entity success = SpawnService.SpawnService.SpawnSingularEntity(
            val.EntityId,
            val.Player,
            match,
            val.Position
        );

        match.ActionListResult.Add(
            new ActionElementResult(
                success,
                actionElement.Option,
                new ActionResultValueSpawn(val.Position, val.Player),
                actionElement.Time
            )
        );
    }

    private static void ApplySpawnCardAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueSpawn val)
        {
            throw new InvalidOperationException();
        }
        Entity[] success = SpawnService.SpawnService.SpawnCard(
            val.EntityId,
            val.Player,
            match,
            val.Position
        );

        foreach (Entity entity in success)
        {
            match.ActionListResult.Add(
                new ActionElementResult(
                    entity,
                    actionElement.Option,
                    new ActionResultValueSpawn(val.Position, val.Player),
                    actionElement.Time
                )
            );
        }
    }

    private static void ApplyMoveAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueMove val)
        {
            return;
        }

        Entity? entity = match.Map.Entities.FirstOrDefault(e => e.Id == val.EntityId);
        if (entity == null)
        {
            return;
        }

        NavigationService.NavigationService.MoveEntity(entity, val.Position);

        match.ActionListResult.Add(
            new ActionElementResult(
                entity,
                actionElement.Option,
                new ActionResultValueMove(val.Position, val.Direction),
                actionElement.Time
            )
        );
    }

    private static void ApplyAttackMeleeAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueAttackMelee val)
        {
            return;
        }


        Entity? attacker = match.Map.Entities.FirstOrDefault(e => e.Id == val.AttackerId);
        Entity? victim = match.Map.Entities.FirstOrDefault(e => e.Id == val.VictimId);

        if (attacker is null || victim is null)
        {
            return;
        }


        AttackService.AttackService.ApplyMeleeDamage(attacker, victim);

        match.ActionListResult.Add(
            new ActionElementResult(
                victim,
                actionElement.Option,
                new ActionResultValueAttackMelee(val.AttackerId, val.VictimId),
                actionElement.Time
            )
        );
    }

    private static void ApplyAttackRangedAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueAttackRanged val)
        {
            return;
        }

        if (val.Attacker.AttackBehavior is not RangedAttack rangedAttack)
        {
            throw new InvalidOperationException();
        }

        Projectile projectile = AttackService.AttackService.CreateProjectile(rangedAttack.ProjectileType,val.Attacker, val.Victim, match);

        match.ActionListResult.Add(
            new ActionElementResult(
                val.Attacker,
                actionElement.Option,
                new ActionResultValueAttackRanged(val.Attacker.Id, rangedAttack.ProjectileType, projectile.Id, projectile.Attacker.Pos, projectile.Victim.Pos, projectile.Direction, projectile.Speed),
                actionElement.Time
            )
        );
    }

    private static void ApplyDespawnAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueDespawn val)
        {
            return;
        }

        Entity? entity = match.Map.Entities.FirstOrDefault(e => e.Id == val.Id);

        if (entity != null)
        {
            SpawnService.SpawnService.DespawnSingularEntity(val.Id, match);

            match.ActionListResult.Add(
                new ActionElementResult(
                    entity,
                    actionElement.Option,
                    new ActionResultValueDespawn(val.Id),
                    actionElement.Time
                )
            );
        }
    }

    private static void ApplyExitAction(ActionElement actionElement)
    {
        // TODO: apply exit logic.
    }

    private static void ApplyVictoryAction(ActionElement actionElement, Match match)
    {
        if (actionElement.Values is not ActionListValueVictory val)
        {
            return;
        }

        match.ActionListResult.Add(
            new ActionElementResult(
                null,
                actionElement.Option,
                new ActionResultValueVictory(val.PlayerId),
                actionElement.Time
            )
        );
    }
}
