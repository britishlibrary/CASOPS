using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class CreateModel : PageModel
    {
        private readonly BL.ADS.CASOPS.Data2.CASContext _context;

        public CreateModel(BL.ADS.CASOPS.Data2.CASContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public MasterList MasterList { get; set; }

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.MasterLists.Add(MasterList);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
