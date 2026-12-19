namespace HomeLab.Api.Models;

/// <summary>One row of the users table.</summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "";   // planner, field_staff or admin
    public bool IsActive { get; set; }
    public bool OnDuty { get; set; }
    public DateTime CreatedAt { get; set; }
}
