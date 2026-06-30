namespace ParkingLotAPI.Domain.Interfaces;

public interface IFeeCalculator
{
    decimal Calculate(DateTime entryTime, DateTime exitTime);
}
