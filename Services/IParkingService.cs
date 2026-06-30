

using ParkingLotAPI.Application.DTOs.Requests;
using ParkingLotAPI.Application.DTOs.Responses;

namespace parking_lot_system.Services;

public interface IParkingService
{
    Task<ParkingTicketResponse> ParkVehicleAsync(ParkVehicleRequest request);
    Task<ExitResponse> ExitVehicleAsync(int ticketId);
    // Task<IEnumerable<ParkingTicketResponse>> GetActiveTicketsAsync();
   
    Task<List<ParkingTicketResponse>> GetActiveTicketsAsync();
    Task<ParkingTicketResponse?> GetTicketByIdAsync(int ticketId);
}
    

    
