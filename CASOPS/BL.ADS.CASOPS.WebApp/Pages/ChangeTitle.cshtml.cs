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
        [ViewData]
        public string NShelfmark { get; set; }
        [ViewData]
        public string NIssn { get; set; }
        [ViewData]
        public string NTitle { get; set; }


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
              var NewShelfmarkId = Request.Form["NewShelfmark"].ToString();
              MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == NewShelfmarkId);

              if (MasterList == null)
              {
                Msg = "Shelfmark not found ";
                Pad = "...";
                MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
                return Page();
              }

            }

            try
            {
                MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
                string ns = "";
                string ni = "";
                string nt = "";
                if (Request.Form["Reason"].ToString() != "NEW TITLE ADDED TO MASTER FILE")
                {
                  ns = string.IsNullOrEmpty(Request.Form["NewShelfmark"].ToString()) ? MasterList.Shelfmark : Request.Form["NewShelfmark"].ToString();
                  ni = string.IsNullOrEmpty(Request.Form["NewIssn"].ToString()) ? MasterList.Issn : Request.Form["NewIssn"].ToString();
                  nt = string.IsNullOrEmpty(Request.Form["NewTitle"].ToString()) ? MasterList.Title : Request.Form["NewTitle"].ToString();
                  var titleChange = new TitleChange()
                  {
                    OldShelfmark = MasterList.Shelfmark,
                    OldIssn = MasterList.Issn,
                    OldTitle = MasterList.Title,
                    Dateofchange = DateTime.Now,
                    NewShelfmark = ns,
                    NewIssn = ni,
                    NewTitle = nt,
                    LastIssue = Request.Form["LastIssue"].ToString(),
                    Reason = Request.Form["Reason"].ToString()
                  };
                  await _context.TitleChanges.AddAsync(titleChange);
                }
                else
                { 
                  var titleChange = new TitleChange()
                  {
                    OldShelfmark = "",
                    OldIssn = "",
                    OldTitle = "",
                    Dateofchange = DateTime.Now,
                    NewShelfmark = MasterList.Shelfmark,
                    NewIssn = MasterList.Issn,
                    NewTitle = MasterList.Title,
                    LastIssue = Request.Form["LastIssue"].ToString(),
                    Reason = Request.Form["Reason"].ToString()
                  };
                  await _context.TitleChanges.AddAsync(titleChange);
                }
                
         
                await _context.SaveChangesAsync();


            }
            catch (Exception ex)
            {
                ex.InnerException.ToString();
            }
      
            return Redirect("./Search/"); 
        }

		    public  async Task<IActionResult> OnPostFindDetails()
		    {
          
          if (!Regex.IsMatch(Request.Form["NewShelfmark"], @"^\d{4}(\.\d{6})"))
			    {
				    Msg = "Incorrect shelfmark format";
				    Pad = "...";
            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
            return Page();
			    }
          var NewShelfmarkId = Request.Form["NewShelfmark"].ToString();
          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == NewShelfmarkId);
          if (MasterList == null)
          {
            Msg = "Shelfmark not found ";
            Pad = "...";
            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
            return Page();
          }
          NShelfmark = MasterList.Shelfmark;
          NIssn = MasterList.Issn;
          NTitle = MasterList.Title;
         
          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          return Page();
        }
	}
}
