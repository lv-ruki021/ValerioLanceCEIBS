using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMVCApp.Data;
using InventoryMVCApp.Models;

namespace InventoryMVCApp.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowRecords
                .Include(b => b.Borrower)
                .Include(b => b.Equipment)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
            return View(records);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new BorrowRecord { BorrowDate = DateTime.Today, Quantity = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowRecord borrowRecord)
        {
            var equipment = await _context.Equipments.FindAsync(borrowRecord.EquipmentId);

            if (equipment == null)
            {
                ModelState.AddModelError("EquipmentId", "Selected equipment does not exist.");
            }
            else if (!equipment.IsOperational)
            {
                ModelState.AddModelError("", $"Borrowing blocked: '{equipment.ItemName}' is currently Under Repair.");
            }
            else if (equipment.AvailableStock < borrowRecord.Quantity)
            {
                ModelState.AddModelError("Quantity", $"Borrowing blocked: Only {equipment.AvailableStock} unit(s) of '{equipment.ItemName}' available.");
            }

            if (ModelState.IsValid && equipment != null)
            {
                equipment.AvailableStock -= borrowRecord.Quantity;
                borrowRecord.IsReturned = false;

                _context.Add(borrowRecord);
                _context.Update(equipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdowns(borrowRecord.BorrowerId, borrowRecord.EquipmentId);
            return View(borrowRecord);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(r => r.Equipment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (record != null && !record.IsReturned)
            {
                record.IsReturned = true;
                if (record.Equipment != null)
                {
                    record.Equipment.AvailableStock += record.Quantity;
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns(int? selectedBorrower = null, int? selectedEquipment = null)
        {
            ViewData["BorrowerId"] = new SelectList(await _context.Borrowers.ToListAsync(), "Id", "FullName", selectedBorrower);

            var equipmentList = await _context.Equipments
                .Select(e => new
                {
                    e.Id,
                    DisplayText = $"{e.AssetTag} - {e.ItemName} (Stock: {e.AvailableStock} | {(e.IsOperational ? "Operational" : "Under Repair")})"
                })
                .ToListAsync();

            ViewData["EquipmentId"] = new SelectList(equipmentList, "Id", "DisplayText", selectedEquipment);
        }
    }
}