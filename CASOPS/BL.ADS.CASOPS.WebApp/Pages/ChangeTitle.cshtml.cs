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

        public async Task<IActionResult> OnGetAsync()
        {
			    //ShelfmarkId = id;
			    //if (id == null)
			    //{
				   // return NotFound();
			    //}

			    TitleChange = await _context.TitleChanges.FirstOrDefaultAsync(m=>m.OldShelfmark == "0812.870000");

          if (TitleChange == null)
          {
            return NotFound();
          }
          return Page();
        }
    }
}
