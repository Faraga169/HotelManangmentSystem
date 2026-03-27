using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelManangmentSystem.Entities
{
    public enum RoomType { 
    
        Single,
        Double,
        Suite
    }
    public class Room
    {
        public int RoomId { get; set; }

        [Required, Column(TypeName = "nchar(10)")]
        public required RoomType RoomType { get; set; }

        [Required, Column(TypeName = "nchar(10)")]
        public required string RoomFloor { get; set; }

        [Required, Column(TypeName = "nchar(10)")]
        public required string RoomNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerNight { get; set; }

        public bool IsAvailable { get; set; }

        /*Navigation Property*/
        public virtual ICollection<Reservation> Reservations { get; set; } = new HashSet<Reservation>();
    }
}
