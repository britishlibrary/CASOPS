using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using LINQtoCSV;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Text;

namespace BL.ADS.CASOPS.WebApp.Pages
{
	public class ExportIsTitlesModel : PageModel
    {
        private readonly CASContext _dbContext;

        private readonly IConfiguration _configuration;

        public ExportIsTitlesModel(CASContext context, IConfiguration configuration)
        {
            _dbContext = context;
            _configuration = configuration.GetSection("CASOPSService");
        }

        public IList<ExportFile> ExportFile { get;set; }

        public async Task OnGetAsync()
        {
            ExportFile = await _dbContext.ExportFiles.ToListAsync();
        }

        public async Task OnPostAsync()
        {
          Log.Information("Starting IsTitles Export");

          await GenerateIsTitles();

          ExportFile = await _dbContext.ExportFiles.ToListAsync();
        }


        private async Task UpdateExportFile(string state)
        {
          try
          {
            var dt = DateTime.Now;

            var newRecord = new ExportFile()
            {
              Status = state,
              Type = "istitles",
              DateExportedRequested = dt
            };

            _dbContext.ExportFiles.Add(newRecord);

            await _dbContext.SaveChangesAsync();

          }
          catch (Exception ex)
          {
            Log.Error(ex, ex.Message);
          }
        }
     
        public async Task GenerateIsTitles()
        {
          var isTitles = _configuration.GetValue<string>("isTitles");
          var isTitlesasc = _configuration.GetValue<string>("isTitlesasc");

          CsvContext cc = new CsvContext();
      
          CsvFileDescription outputFileDescription = new CsvFileDescription
          {
            SeparatorChar = '\t', // tab delimited
            FirstLineHasColumnNames = true, // no column names in first record
          };
     

          try
          {

				        var results = _dbContext.MasterLists.Where(s => s.Status == "l").ToList()
										     .Select(x => new
										     {
											     x.Shelfmark,
											     x.Issn,
											     x.Ddc,
                           x.Lc,
                           x.Title
                         });

            using (var file = System.IO.File.CreateText(isTitles))
            {
              foreach (var result in results)
              {
                file.WriteLine(string.Join("", ("\"" + result.Shelfmark + "\",\"" + result.Issn + "\",\"" + 
                   result.Ddc + "\",\"" + result.Lc + "\",\"" + result.Title.Replace("\"", "\"\"") + "\"")));
              }
            }

            cc.Write(results, isTitlesasc, outputFileDescription);

            await UpdateExportFile("Completed");
              }
              catch (Exception e)
              {
                Log.Error(e, e.Message);
                await UpdateExportFile("Failed");
              }
            }
  }
}
