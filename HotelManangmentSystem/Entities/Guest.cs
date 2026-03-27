using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelManangmentSystem.Entities
{
    public class Guest
    {
        public int GuestId{ get; set; }

        [Required]
        [Column("first_name", TypeName = "nvarchar(50)")]  
        public required string FirstName { get; set; }

        [Required]
        [Column("last_name", TypeName = "nvarchar(50)")]
        public required string LastName { get; set; }

        [Required]
        [Column("birth_day", TypeName = "date")]
        public DateTime? BirthDay { get; set; }

        [Required]
        [Column("gender", TypeName = "nvarchar(50)")]
        public required string Gender { get; set; }

        [Required]
        [Column("phone_number", TypeName = "nvarchar(50)")]
        public required string PhoneNumber { get; set; }

        [Required]
        [Column("email_address",TypeName ="varchar(50)")]
        public required string EmailAddress { get; set; }

        [Required]
        public int NumberGuest { get; set; }

        [Required]
        public required string StreetAddress { get; set; }

        [Required, MaxLength(50)]
        public required string AptSuite { get; set; }

        [Required]
        public required string City { get; set; }

        [Required, MaxLength(50)]
        public required string State { get; set; }

        [Required, Column(TypeName = "nchar(10)")]
        public required string ZipCode { get; set; }

        /*Navigation property*/
        public virtual ICollection<Reservation> Reservations { get; set; }= new List<Reservation>();
    }
}
