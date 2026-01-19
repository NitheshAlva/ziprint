namespace ziprint.Models;

public class Employee
{
    public string EmployeeId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string KannadaName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PlantId { get; set; } = string.Empty;
    public string PlantName { get; set; } = string.Empty;
    public DateTime DateOfJoining { get; set; }
    public DateTime DOB { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public EmployeeStatus Status { get; set; }
}

public enum EmployeeStatus
{
    Active,
    Inactive
}
