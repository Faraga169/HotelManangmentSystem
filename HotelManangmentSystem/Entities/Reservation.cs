using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelManangmentSystem.Entities
{
    public class Reservation
    {
	   public int ReservationId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalBill { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime ArrivalTime { get; set ; }

        [Required, DataType(DataType.Date)]
        public DateTime LeavingTime { get; set; }  

        [Required]
        public bool CheckIn { get; set; }

        [Required]
        public int BreakFast { get; set; }

        [Required]
        public int Lunch { get; set; }

        [Required]
        public int Dinner { get; set; }

        [Required]
        public bool Cleaning { get; set; }

        [Required]
        public bool Towel { get; set; }

        [Required]
        public bool SSurprise { get; set; }

        [Required]
        public bool SupplyStatus { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal FoodBill { get; set; }

        /*Navigation property*/
        public virtual Guest Guest { get; set; } = null!;

        public virtual ICollection<Payment> Payments { get; set; }=new HashSet<Payment>();

        public virtual Room Room { get; set; } = null!;

        [ForeignKey(nameof(Guest))]
        public int GuestId{ get; set; }


        [ForeignKey(nameof(Room))]
        public int RoomId { get; set; }

       

    }
}
