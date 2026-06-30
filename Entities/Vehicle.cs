using ParkingLotAPI.Domain.Enums;

namespace parking_lot_system.Entities
{


    public abstract class Vehicle
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public abstract VehicleType VehicleType { get; set; }
        public ICollection<ParkingTicket> ParkingTickets { get; set; } = new List<ParkingTicket>();
    }

    public class Motorcycle : Vehicle
    {
        public override VehicleType VehicleType { get; set; } = VehicleType.Motorcycle;
    }

    public class Car : Vehicle
    {
        public override VehicleType VehicleType { get; set; } = VehicleType.Car;
    }

    public class Truck : Vehicle
    {
        public override VehicleType VehicleType { get; set; } = VehicleType.Truck;
    }
}
