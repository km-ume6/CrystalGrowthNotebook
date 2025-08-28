using CrystalGrowthNotebook.Data;
using CrystalGrowthNotebook.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CrystalGrowthNotebook.Pages
{
    public class CGNotesModel : PageModel
    {
        private readonly ManufacturingContext _context;

        public CGNotesModel(ManufacturingContext context)
        {
            _context = context;
        }

        public List<CGNote> CGNoteList { get; set; } = new List<CGNote>();

        public async Task OnGetAsync()
        {
            CGNoteList = await _context.CGNotes.ToListAsync();
        }
    }
}
