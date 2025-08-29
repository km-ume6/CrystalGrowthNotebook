using CrystalGrowthNotebook.Data;
using CrystalGrowthNotebook.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace CrystalGrowthNotebook.Pages
{
    public class CGNotesModel : PageModel
    {
        private readonly ManufacturingContext _context;

        public CGNotesModel(ManufacturingContext context)
        {
            _context = context;
        }

        public List<CGNote> CGNoteList { get; set; } = new();

        public async Task OnGetAsync()
        {
            var notes = await _context.CGNotes
                .Where(x => x.CrystalGrowthDate != null)
                .ToListAsync();

            CGNoteList = notes
                .GroupBy(x => x.MachineName)
                .Select(g => g.OrderByDescending(x => x.CrystalGrowthDate).First())
                .OrderByDescending(x => x.CrystalGrowthDate)
                .ToList();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                // Raw SQLで直接削除
                await _context.Database.ExecuteSqlRawAsync("DELETE FROM CGNotes WHERE CGNoteId = {0}", id);
                Console.WriteLine($"削除成功: ID={id}");
                return RedirectToPage("/CGNotes");
            }
            catch (Exception ex)
            {
                // エラーログ出力
                Console.WriteLine($"削除エラー: {ex.Message}");
                return RedirectToPage("/CGNotes");
            }
        }
    }
}
