namespace ziprint.Models;

public class ShiftData
{
    public string ShiftId { get; set; } = string.Empty;
    public int PartCount { get; set; }
    public int Target { get; set; }
    public bool IsActive { get; set; }
}

public class OperatorData
{
    public string OperatorId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string StationId { get; set; } = string.Empty;
    public int ProductionCount { get; set; }
    public bool IsActive { get; set; }
    public string? StatusMessage { get; set; }
}

public class DashboardData
{
    public string Title { get; set; } = "ANDON Dashboard";
    public string PlantCode { get; set; } = "CDC - 01";
    public ShiftData CurrentShift { get; set; } = new();
    public ShiftData NextShift { get; set; } = new();
    public List<OperatorData> Operators { get; set; } = new();
    public int ShoeboxesInventory { get; set; }
    public int MasterBoxesReady { get; set; }
}
