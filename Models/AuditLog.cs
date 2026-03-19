using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class AuditLog                     // Tracks system activity like Login, Updates etc.
    {
        [Key]
        public int AuditID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; } // Foreign key linking to user

        [Required]
        public string Action { get; set; } = string.Empty; // Action Performed ( Login, Update etc)
        public DateTime Timestamp { get; set; }


        /*-----------------------Navigation Properties-------------------*/


        public User? User { get; set; } // One User can have many AuditLogs



    }
}