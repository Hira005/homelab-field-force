using System.ComponentModel.DataAnnotations;

namespace HomeLab.Api.Dtos;

// ---------- Users ----------

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public bool IsActive { get; set; }
}

public class CreateUserRequest
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Full name can be at most 100 characters")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    [StringLength(150, ErrorMessage = "Email can be at most 150 characters")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(planner|field_staff|admin)$", ErrorMessage = "Role must be planner, field_staff or admin")]
    public string Role { get; set; } = "";
}

public class UpdateUserRequest
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, ErrorMessage = "Full name can be at most 100 characters")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Role is required")]
    [RegularExpression("^(planner|field_staff|admin)$", ErrorMessage = "Role must be planner, field_staff or admin")]
    public string Role { get; set; } = "";

    public bool IsActive { get; set; } = true;
}

// ---------- Customers ----------

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class CustomerRequest
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name can be at most 100 characters")]
    public string Name { get; set; } = "";

    [StringLength(30, ErrorMessage = "Phone can be at most 30 characters")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Email is not valid")]
    [StringLength(150, ErrorMessage = "Email can be at most 150 characters")]
    public string? Email { get; set; }
}

// ---------- Sites ----------

public class SiteDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Address { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
}

public class SiteRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Customer is required")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Address is required")]
    [StringLength(255, ErrorMessage = "Address can be at most 255 characters")]
    public string Address { get; set; } = "";

    [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
    public decimal Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
    public decimal Longitude { get; set; }

    [StringLength(100, ErrorMessage = "Contact name can be at most 100 characters")]
    public string? ContactName { get; set; }

    [StringLength(30, ErrorMessage = "Contact phone can be at most 30 characters")]
    public string? ContactPhone { get; set; }
}
