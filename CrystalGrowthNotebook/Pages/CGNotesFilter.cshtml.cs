using CrystalGrowthNotebook.Data;
using CrystalGrowthNotebook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CrystalGrowthNotebook.Pages
{
    public class CGNotesFilterModel : PageModel
    {
        private readonly ManufacturingContext _context;
        public List<CGNote> CGNoteList { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Operator { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? MachineName { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? CrystalGrowthDate { get; set; }
        public string? CrystalGrowthDateString => CrystalGrowthDate?.ToString("yyyy-MM-dd");

        public bool HasSearched { get; set; } = false;

        public CGNotesFilterModel(ManufacturingContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            HasSearched = !string.IsNullOrEmpty(Operator) || !string.IsNullOrEmpty(MachineName) || CrystalGrowthDate != null;
            if (!HasSearched)
            {
                CGNoteList = new List<CGNote>();
                return;
            }

            var query = _context.CGNotes.AsQueryable();
            if (!string.IsNullOrEmpty(Operator))
                query = query.Where(x => x.Operator == Operator);
            if (!string.IsNullOrEmpty(MachineName))
                query = query.Where(x => x.MachineName == MachineName);
            if (CrystalGrowthDate != null)
                query = query.Where(x => x.CrystalGrowthDate == CrystalGrowthDate);

            CGNoteList = await query.OrderByDescending(x => x.CrystalGrowthDate).ToListAsync();
        }
    }
}
