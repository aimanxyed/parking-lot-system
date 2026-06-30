namespace parking_lot_system.Interfaces
{
    public interface IFeeStrategy
    {
        decimal CalculateFee(DateTime entryTime, DateTime exitTime);
    }
}
