using ParkingLotAPI.Domain.Enums;

namespace parking_lot_system.Entities
{
   

    public abstract class ParkingSpot
    {
        public int Id { get; set; }

        public string SpotNumber { get; set; } = string.Empty;

        public bool IsOccupied { get; private set; }
        //foreign key
        public int FloorId { get; set; }

        public Floor Floor { get; set; } = null!;

        public ParkingTicket? ActiveTicket { get; set; }
        public SpotType SpotType { get; internal set; }

        public void Occupy()
        {
            if (IsOccupied)
                throw new InvalidOperationException("Spot already occupied.");

            IsOccupied = true;
        }

        public void Free()
        {
            if (!IsOccupied)
                throw new InvalidOperationException("Spot already free.");

            IsOccupied = false;
        }

        public abstract bool CanFitVehicle(Vehicle vehicle); // Abstract method to check if a vehicle can fit in the spot
    }
}
