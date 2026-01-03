using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackendEjercicio2.Models.Entities
{
    [Table("PROVIDERS")]
    public class Provider
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string LegalName { get; set; }
        [MaxLength(200)]
        public string TradeName { get; set; }

        [Required]
        [StringLength(11)]
        public string TaxId { get; set; }
        [MaxLength(20)]
        public string Phone { get; set; }
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }
        [MaxLength(200)]
        public string Website { get; set; }
        [MaxLength(300)]
        public string Addresss { get; set; }
        [Required]
        [MaxLength(100)]
        public string Country { get; set; }

        [Column(TypeName ="decimal(18,2)")]
        public decimal AnnualRevenue { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
