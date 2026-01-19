using ziprint.Models;

namespace ziprint.Services;

public class EmployeeService
{
    private readonly ILogger<EmployeeService> _logger;
    private List<Employee> _employees;

    public EmployeeService(ILogger<EmployeeService> logger)
    {
        _logger = logger;
        _employees = GenerateDummyEmployees();
    }

    public Task<List<Employee>> GetEmployeesAsync(string? plantName = null)
    {
        _logger.LogInformation("Fetching employees. Plant filter: {PlantName}", plantName ?? "All");

        var employees = string.IsNullOrEmpty(plantName) || plantName == "Select"
            ? _employees
            : _employees.Where(e => e.PlantName == plantName).ToList();

        _logger.LogInformation("Retrieved {Count} employees", employees.Count);
        return Task.FromResult(employees);
    }

    public Task<List<string>> GetPlantNamesAsync()
    {
        _logger.LogInformation("Fetching plant names");
        
        var plants = _employees.Select(e => e.PlantName).Distinct().ToList();
        plants.Insert(0, "Select");
        
        return Task.FromResult(plants);
    }

    public Task<Employee?> GetEmployeeByIdAsync(string employeeId)
    {
        _logger.LogInformation("Fetching employee with ID: {EmployeeId}", employeeId);
        
        var employee = _employees.FirstOrDefault(e => e.EmployeeId == employeeId);
        
        if (employee != null)
        {
            _logger.LogInformation("Employee found: {Name}", employee.Name);
        }
        else
        {
            _logger.LogWarning("Employee not found with ID: {EmployeeId}", employeeId);
        }
        
        return Task.FromResult(employee);
    }

    public Task<bool> DeleteEmployeeAsync(string employeeId)
    {
        _logger.LogInformation("Attempting to delete employee: {EmployeeId}", employeeId);
        
        var employee = _employees.FirstOrDefault(e => e.EmployeeId == employeeId);
        if (employee != null)
        {
            _employees.Remove(employee);
            _logger.LogInformation("Employee deleted successfully: {EmployeeId}", employeeId);
            return Task.FromResult(true);
        }
        
        _logger.LogWarning("Employee not found for deletion: {EmployeeId}", employeeId);
        return Task.FromResult(false);
    }

    private List<Employee> GenerateDummyEmployees()
    {
        return new List<Employee>
        {
            new()
            {
                EmployeeId = "A861",
                Name = "Kare Gowda",
                KannadaName = "ಕರೆ ಗೌಡ",
                Role = "Manager",
                PhoneNumber = "+91 9876543210",
                PlantId = "UDC U-3",
                PlantName = "Bangalore Plant",
                DateOfJoining = new DateTime(2015, 4, 23),
                DOB = new DateTime(1985, 6, 15),
                Gender = "Male",
                Password = "abcd$1234",
                Status = EmployeeStatus.Active
            },
            new()
            {
                EmployeeId = "A862",
                Name = "Rahul Sharma",
                KannadaName = "ರಾಹುಲ್ ಶರ್ಮಾ",
                Role = "Supervisor",
                PhoneNumber = "+91 9876543211",
                PlantId = "UDC U-3",
                PlantName = "Bangalore Plant",
                DateOfJoining = new DateTime(2016, 7, 15),
                DOB = new DateTime(1990, 3, 22),
                Gender = "Male",
                Password = "pass@1234",
                Status = EmployeeStatus.Active
            },
            new()
            {
                EmployeeId = "A863",
                Name = "Priya Patel",
                KannadaName = "ಪ್ರಿಯಾ ಪಟೇಲ್",
                Role = "Operator",
                PhoneNumber = "+91 9876543212",
                PlantId = "UDC U-4",
                PlantName = "Mumbai Plant",
                DateOfJoining = new DateTime(2017, 2, 10),
                DOB = new DateTime(1992, 8, 10),
                Gender = "Female",
                Password = "secure@123",
                Status = EmployeeStatus.Active
            },
            new()
            {
                EmployeeId = "A864",
                Name = "Amit Kumar",
                KannadaName = "ಅಮಿತ್ ಕುಮಾರ್",
                Role = "Technician",
                PhoneNumber = "+91 9876543213",
                PlantId = "UDC U-3",
                PlantName = "Bangalore Plant",
                DateOfJoining = new DateTime(2018, 11, 5),
                DOB = new DateTime(1988, 12, 1),
                Gender = "Male",
                Password = "tech@5678",
                Status = EmployeeStatus.Inactive
            },
            new()
            {
                EmployeeId = "A865",
                Name = "Sneha Reddy",
                KannadaName = "ಸ್ನೇಹಾ ರೆಡ್ಡಿ",
                Role = "Quality Inspector",
                PhoneNumber = "+91 9876543214",
                PlantId = "UDC U-5",
                PlantName = "Chennai Plant",
                DateOfJoining = new DateTime(2019, 8, 20),
                DOB = new DateTime(1995, 5, 18),
                Gender = "Female",
                Password = "quality@999",
                Status = EmployeeStatus.Active
            },
            new()
            {
                EmployeeId = "A866",
                Name = "Vikram Singh",
                KannadaName = "ವಿಕ್ರಮ್ ಸಿಂಗ್",
                Role = "Maintenance Engineer",
                PhoneNumber = "+91 9876543215",
                PlantId = "UDC U-4",
                PlantName = "Mumbai Plant",
                DateOfJoining = new DateTime(2020, 3, 12),
                DOB = new DateTime(1991, 9, 25),
                Gender = "Male",
                Password = "maint@2020",
                Status = EmployeeStatus.Active
            }
        };
    }
}
