using CrystalGrowthNotebook.Data;
using CrystalGrowthNotebook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrystalGrowthNotebook.Pages.CGNotes
{
    public class DeleteModel : PageModel
    {
        private readonly ManufacturingContext _context;

        public DeleteModel(ManufacturingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CGNote CGNote { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            CGNote = await _context.CGNotes.FindAsync(id);
            if (CGNote == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var note = await _context.CGNotes.FindAsync(CGNote.CGNoteId);
            if (note == null)
            {
                return NotFound();
            }

            _context.CGNotes.Remove(note);
            await _context.SaveChangesAsync();
            return RedirectToPage("/CGNotes");
        }
    }
}