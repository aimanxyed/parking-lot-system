using parking_lot_system.Entities;
using ParkingLotAPI.Application.DTOs.Responses;

namespace ParkingLotAPI.Application.Mappers;

public static class ParkingMapper
{
    public static ParkingTicketResponse ToTicketResponse(ParkingTicket ticket)
    {
        return new ParkingTicketResponse
        {
            TicketId = ticket.Id,
            LicensePlate = ticket.Vehicle.LicensePlate,
            VehicleType = ticket.Vehicle.VehicleType,
            SpotNumber = ticket.ParkingSpot.SpotNumber,
            SpotType = ticket.ParkingSpot.SpotType,
            FloorNumber = ticket.ParkingSpot.Floor.FloorNumber,
            EntryTime = ticket.EntryTime,
            ExitTime = ticket.ExitTime,
            Fee = ticket.Fee,
            IsActive = ticket.IsActive,
            FeeStrategy = ticket.FeeStrategy
        };
    }

    public static ExitResponse ToExitResponse(ParkingTicket ticket)
    {
        return new ExitResponse
        {
            TicketId = ticket.Id,
            LicensePlate = ticket.Vehicle.LicensePlate,
            EntryTime = ticket.EntryTime,
            ExitTime = ticket.ExitTime!.Value,
            Fee = ticket.Fee!.Value,
            FeeStrategy = ticket.FeeStrategy.ToString()
        };
    }
}
