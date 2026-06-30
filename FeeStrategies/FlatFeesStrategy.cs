using parking_lot_system.Interfaces;

namespace parking_lot_system.FeeStrategies
{
    public class FlatFeeStrategy : IFeeStrategy
    {
        public decimal CalculateFee(DateTime entryTime, DateTime exitTime)
        {
            return 200;// Flat fee of 200 for motorcycles
        }
    }
}
