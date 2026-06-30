namespace parking_lot_system.Entities
{
   

    public class CompactSpot : ParkingSpot
    {
        public override bool CanFitVehicle(Vehicle vehicle)
        {
            return vehicle is Car || vehicle is Motorcycle;
        }
    }
}
