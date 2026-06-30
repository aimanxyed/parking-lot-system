namespace parking_lot_system.Entities
{
   

    public class Floor
    {
        public int Id { get; set; }

        public int FloorNumber { get; set; }

        // Foreign Key
        public int ParkingLotId { get; set; }

        // Navigation Property
        public ParkingLot ParkingLot { get; set; } = null!;//non-nullable reference type

        public ICollection<ParkingSpot> ParkingSpots { get; set; } = new List<ParkingSpot>();
    }
}
