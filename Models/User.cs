using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ShopSphere.Models
{
    /*------------------------Unique constraint on email and phone------------------------------*/
    /*-------This ensures no two users can register with the same email or phone number---------*/

    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(Phone), IsUnique = true)]

    public class User                         // Represent all system users : Customer, Seller, Admin, Logistics, Ops
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;   // Role -> Customer, Seller, Logistics, Ops, Admin

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Password { get; set; } = string.Empty; 



        /*-----------------------Navigation Properties-------------------*/

        
        public ICollection<Order> Orders { get; set; } = new List<Order>(); // One user can place many orders
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>(); // One user can receive many notifications
        public Seller? Seller { get; set; } // One User can be Seller

    }
}