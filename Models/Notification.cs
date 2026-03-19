using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Notification
    {
        [Key] 
        public int NotificationID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; }

        public string Message { get; set; } = string.Empty; 
        public string Category { get; set; } = string.Empty; 
        public string Status { get; set; } = string.Empty; 
        public DateTime CreatedDate { get; set; }


        /*-----------------------Navigation Properties-------------------*/

        public User? User { get; set; } // Relation property to user
    }
}