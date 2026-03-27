using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelManangmentSystem.Entities
{
    public class Payment
    {
        
        public int PaymentId { get; set; }

        [Required, Column(TypeName = "nvarchar(20)")]
        public required  string PaymentType { get; set; }  

        [Column(TypeName = "nvarchar(20)")]
        public string? CardType { get; set; }   

        [MaxLength(16)]
        public string? CardNumber { get; set; }

        [MaxLength(5)]
        public string? CardExpiry { get; set; }

        [MaxLength(4)]
        public string? CardCVC { get; set; }

        /* Navigation Property*/
        [ForeignKey(nameof(Reservation))]
        public int ReservationId { get; set; }
        public virtual Reservation Reservation { get; set; } = null!;
    }
}
