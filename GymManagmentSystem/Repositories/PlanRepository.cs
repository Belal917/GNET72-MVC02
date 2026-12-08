using GymManagmentSystem.Configurations;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories
{
  public class PlanRepository : IPlanRepository
  {
    private readonly GymDbContext _dbContext;

    // private GymDbContext dbContext = new GymDbContext();
    public PlanRepository(GymDbContext dbContext)
    {
      _dbContext = dbContext;
    }
    public async Task<IEnumerable<Plans>> GetAllAsync(CancellationToken ct = default)
    {
      var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
      return plans;
    }
    public async Task<Plans?> GetByIdAsync(int id, CancellationToken ct = default)
    {
      return await _dbContext.Plans.FindAsync([id], ct);
    }
  }
}
