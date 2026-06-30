namespace ParkingLotAPI.Domain.Interfaces;

public class HourlyFeeCalculator : IFeeCalculator
{
    private const decimal RatePerHour = 50m;

    public decimal Calculate(DateTime entryTime, DateTime exitTime)
    {
        var hours = Math.Ceiling((exitTime - entryTime).TotalHours);
        return (decimal)hours * RatePerHour;
    }
}

public class DailyFeeCalculator : IFeeCalculator
{
    private const decimal RatePerDay = 500m;

    public decimal Calculate(DateTime entryTime, DateTime exitTime)
    {
        var days = Math.Ceiling((exitTime - entryTime).TotalDays);
        return (decimal)days * RatePerDay;
    }
}

public class FlatFeeCalculator : IFeeCalculator
{
    private const decimal FlatRate = 200m;

    public decimal Calculate(DateTime entryTime, DateTime exitTime)
    {
        return FlatRate;
    }
}
