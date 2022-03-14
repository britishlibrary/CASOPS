using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Domain2;
using BL.ADS.CASOPS.Data2;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System;
using LINQtoCSV;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    [Authorize(Policy = "AuthorisedGroupsOnly")]
    public class ExportMasterListModel : PageModel
    {
		private readonly CASContext _dbContext;
    private readonly IConfigurationSection _configuration;

    public ExportMasterListModel(CASContext context)
    {
        _dbContext = context;
        //_configuration = configuration;
    }

    public List<ExportFile> ExportFile { get; set; }

    public async Task OnGetAsync()
    {
      ExportFile = await _dbContext.ExportFiles.ToListAsync();
    }

    public async Task OnPostAsync()
    {
      await GenerateMasterList();
      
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
          Type = "masterlist",
          DateExportedRequested = dt
        };

        _dbContext.ExportFiles.Add(newRecord);

        await _dbContext.SaveChangesAsync();
        
      }
      catch(Exception ex)
			{
				_ = ex.Message;
			}
			

    }

    private async Task GenerateMasterList()
    {
      //var blMasterList = _configuration.GetValue<string>("ArchiveFolder");
      var blMasterList = @"C:\CASOPSArchive\Export\blMaster.txt";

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
                       x.Publisher,
                       x.Ddc,
                       x.Sc,
                       x.Lc,
                       Col8 = x.Lban != "L " ? "L" : "",
                       Col9 = x.Lban == "L" ? "Y" : "",
                       x.Freq,
                       x.Cty,
                       x.Rr,
                       x.Cs
                     });


        cc.Write(results, blMasterList, outputFileDescription);

        await UpdateExportFile("Completed");
      }
      catch(Exception e)
			{
        var err = e.Message;
        await UpdateExportFile("Failed");
			}
    }

  }
}
