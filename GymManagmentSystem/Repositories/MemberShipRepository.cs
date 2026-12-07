using GymManagmentSystem.Configurations;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories
{
  public class MemberShipRepository : IMemberShipRepository
  {
    private readonly GymDbContext _dbcontext;

    public MemberShipRepository(GymDbContext dbcontext)
    {
      _dbcontext = dbcontext;
    }
    async Task<bool> IMemberShipRepository.AnyAsync(Expression<Func<MemberShip, bool>> Predicate, CancellationToken ct)
    {
      return await _dbcontext.MemberShips.AnyAsync(Predicate, ct);
    }
  }
}
