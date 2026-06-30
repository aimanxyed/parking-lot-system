namespace parking_lot_system.Entities
{
    

    public class LargeSpot : ParkingSpot
    {
        public override bool CanFitVehicle(Vehicle vehicle)
        {
            return true;
        }
    }
}
