using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryMVCApp.Models
{
    public class Equipment
    {
        // 1. Primary Key
        public int Id { get; set; }

        // 2. Unique lab asset code
        [Required]
        [StringLength(20)]
        [Display(Name = "Asset Tag")]
        public string AssetTag { get; set; } = string.Empty;

        // 3. Equipment name
        [Required]
        [StringLength(100)]
        [Display(Name = "Item Name")]
        public string ItemName { get; set; } = string.Empty;

        // 4. Manufacturer or brand
        [Required]
        [StringLength(60)]
        public string Brand { get; set; } = string.Empty;

        // 5. Foreign Key linking to Category
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // 6. Acquisition cost per unit in PHP
        [Range(0, 500000)]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Unit Cost (PHP)")]
        public decimal UnitCost { get; set; }

        // 7. Total physical units owned by the lab
        [Range(1, 500)]
        [Display(Name = "Total Quantity")]
        public int TotalQuantity { get; set; }

        // 8. Current units available for borrowing
        [Range(0, 500)]
        [Display(Name = "Available Stock")]
        public int AvailableStock { get; set; }

        // 9. Date purchased/added
        [DataType(DataType.Date)]
        [Display(Name = "Date Acquired")]
        public DateTime DateAcquired { get; set; } = DateTime.Today;

        // 10. Condition flag (True = Operational, False = Under Repair)
        [Display(Name = "Is Operational")]
        public bool IsOperational { get; set; } = true;

        // Navigation properties
        public Category? Category { get; set; }
        public List<BorrowRecord> BorrowRecords { get; set; } = new();
    }
}