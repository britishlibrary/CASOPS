using System.Threading.Tasks;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    public class ChangeTitleModel : PageModel
    {
        private readonly CASContext _context;

        public ChangeTitleModel(CASContext context)
        {
          _context = context;
        }
        [BindProperty]
        public static string ShelfmarkId { get; set; }

        [BindProperty]
        public TitleChange TitleChange { get; set; }

        [BindProperty]
        public MasterList MasterList { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
          ShelfmarkId = id;

          if (id == null)
			    {
				    return NotFound();
			    }

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m=>m.Shelfmark == id);
          //TitleChange.OldShelfmark = mList.Shelfmark;
          //TitleChange.OldIssn = mList.Issn;
          //TitleChange.OldTitle = mList.Title;


          //if (TitleChange == null)
          //{
          //  return NotFound();
          //}
          return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
         
          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          string CompanyName = Request.Form["CompanyName"];
          return Page();
        }
        public async Task<IActionResult> OnPostProduceFileAsync()
        {

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          string CompanyName = Request.Form["CompanyName"];
          return Page();
        }
        public async Task<IActionResult> OnPostAddChangeAsync()
        {

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          
          return Page();
        }
        public async Task<IActionResult> OnPostViewHistoryAsync()
        {

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          
          return Page();
        }
  }
}
