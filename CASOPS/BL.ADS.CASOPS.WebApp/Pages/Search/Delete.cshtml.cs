using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
	public class DeleteModel : PageModel
    {
        private readonly CASContext _context;

        public DeleteModel(CASContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MasterList MasterList { get; set; }

        [BindProperty]
        public static string ShelfmarkId { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            ShelfmarkId = id;

            if (id == null)
            {
                return NotFound();
            }

            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == id);

            if (MasterList == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            MasterList = await _context.MasterLists.FindAsync(id);

            if (MasterList != null)
            {
                _context.MasterLists.Remove(MasterList);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
