using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
  public class Trainer : GymUser
  {
    public DateTime HireDate { get; set; }
    public Specialities specialities { get; set; }
    public ICollection<Session> Session { get; set; } = default!;
  }
}
