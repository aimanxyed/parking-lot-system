using Microsoft.EntityFrameworkCore;

using parking_lot_system.Entities;
using ParkingLotAPI.Domain.Enums;

namespace parking_lot_system.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ParkingLot> ParkingLots => Set<ParkingLot>();


        public DbSet<Floor> Floors => Set<Floor>();

        public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();

        public DbSet<Vehicle> Vehicles => Set<Vehicle>();

        public DbSet<ParkingTicket> ParkingTickets => Set<ParkingTicket>();

    
protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            base.OnModelCreating(modelBuilder);
           

           

            modelBuilder.Entity<Car>();
            modelBuilder.Entity<Motorcycle>();
            modelBuilder.Entity<Truck>();

            modelBuilder.Entity<ParkingLot>().HasData(
                new ParkingLot
                {
                    Id = 1,
                    Name = "City Parking",
                    Address = "Main Road"
                });

            modelBuilder.Entity<Floor>().HasData(
                new Floor
                {
                    Id = 1,
                    FloorNumber = 1,
                    ParkingLotId = 1
                },
                new Floor
                {
                    Id = 2,
                    FloorNumber = 2,
                    ParkingLotId = 1
                });
            modelBuilder.Entity<CompactSpot>().HasData(
   new CompactSpot { Id = 1, SpotNumber = "C-01", FloorId = 1, SpotType = SpotType.Compact }
);

            modelBuilder.Entity<LargeSpot>().HasData(
                new LargeSpot { Id = 2, SpotNumber = "L-01", FloorId = 1, SpotType = SpotType.Large }
            );

            modelBuilder.Entity<HandicappedSpot>().HasData(
                new HandicappedSpot { Id = 3, SpotNumber = "H-01", FloorId = 1, SpotType = SpotType.Handicapped }
            );

        }
    }
}
