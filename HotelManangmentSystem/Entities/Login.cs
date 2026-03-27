using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelManangmentSystem.Entities
{
    public enum Role { 
    
        Guest,
        Receptionist
                     }


    public class Login
    {
        
        [Required, MaxLength(50)]
        [Key]
        public required string UserName { get; set; }

        [Required, MaxLength(50)]
        public required string Password { get; set; }

        public Role Role { get; set; }

    }
}
