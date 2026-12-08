using GymManagmentSystem.Configurations;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories;
using GymManagmentSystem.Repositories.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
  public class PlanController : Controller
  {
    //private IPlanRepository planRepository = new PlanRepository();
    private readonly IPlanRepository _planRepository;

    public IMemberShipRepository _MemberShipRepositroy;

    public PlanController(IPlanRepository planRepositoy, IMemberShipRepository memberShipRepositroy)
    {
      _planRepository = planRepositoy;
      _MemberShipRepositroy = memberShipRepositroy;
    }
    public async Task<IActionResult> Index(CancellationToken ct)
    {
      var plans = await _planRepository.GetAllAsync(ct);
      return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {

      var plans = await _planRepository.GetByIdAsync(id, ct);

      if (plans is null || !plans.IsActive)
      {
        TempData["ErroroMessage"] = "This Plan cannot be updated Because eiter not active or not found";
        return RedirectToAction(nameof(Index));
      }

      var hasActiveMemberShips = await _MemberShipRepositroy.AnyAsync(m => m.PlansId == id && m.EndDate > DateTime.Now,ct);

      if (hasActiveMemberShips)
      {
        TempData["ErroroMessage"] = "This plan cannot be edit because it has active memberships";
        return RedirectToAction(nameof(Index));
      }

      return View(plans);
    }
    
  }
}
