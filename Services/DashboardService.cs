using ziprint.Models;

namespace ziprint.Services;

public class DashboardService
{
    private readonly ILogger<DashboardService> _logger;
    private readonly Random _random = new();

    public DashboardService(ILogger<DashboardService> logger)
    {
        _logger = logger;
    }

    public Task<DashboardData> GetDashboardDataAsync()
    {
        _logger.LogInformation("Fetching dashboard data at {Time}", DateTime.Now);

        var data = new DashboardData
        {
            Title = "ANDON Dashboard",
            CurrentShift = new ShiftData
            {
                ShiftId = "B1223450",
                PartCount = _random.Next(600, 800),
                Target = 747,
                IsActive = true
            },
            NextShift = new ShiftData
            {
                ShiftId = "B1223451",
                PartCount = _random.Next(600, 800),
                Target = 750,
                IsActive = true
            },
            Operators = GenerateDummyOperators()
        };

        _logger.LogInformation("Dashboard data fetched successfully with {Count} operators", data.Operators.Count);
        return Task.FromResult(data);
    }

    private List<OperatorData> GenerateDummyOperators()
    {
        return new List<OperatorData>
        {
            new()
            {
                OperatorId = "S-05",
                Name = "Operator 5",
                StationId = "Station 05",
                ProductionCount = _random.Next(200, 300),
                IsActive = true
            },
            new()
            {
                OperatorId = "S-06",
                Name = "Operator 6",
                StationId = "Station 06",
                ProductionCount = _random.Next(200, 300),
                IsActive = true
            }
        };
    }

    public Task<List<int>> GetProductionChartDataAsync()
    {
        _logger.LogInformation("Generating production chart data");
        
        var chartData = new List<int>();
        for (int i = 0; i < 8; i++)
        {
            chartData.Add(_random.Next(0, 300));
        }
        
        return Task.FromResult(chartData);
    }
}
