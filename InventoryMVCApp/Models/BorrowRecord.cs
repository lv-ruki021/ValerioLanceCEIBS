using System.ComponentModel.DataAnnotations;

namespace InventoryMVCApp.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        // Foreign Key to Borrower
        [Display(Name = "Borrower")]
        public int BorrowerId { get; set; }

        // Foreign Key to Equipment
        [Display(Name = "Equipment")]
        public int EquipmentId { get; set; }

        [Required]
        [Range(1, 500)]
        public int Quantity { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; } = DateTime.Today;

        [Display(Name = "Returned")]
        public bool IsReturned { get; set; } = false;

        // Navigation properties
        public Borrower? Borrower { get; set; }
        public Equipment? Equipment { get; set; }
    }
}