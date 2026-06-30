namespace parking_lot_system.Entities
{
    public class ParkingLot
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Floor> Floors { get; set; } = new List<Floor>();
    }
}
