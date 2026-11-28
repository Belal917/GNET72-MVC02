namespace GymManagmentSystem.Entities
{
  public class MemberShip : BaseEntity
  {
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Member Member { get; set; }
    public int MemberId { get; set; }
    public Plans Plans { get; set; }
    public int PlansId { get; set; }
    public string Status => StartDate > DateTime.Now ? "Upcoming" : EndDate > DateTime.Now ? "Active" : "Expired";
  }
}
