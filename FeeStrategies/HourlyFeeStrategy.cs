using parking_lot_system.Interfaces;

namespace parking_lot_system.FeeStrategies
{
    public class HourlyFeeStrategy : IFeeStrategy
    {
        public decimal CalculateFee(DateTime entryTime, DateTime exitTime)
        {
            var hours = Math.Ceiling((exitTime - entryTime).TotalHours);// Calculate the total hours, rounding up to the nearest whole hour

            return (decimal)hours * 50;
        }
    }
}
