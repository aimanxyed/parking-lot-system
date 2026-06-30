using parking_lot_system.Interfaces;

namespace parking_lot_system.FeeStrategies
{
    public class DailyFeeStrategy : IFeeStrategy
    {
        public decimal CalculateFee(DateTime entryTime, DateTime exitTime)
        {
            var days = Math.Ceiling((exitTime - entryTime).TotalDays);

            return (decimal)days * 500;
        }
    }
}
