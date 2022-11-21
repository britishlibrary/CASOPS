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
using System.IO;
using Serilog;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    [Authorize(Policy = "AuthorisedGroupsOnly")]
    public class ExportMasterListModel : PageModel
    {
		private readonly CASContext _dbContext;
    private readonly IConfiguration _configuration;

    public ExportMasterListModel(CASContext context, IConfiguration configuration)
    {
        _dbContext = context;
        _configuration = configuration.GetSection("CASOPSService");
    }

    public List<ExportFile> ExportFile { get; set; }

    public async Task OnGetAsync()
    {
      ExportFile = await _dbContext.ExportFiles.ToListAsync();
    }

    public async Task OnPostAsync()
    {
      Log.Information("Starting MasterList Export");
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
        Log.Error(ex, ex.Message);
    
			}
	  }

    private async Task GenerateMasterList()
    {
      var blMasterList = _configuration.GetValue<string>("blMasterList");
     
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
        using (var file = System.IO.File.CreateText(blMasterList))
        {
          foreach (var result in results)
          {
            file.WriteLine(string.Join("", ("\"" + result.Shelfmark + "\",\"" + result.Issn + "\",\"" + result.Title + "\",\""
            + "\",\"" + result.Publisher + "\",\"" + result.Ddc + "\",\"" + result.Sc + "\",\"" + result.Lc + "\""
            + "\",\"" + result.Col8 + "\",\""
            + "\",\"" + result.Col9 + "\",\""
            + "\",\"" + result.Freq + "\",\""
            + "\",\"" + result.Cty + "\",\""
            + "\",\"" + result.Rr + "\",\""
            + "\",\"" + result.Cs + "\",\"")));
          }

        }

        GenerateHDRFile();

        await UpdateExportFile("Completed");
      }
      catch(Exception e)
			{
        Log.Error(e, e.Message);
        await UpdateExportFile("Failed");
			}
    }
    private void  GenerateHDRFile()
    {
      var date = DateTime.Now;
      string[] lines = {
        "Date:                 " + date,
        "",
        "Filename:             BLMASTER.ZIP",
        "",
        "Containing:           BLMASTER.TXT",
        "                      BLMASTER.HDR",
        "",
        "Description:          Current list of ETOC flagged titles",
        "",
        "If you have any problems with these files in this transmission then please",
        "contact +44 1937 546127 or +44 1937 546464"
       };
      using StreamWriter file = new(_configuration.GetValue<string>("blMasterhdr"));

      foreach (string line in lines)
      {
        file.WriteLine(line);
      }
    }

  }
}
