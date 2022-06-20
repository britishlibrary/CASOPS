using System;
using System.Text.RegularExpressions;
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
        [ViewData]
        public string Msg { get; set; }
        [ViewData]
        public string Pad { get; set; }

        public ChangeTitleModel(CASContext context)
        {
          _context = context;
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

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m=>m.Shelfmark == id);
       
          return Page();
        }

        public async Task<IActionResult> OnPostProduceFileAsync()
        {

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          return Page();
        }

        public async Task<IActionResult> OnPostAddChangeAsync()
        {
        if (Regex.IsMatch(Request.Form["NewShelfmark"], @"^\d{4}(\.\d{6})"))
        {
          if (await _context.MasterLists.AnyAsync(m => m.Shelfmark == Request.Form["NewShelfmark"].ToString()))
          {
            Msg = "Shelfmark must be unique.";
            Pad ="...";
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
          return Page();
        }
          return Page();
        }

        public async Task<IActionResult> OnPostViewHistoryAsync()
        {

          MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
          
          return Page();
        }
  }
}
