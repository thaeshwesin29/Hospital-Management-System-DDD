namespace UserApp.Web.ViewModels.Dashboard;

public class DashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalPatients { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalAppointments { get; set; }
    public int TotalRoles { get; set; }
    public decimal TotalRevenue { get; set; }

    public List<RecentAppointment> RecentAppointments { get; set; } = new();
    public List<RecentUser> RecentUsers { get; set; } = new();
}

public class RecentAppointment
{
    public Guid Id { get; set; }
    public string AppointmentNo { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class RecentUser
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
