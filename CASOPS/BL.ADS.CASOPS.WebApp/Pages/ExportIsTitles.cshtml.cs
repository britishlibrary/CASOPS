using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using LINQtoCSV;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    public class ExportIsTitlesModel : PageModel
    {
        private readonly BL.ADS.CASOPS.Data2.CASContext _dbContext;

        public ExportIsTitlesModel(BL.ADS.CASOPS.Data2.CASContext context)
        {
            _dbContext = context;
        }

        public IList<ExportFile> ExportFile { get;set; }

        public async Task OnGetAsync()
        {
            ExportFile = await _dbContext.ExportFiles.ToListAsync();
        }

        public async Task OnPostAsync()
        {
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
            _ = ex.Message;
          }
        }

        public async Task GenerateIsTitles()
        {
          //var isTitles = _configuration.GetValue<string>("ArchiveFolder");
          var isTitles = @"C:\CASOPSArchive\Export\IsTitles.txt";

          CsvContext cc = new CsvContext();

          CsvFileDescription outputFileDescription = new CsvFileDescription
          {
            SeparatorChar = ',', // tab delimited
            FirstLineHasColumnNames = true, // no column names in first record
          };

          try
          {
            var results = _dbContext.MasterLists.Where(s => s.Status == "l").ToList()
                         .Select(x => new
                         {
                           x.Shelfmark,
                           x.Issn,
                           x.Title,
                           x.Ddc,
                           x.Sc,
                           x.Lc
                          });


            cc.Write(results, isTitles, outputFileDescription);

            await UpdateExportFile("Completed");
          }
          catch (Exception e)
          {
            var err = e.Message;
            await UpdateExportFile("Failed");
          }
        }
  }
}
