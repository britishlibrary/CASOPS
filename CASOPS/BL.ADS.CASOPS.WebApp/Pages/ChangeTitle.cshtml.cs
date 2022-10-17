using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public class ChangeTitleModel : PageModel
    {
        private readonly CASContext _context;
        private readonly IConfiguration _configuration;
        public ChangeTitleModel(CASContext context, IConfiguration configuration)
        {
          _context = context;
          _configuration = configuration.GetSection("CASOPSService");
        }
        [ViewData]
        public string Msg { get; set; }
        [ViewData]
        public string CancelMsg { get; set; }
        [ViewData]
        public string Pad { get; set; }
        [ViewData]
        public string DateMsg { get; set; }

        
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
       
          return Page();
        }

        public async Task<IActionResult> OnPostAddChangeAsync()
        {
          if (Regex.IsMatch(Request.Form["NewShelfmark"], @"^\d{4}(\.\d{6})"))
          {
            if (await _context.MasterLists.AnyAsync(m => m.Shelfmark == Request.Form["NewShelfmark"].ToString()))
            {
              Msg = "Id must be unique.";
              Pad ="...";
              MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
              return Page();
            }
            else
            {
              try
              {
                MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);

                var titleChange = new TitleChange()
                {
                  OldShelfmark = MasterList.Shelfmark,
                  OldIssn = MasterList.Issn,
                  OldTitle = MasterList.Title,
                  Dateofchange = DateTime.Now,
                  NewShelfmark = Request.Form["NewShelfmark"],
                  NewIssn = Request.Form["NewIssn"],
                  NewTitle = Request.Form["NewTitle"].ToString().ToUpper(),
                  LastIssue = Request.Form["LastIssue"],
                  Reason = Request.Form["Reason"]
                };
                await _context.TitleChanges.AddAsync(titleChange);
                await _context.SaveChangesAsync();

						    var newTitle = new MasterList()
						    {
							    Shelfmark = Request.Form["NewShelfmark"],
							    Issn = Request.Form["NewIssn"],
							    Title = Request.Form["NewTitle"].ToString().ToUpper(),
							    Added = System.DateTime.Now,
							    Status = "l"
						    };
						    await _context.MasterLists.AddAsync(newTitle);
						    await _context.SaveChangesAsync();

						    MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
						    MasterList.Removed = DateTime.Now;
						    MasterList.Status = "d";
                _context.Attach(MasterList).State = EntityState.Modified;
                await _context.SaveChangesAsync();
              }
              catch (Exception ex)
              {
                ex.InnerException.ToString(); 
              }
            }

          }
          else
          {
            Msg = "Please enter a Shelfmark";
            Pad = "...";
            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
            return Page();
          }
            return Redirect("./Search/"); 
        }

        public async Task<IActionResult> OnPostCancelPublicationAsync()
        {
          if (Regex.IsMatch(Request.Form["NewShelfmark"], @"^\d{4}(\.\d{6})"))
          {
            Msg = "Remove new shelfmark before you cancel";
            Pad = "...";
            return Page();
          }
			    else 
          {
              try
              {
                MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
                MasterList.Removed = DateTime.Now;
                MasterList.Status = "d";
                _context.Attach(MasterList).State = EntityState.Modified;
                await _context.SaveChangesAsync();
              }
              catch (Exception ex)
              {
                ex.InnerException.ToString();
              }
          }
       
          return Redirect("./Search/");
        }
    }
}
