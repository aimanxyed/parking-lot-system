using ParkingLotAPI.Domain.Enums;
using ParkingLotAPI.Domain.Interfaces;

namespace ParkingLotAPI.Application.Services;

public static class FeeCalculatorFactory
{
    private static readonly Dictionary<FeeStrategy, IFeeCalculator> _calculators = new()
    {
        { FeeStrategy.Hourly, new HourlyFeeCalculator() },
        { FeeStrategy.Daily, new DailyFeeCalculator() },
        { FeeStrategy.Flat, new FlatFeeCalculator() }
    };

    public static IFeeCalculator GetCalculator(FeeStrategy strategy)
    {
        return _calculators[strategy];
    }
}
