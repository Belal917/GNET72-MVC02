using GymManagmentSystem.Configurations;
using GymManagmentSystem.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
  public class PlansController : Controller
  {
    private GymDbContext dbContext = new GymDbContext();
    public async Task<IActionResult> Index()
    {
      var Plans = await dbContext.Plans.ToListAsync();
      return View(Plans);
    }
  }
}
