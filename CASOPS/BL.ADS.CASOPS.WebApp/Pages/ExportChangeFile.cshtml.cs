using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    public class ExportChangeFileModel : PageModel
    {
        private readonly CASContext _context;
        private readonly IConfiguration _configuration;

        public ExportChangeFileModel(CASContext context, IConfiguration configuration)
        {
          _context = context;
          _configuration = configuration.GetSection("CASOPSService");
        }

        [ViewData]
        public string OkMsg { get; set; }

        [ViewData]
        public string DateMsg { get; set; }

        [BindProperty]
        public TitleChange TitleChange { get; set; }

        public void OnGet()
        {
          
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

          var results = await _context.TitleChanges.Where(x => x.Dateofchange >= dtStart & x.Dateofchange <= dtEnd.AddDays(1))
                                             .ToListAsync();
          GenerateChangeFile(results);

          OkMsg = "Export was successful";

          return Page();
        }
        private void GenerateChangeFile(List<TitleChange> results)
        {
        
            using (StreamWriter w = new StreamWriter(_configuration.GetValue<string>("Change")))

            foreach (var result in results)
            {
					    Write(result, w);
            }
        }

        private static void Write(TitleChange tc, TextWriter w)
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
