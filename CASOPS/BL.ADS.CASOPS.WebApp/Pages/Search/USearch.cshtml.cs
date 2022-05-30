using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using System.Text.RegularExpressions;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class SearchModel : PageModel
    {
        private readonly CASContext _context;

        public SearchModel(CASContext context)
        {
            _context = context;
        }

        public IList<MasterList> MasterList { get;set; }

        public async Task OnGetAsync(string Id)
        {
            MasterList = await _context.MasterLists.Where(x=>x.Shelfmark==Id).ToListAsync();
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
