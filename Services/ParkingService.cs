using Microsoft.EntityFrameworkCore;
using parking_lot_system.Data;
using parking_lot_system.Entities;

using ParkingLotAPI.Application.DTOs.Requests;
using ParkingLotAPI.Application.DTOs.Responses;
using ParkingLotAPI.Application.Mappers;
using ParkingLotAPI.Domain.Enums;
using ParkingLotAPI.Domain.Exceptions;

namespace parking_lot_system.Services
{
    public class ParkingService : IParkingService
    {
        private readonly AppDbContext _context; // swap in your actual DbContext

        public ParkingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ParkingTicketResponse> ParkVehicleAsync(ParkVehicleRequest request)
        {
            // Find or create the vehicle by license plate
            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v => v.LicensePlate == request.LicensePlate);

            if (vehicle == null)
            {
                vehicle = request.VehicleType switch
                {
                    VehicleType.Car => new Car(),
                    VehicleType.Truck => new Truck(),
                    VehicleType.Motorcycle => new Motorcycle(),
                    _ => throw new ArgumentOutOfRangeException(nameof(request.VehicleType))
                };
                vehicle.LicensePlate = request.LicensePlate;
                vehicle.VehicleType = request.VehicleType;
                _context.Vehicles.Add(vehicle);
            }

            // Find the first free spot that can fit this vehicle
            var spots = await _context.ParkingSpots
                .Include(s => s.Floor)
                .Where(s => !s.IsOccupied)
                .ToListAsync();

            var spot = spots.FirstOrDefault(s => s.CanFitVehicle(vehicle));

            if (spot == null)
                throw new NoAvailableSpotException($"No available spot for vehicle type {request.VehicleType}.");

            spot.Occupy();

            var ticket = new ParkingTicket
            {
                Vehicle = vehicle,
                ParkingSpot = spot,
                EntryTime = DateTime.UtcNow,
                IsActive = true,
                FeeStrategy = request.FeeStrategy
            };

            spot.ActiveTicket = ticket;
            _context.ParkingTickets.Add(ticket);
            await _context.SaveChangesAsync();

            return ParkingMapper.ToTicketResponse(ticket);
        }

        public async Task<ExitResponse> ExitVehicleAsync(int ticketId)
        {
            var ticket = await _context.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null)
                throw new TicketNotFoundException(ticketId);

            if (!ticket.IsActive)
                throw new TicketAlreadyClosedException(ticketId);

            ticket.ExitTime = DateTime.UtcNow;
            ticket.IsActive = false;
            ticket.Fee = CalculateFee(ticket);
            ticket.ParkingSpot.Free();
            ticket.ParkingSpot.ActiveTicket = null;

            await _context.SaveChangesAsync();

            return ParkingMapper.ToExitResponse(ticket);
        }

        public async Task<List<ParkingTicketResponse>> GetActiveTicketsAsync()
        {
            var tickets = await _context.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                    .ThenInclude(s => s.Floor)
                .Where(t => t.IsActive)
                .ToListAsync();

            return tickets.Select(ParkingMapper.ToTicketResponse).ToList();
        }

        public async Task<ParkingTicketResponse?> GetTicketByIdAsync(int ticketId)
        {
            var ticket = await _context.ParkingTickets
                .Include(t => t.Vehicle)
                .Include(t => t.ParkingSpot)
                    .ThenInclude(s => s.Floor)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            return ticket == null ? null : ParkingMapper.ToTicketResponse(ticket);
        }


        private static decimal CalculateFee(ParkingTicket ticket)
        {
            var duration = (ticket.ExitTime!.Value - ticket.EntryTime);
            var hours = Math.Max(1, Math.Ceiling(duration.TotalHours));

            return ticket.FeeStrategy switch
            {
                FeeStrategy.Hourly => (decimal)hours * 2.0m,
                FeeStrategy.Flat => 10.0m,
                _ => (decimal)hours * 2.0m
            };
        }
    }
}