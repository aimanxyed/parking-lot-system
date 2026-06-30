using ParkingLotAPI.Domain.Enums;

namespace parking_lot_system.Entities
{
    

    public class ParkingTicket
    {
        public int Id { get; set; }

        public DateTime EntryTime { get; set; }

        public DateTime? ExitTime { get; set; }

        public decimal? Fee { get; set; }
        public string FeeType { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        // Foreign Keys

        public int VehicleId { get; set; }

        public Vehicle Vehicle { get; set; } = null!;

        public int ParkingSpotId { get; set; }

        public ParkingSpot ParkingSpot { get; set; } = null!;
        public FeeStrategy FeeStrategy { get; internal set; }
    }
}
