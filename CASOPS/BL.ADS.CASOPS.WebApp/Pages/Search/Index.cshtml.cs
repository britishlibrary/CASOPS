using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.RegularExpressions;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
	public class IndexModel : PageModel
  {
        private readonly CASContext _context;

        public IndexModel(CASContext context)
        {
            _context = context;
        }

        public IList<MasterList> MasterList { get;set; }

        public async Task OnGetAsync()
        {
            MasterList = await _context.MasterLists.Where(r => r.Status == "l").OrderByDescending(n => n.Added)
                                                                               .Take(10)
                                                                               .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync(string SearchString)
        {
          if (!ModelState.IsValid)
          {
            return Page();
          }

          if (!String.IsNullOrEmpty(SearchString))
          {
              if (Regex.IsMatch(SearchString, @"^\d{4}(\.\d{6})"))
              {
                  MasterList = await _context.MasterLists.Where(x => x.Shelfmark == SearchString)
                                                       .ToListAsync();
					        if (MasterList.Count == 0)
                  { return RedirectToPage("/Search/NotFound"); }
              }
              else
              {
                  return RedirectToPage("/Search/NotFound");
              }
        
              return Page();
           }
           else
           {
              return RedirectToPage("/Search/NotFound");
           }
        }
  }
}
