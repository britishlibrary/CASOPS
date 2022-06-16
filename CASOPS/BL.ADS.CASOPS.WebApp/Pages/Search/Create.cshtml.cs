using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class CreateModel : PageModel
    {
        private readonly CASContext _context;

        [ViewData]
        public string Msg { get; set; }

        public CreateModel(CASContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MasterList MasterList { get; set; }

        public string ShelfmarkId { get; set; }
           
        public IActionResult OnGet()
        {
            return Page();
        }
         
        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!string.IsNullOrEmpty(Request.Form["Shelfmark"].ToString()))
            {
                if (Regex.IsMatch(Request.Form["Shelfmark"].ToString(), @"^\d{4}(\.\d{6})"))
                {
                    if (await _context.MasterLists.AnyAsync(m => m.Shelfmark == Request.Form["Shelfmark"].ToString()))
                    {
                      Msg = "Shelfmark already in use.";
                      return Page();
                    }
                    else
                    {
                      var newTitle = new MasterList()
                      {
                        Shelfmark = Request.Form["Shelfmark"],
                        Issn = Request.Form["Issn"],
                        Title = Request.Form["Title"].ToString().ToUpper(),
                        Status = "l"
                      };
                      await _context.MasterLists.AddAsync(newTitle);

                      await _context.SaveChangesAsync();
                    }
                }
                else
                {
                  Msg = "Please enter a valid Shelfmark";
                  return Page();
                }
            }
            else
            {
              Msg = "Please enter a Shelfmark";
              return Page();
            }

            return RedirectToPage("./Index");
                 
        }
    }
}
