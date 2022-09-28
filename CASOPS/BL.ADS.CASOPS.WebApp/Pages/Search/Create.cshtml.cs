using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class CreateModel : PageModel
    {
        private readonly CASContext _context;
        //private readonly IConfigurationSection _configuration;

        [ViewData]
        public string ShMsg { get; set; }
        [ViewData]
        public string TitleMsg { get; set; }
        [ViewData]
        public string IssnMsg { get; set; }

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


            if (!Regex.IsMatch(Request.Form["Title"].ToString().Trim(), @"^\w+"))
            {
              TitleMsg = "Please enter a title";
              return Page();
            }
            if (!Regex.IsMatch(Request.Form["Issn"].ToString().Trim(), @"^\w{4}\-\w{4}"))
            {
              IssnMsg = "Use a valid ISSN format or use NONE-XXXX";
              return Page();
            }
            if (!string.IsNullOrEmpty(Request.Form["Shelfmark"].ToString()))
            {
                if (Regex.IsMatch(Request.Form["Shelfmark"].ToString(), @"^\d{4}(\.\d{6})\b"))
                {
                   
                    if (await _context.MasterLists.AnyAsync(m => m.Shelfmark == Request.Form["Shelfmark"].ToString()))
                    {
                      ShMsg = "Shelfmark already in use.";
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
                  ShMsg = "Please enter a valid Shelfmark";
                  return Page();
                }
            }
            else
            {
              ShMsg = "Please enter a Shelfmark";
              return Page();
            }

           
			      
            return RedirectToPage("./Index");
                 
        }
    }
}
