using API.DTO.Admin;
using API.DTO.FlightBooking;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class ARSDBContext : DbContext
    {
        public ARSDBContext(DbContextOptions<ARSDBContext> options) : base(options) { }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Checkin> Checkins { get; set; }

        public DbSet<Airport> Airports { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<PublicResource> PublicResources { get; set; }


        public DbSet<FlightBookingDTO> FlightBookingDTO { get; set; }
        public DbSet<SeatStatusDTO> SeatStatusDTO { get; set; }
        public DbSet<FlightInfoDTO> FlightInfoDTO { get; set; }
        public DbSet<PassengerViewModel> PassengerViewModels { get; set; }
        public DbSet<UnitPrice> UnitPrices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Định nghĩa quan hệ nhiều-một (One-to-Many) hoặc nhiều-nhiều (Many-to-Many)

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.DepartureAirport)
                .WithMany(a => a.FlightsFrom)
                .HasForeignKey(f => f.DepartureAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.ArrivalAirport)
                .WithMany(a => a.FlightsTo)
                .HasForeignKey(f => f.ArrivalAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            // Schedule - Flight
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Flight)
                .WithMany(f => f.Schedules)
                .HasForeignKey(s => s.FlightId);

            // Ticket - Passenger
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Passenger)
                .WithMany(p => p.Tickets)
                .HasForeignKey(t => t.PassengerId);

            // Ticket - Schedule
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Schedule)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.ScheduleId);

            // Ticket - Seat
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Seat)
                .WithMany()
                .HasForeignKey(t => t.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            // Account - Account & Passenger
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Passenger)
                .WithMany()
                .HasForeignKey(a => a.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Latest
            modelBuilder.Entity<Account>()
               .HasOne(a => a.Passenger)
               .WithMany(p => p.Accounts)
               .HasForeignKey(a => a.PassengerId)
               .OnDelete(DeleteBehavior.Cascade);

            // Account - Checkin
            modelBuilder.Entity<Checkin>()
                .HasOne(c => c.Account) 
                .WithMany() 
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Transcation - Passenger & Ticket

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Ticket)
                .WithMany()
                .HasForeignKey(t => t.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

           


            modelBuilder.Entity<FlightBookingDTO>().HasNoKey();
            modelBuilder.Entity<SeatStatusDTO>().HasNoKey();
            modelBuilder.Entity<FlightInfoDTO>().HasNoKey();
            modelBuilder.Entity<PassengerViewModel>().HasNoKey();
        }

    }

}
