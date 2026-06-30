namespace parking_lot_system.Entities
{
   

    public class HandicappedSpot : ParkingSpot
    {
        public override bool CanFitVehicle(Vehicle vehicle)
        {
            return vehicle is Car || vehicle is Motorcycle; // Handicapped spots can accommodate cars and motorcycles
        }
    }
}
