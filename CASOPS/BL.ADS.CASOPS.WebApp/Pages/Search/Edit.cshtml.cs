using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class EditModel : PageModel
    {
        private readonly BL.ADS.CASOPS.Data2.CASContext _context;

        public EditModel(BL.ADS.CASOPS.Data2.CASContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MasterList MasterList { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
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

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(MasterList).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterListExists(MasterList.Shelfmark))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool MasterListExists(string id)
        {
            return _context.MasterLists.Any(e => e.Shelfmark == id);
        }
    }
}
