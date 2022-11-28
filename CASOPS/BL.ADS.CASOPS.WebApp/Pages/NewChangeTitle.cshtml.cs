using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    
    public class NewChangeTitleModel : PageModel
    {
        private readonly CASContext _context;
        private readonly IConfiguration _configuration;
        public NewChangeTitleModel(CASContext context, IConfiguration configuration)
        {
          _context = context;
          _configuration = configuration.GetSection("CASOPSService");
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

            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == id);

            if (MasterList == null)
            {
              return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
          var titleChange = new TitleChange()
          {
            NewShelfmark = Request.Form["Shelfmark"].ToString(),
            NewIssn = Request.Form["Issn"].ToString(),
            NewTitle = Request.Form["Title"].ToString().ToUpper(),
            LastIssue = Request.Form["LastIssue"].ToString(),
            Reason = Request.Form["Reason"].ToString(),
            Dateofchange = DateTime.Now,
          };
          await _context.TitleChanges.AddAsync(titleChange);

          await _context.SaveChangesAsync();

          return Redirect("./Search/");
        }

  }
}
