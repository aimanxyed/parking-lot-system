using System.ComponentModel.DataAnnotations;
using ParkingLotAPI.Domain.Enums;

namespace ParkingLotAPI.Application.DTOs.Requests;

public class ParkVehicleRequest
{
    [Required]
    [StringLength(20, MinimumLength = 2)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required]
    public VehicleType VehicleType { get; set; }

    public FeeStrategy FeeStrategy { get; set; } = FeeStrategy.Hourly;
}

public class LoginRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
