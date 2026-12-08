using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Contract
{
  public interface IPlanRepository
  {
     Task<IEnumerable<Plans>> GetAllAsync(CancellationToken ct = default);
    Task<Plans?> GetByIdAsync(int id, CancellationToken ct = default);
  }
}
