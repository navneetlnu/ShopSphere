using System.ComponentModel.DataAnnotations;

namespace ShopSphere.Models
{
    public class MarketplaceReport
    {
        [Key] 
        public int ReportID { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string Metrics { get; set; } = string.Empty;
        public DateTime GeneratedDate { get; set; }
    }
}