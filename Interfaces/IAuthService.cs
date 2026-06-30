
using ParkingLotAPI.Application.DTOs.Requests;
using ParkingLotAPI.Application.DTOs.Responses;

namespace parking_lot_system.Interfaces
{
    public interface IAuthService
    {
        LoginResponse? Login(LoginRequest request);
    }
}
