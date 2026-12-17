namespace GymManagementSystem.DAL.Models;

public class Plan : BaseEntity
{
    public int Id { get; set; } //Ana msh fahem el rabt + 7tt JS
    public string Name { get; set; }
    public string Description { get; set; }
    public int DurationInDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Membership> Memberships { get; set; } = default;

    //First we made the model plan, then we did the DbContext, After DbContext PlanConfiguration and Configuration and DbSet. //Mostly before doing the controllers we should do CRUD, Services then Controllers!!! but we will do controllers for now
    //
}

