using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Contract
{
  public interface IMemberShipRepository
  {
    Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> Predicate, CancellationToken ct);
  }
}
