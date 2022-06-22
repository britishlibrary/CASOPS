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

        public async Task<IActionResult> OnPostProduceFileAsync()
        {
      
          DateTime dtStart = DateTime.MinValue;
          DateTime dtEnd = DateTime.MinValue;
          bool parsedSDate = DateTime.TryParse(Request.Form["StartDate"].ToString(), out dtStart);
          bool parsedEDate = DateTime.TryParse(Request.Form["EndDate"].ToString(), out dtEnd);
          if (!parsedSDate | !parsedEDate)
          {
            DateMsg = "Please select a date.";
            return Page();
          }
                
          var results = await _context.TitleChanges.Where(x => x.Dateofchange >= dtStart & x.Dateofchange <= dtEnd)
                                             .ToListAsync();
          GenerateChangeFile(results);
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

        private  void  GenerateChangeFile(List<TitleChange> results)
        {

          using (StreamWriter w = new StreamWriter(@"C:\CASOPSArchive\Export\Change.txt"))
          
          foreach (var result in results)
          {
            Write(result,w);
          }
        }

        private  void Write(TitleChange tc, TextWriter w)
		    {
           
            w.WriteLine("  ");
            w.WriteLine($"     Previous ISSN:{tc.OldIssn}");
            w.WriteLine($"          New ISSN:{tc.NewIssn}");
            w.WriteLine($"Previous Shelfmark:{tc.OldShelfmark}");
            w.WriteLine($"     New Shelfmark:{tc.NewShelfmark}");
            w.WriteLine("  ");
            w.WriteLine($"    Previous Title:");
            w.WriteLine($"{tc.OldTitle}");
            w.WriteLine("  ");
            w.WriteLine($"         New Title:");
            w.WriteLine($"{tc.NewTitle}");
            w.WriteLine("  ");
            w.WriteLine($"Last Issue Received:{tc.LastIssue}");
            w.WriteLine("  ");
            w.WriteLine($"  Reason for change:");
            w.WriteLine($"{tc.Reason}");
            w.WriteLine("-------------------------------");
        }
    }
}
