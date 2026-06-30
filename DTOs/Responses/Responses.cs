using ParkingLotAPI.Domain.Enums;

namespace ParkingLotAPI.Application.DTOs.Responses;

public class ParkingTicketResponse
{
    public int TicketId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public VehicleType VehicleType { get; set; }
    public string SpotNumber { get; set; } = string.Empty;
    public SpotType SpotType { get; set; }
    public int FloorNumber { get; set; }
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public decimal? Fee { get; set; }
    public bool IsActive { get; set; }
    public FeeStrategy FeeStrategy { get; set; }
}

public class ExitResponse
{
    public int TicketId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public DateTime ExitTime { get; set; }
    public decimal Fee { get; set; }
    public string FeeStrategy { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
