
namespace Core.SharpRoyale.EntityModel;

public interface IAttackBehavior
{
    void Attack(Match match, Entity self, Entity target);
}
