using Core.SharpRoyale.GameServices.ActionListService;

namespace Core.SharpRoyale.EntityModel;

public class MeleeAttack : IAttackBehavior
{
    public void Attack(Match match, Entity self, Entity target)
    {
        Console.WriteLine("reporting attack...");
        ActionListService.AppendActionListAttackMelee(new ActionListValueAttackMelee(self.Id, target.Id), match);
    }
}
