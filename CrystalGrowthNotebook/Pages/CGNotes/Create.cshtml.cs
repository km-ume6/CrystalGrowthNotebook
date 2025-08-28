using CrystalGrowthNotebook.Data;
using CrystalGrowthNotebook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CrystalGrowthNotebook.Pages.CGNotes
{
    public class CreateModel : PageModel
    {
        private readonly ManufacturingContext _context;

        public CreateModel(ManufacturingContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CGNote CGNote { get; set; } = new();

        // データベースから取得する選択肢プロパティ
        public List<string> MachineNameOptions { get; set; } = new();
        public List<string> DopantsOptions { get; set; } = new();
        public List<string> OperatorOptions { get; set; } = new();
        public List<string> PelletLot1Options { get; set; } = new();
        public List<string> PelletLot2Options { get; set; } = new();
        public List<string> PelletLot3Options { get; set; } = new();
        public List<string> CulletLot1Options { get; set; } = new();
        public List<string> CulletLot2Options { get; set; } = new();
        public List<string> CulletLot3Options { get; set; } = new();
        public List<string> CrucibleNameOptions { get; set; } = new();
        public List<string> InsideInsulationCompositionOptions { get; set; } = new();
        public List<string> BottomInsulationCompositionOptions { get; set; } = new();
        public List<string> FurnaceCondition1Options { get; set; } = new();
        public List<string> FurnaceCondition2Options { get; set; } = new();
        public List<string> RingHeightPositionOptions { get; set; } = new();
        public List<string> UsingDiskOptions { get; set; } = new();
        public List<string> GravityCenterWCOptions { get; set; } = new();
        public List<string> HeightPositionWCOptions { get; set; } = new();
        public List<string> LiquidLevelOptions { get; set; } = new();

        public async Task OnGetAsync()
        {
            CGNote.CrystalGrowthDate = DateTime.Today;
            
            // 過去入力値リストを頻度順で取得（Editページと同じ方式）
            MachineNameOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.MachineName))
                .GroupBy(x => x.MachineName)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            DopantsOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.Dopants))
                .GroupBy(x => x.Dopants)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            OperatorOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.Operator))
                .GroupBy(x => x.Operator)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            PelletLot1Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.PelletLot1))
                .GroupBy(x => x.PelletLot1)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            PelletLot2Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.PelletLot2))
                .GroupBy(x => x.PelletLot2)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            PelletLot3Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.PelletLot3))
                .GroupBy(x => x.PelletLot3)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            CulletLot1Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.CulletLot1))
                .GroupBy(x => x.CulletLot1)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            CulletLot2Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.CulletLot2))
                .GroupBy(x => x.CulletLot2)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            CulletLot3Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.CulletLot3))
                .GroupBy(x => x.CulletLot3)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            CrucibleNameOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.CrucibleName))
                .GroupBy(x => x.CrucibleName)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            InsideInsulationCompositionOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.InsideInsulationComposition))
                .GroupBy(x => x.InsideInsulationComposition)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            BottomInsulationCompositionOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.BottomInsulationComposition))
                .GroupBy(x => x.BottomInsulationComposition)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            FurnaceCondition1Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.FurnaceCondition1))
                .GroupBy(x => x.FurnaceCondition1)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            FurnaceCondition2Options = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.FurnaceCondition2))
                .GroupBy(x => x.FurnaceCondition2)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            RingHeightPositionOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.RingHeightPosition))
                .GroupBy(x => x.RingHeightPosition)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            UsingDiskOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.UsingDisk))
                .GroupBy(x => x.UsingDisk)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            GravityCenterWCOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.GravityCenterWC))
                .GroupBy(x => x.GravityCenterWC)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            HeightPositionWCOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.HeightPositionWC))
                .GroupBy(x => x.HeightPositionWC)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
            
            LiquidLevelOptions = await _context.CGNotes
                .Where(x => !string.IsNullOrEmpty(x.LiquidLevel))
                .GroupBy(x => x.LiquidLevel)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync(); // バリデーションエラー時に選択肢再取得
                return Page();
            }

            _context.CGNotes.Add(CGNote);
            await _context.SaveChangesAsync();
            return RedirectToPage("/CGNotes");
        }
    }
}