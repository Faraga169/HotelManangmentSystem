using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using HotelManangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
namespace HotelManangmentSystem.Context
{
    public class HotelDbContext:DbContext
    {
        public HotelDbContext()
        {
            
        }
      

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=HotelDB;Integrated Security=true;Encrypt=false;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Login>(builder =>
            {
                builder.HasData(LoginDetails());
                
            });

            modelBuilder.Entity<Room>(builder =>
            {

                builder.HasData(RoomDetails());
            });

            modelBuilder.Entity<Reservation>(builder =>
            {

                builder.HasData(ReservationDetails());
            });

            modelBuilder.Entity<Guest>(builder =>
            {

                builder.HasData(GuestDetails());
            });
            modelBuilder.Entity<Payment>(builder =>
            {

                builder.HasData(PaymentDetails());
            });
            base.OnModelCreating(modelBuilder);
        }

        private List<Payment> PaymentDetails()
        {
            var Payment = new List<Payment>()
            {
                new Payment
    {
        PaymentId = 1,
        ReservationId = 1,
        PaymentType = "Card",
        CardType = "Visa",
        CardNumber = "1234567812345678",
        CardExpiry = "12/28",
        CardCVC = "123"
    },
    new Payment
    {
        PaymentId = 2,
        ReservationId = 2,
        PaymentType = "Cash",
        CardType = null,
        CardNumber = null,
        CardExpiry = null,
        CardCVC = null
    }
            };

            return Payment;
        }

        private List<Reservation> ReservationDetails()
        {
            var Reservation= new List<Reservation>() {
             new Reservation
    {
        ReservationId = 1,
        GuestId = 1,
        RoomId = 1,
        TotalBill = 1500,
        ArrivalTime = new DateTime(2026, 3, 20),
        LeavingTime = new DateTime(2026, 3, 25),
        CheckIn = true,
        BreakFast = 2,
        Lunch = 1,
        Dinner = 1,
        Cleaning = true,
        Towel = true,
        SSurprise = false,
        SupplyStatus = true,
        FoodBill = 300
    },
    new Reservation
    {
        ReservationId = 2,
        GuestId = 2,
        RoomId = 2,
        TotalBill = 2000,
        ArrivalTime = new DateTime(2026, 4, 1),
        LeavingTime = new DateTime(2026, 4, 5),
        CheckIn = false,
        BreakFast = 1,
        Lunch = 1,
        Dinner = 1,
        Cleaning = true,
        Towel = false,
        SSurprise = true,
        SupplyStatus = false,
        FoodBill = 200
    }
            };

            return Reservation;
        }

        private List<Room> RoomDetails()
        {
            var room = new List<Room>() {

                 new Room { RoomId = 1, RoomType = RoomType.Single, RoomFloor = "1", RoomNumber = "101", PricePerNight = 500 },
        new Room { RoomId = 2, RoomType = RoomType.Double, RoomFloor = "1", RoomNumber = "102", PricePerNight = 800 },
        new Room { RoomId = 3, RoomType = RoomType.Suite, RoomFloor = "2", RoomNumber = "201", PricePerNight = 1500 }
            };

            return room;
           
        }


        private List<Login> LoginDetails()
        {
            var login = new List<Login>()
    {
        new Entities.Login { UserName = "admin", Password = "123", Role = Role.Receptionist },
        new Entities.Login { UserName = "guest1", Password = "123", Role = Role.Guest }
    };

            return login;
        }


        private List<Guest> GuestDetails()
        {
            var guest = new List<Guest>()
    {

    new Guest
    {
        GuestId = 1,
        FirstName = "Ahmed",
        LastName = "Hani",
        BirthDay = new DateTime(2000, 5, 10),
        Gender = "Male",
        PhoneNumber = "01012345678",
        EmailAddress = "ahmed@example.com",
        NumberGuest = 2,
        StreetAddress = "Nasr City",
        AptSuite = "A1",
        City = "Cairo",
        State = "Cairo",
        ZipCode = "12345"
    },
    new Guest
    {
        GuestId = 2,
        FirstName = "Sara",
        LastName = "Ali",
        BirthDay = new DateTime(1998, 8, 20),
        Gender = "Female",
        PhoneNumber = "01198765432",
        EmailAddress = "sara@example.com",
        NumberGuest = 1,
        StreetAddress = "Maadi",
        AptSuite = "B2",
        City = "Cairo",
        State = "Cairo",
        ZipCode = "54321"
    }
            };
       return guest;

        }
        
       

         
        

        public virtual DbSet<Login> Login { get; set; }

        public virtual DbSet<Guest> Guests  { get; set; }

        public virtual DbSet<Payment> Payments { get; set; }

        public virtual DbSet<Reservation> Reservations { get; set; }

        public virtual DbSet<Room> Rooms { get; set; }
    }
}
