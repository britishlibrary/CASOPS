using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using Serilog;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class DdcSearchModel : PageModel
    {
        private readonly BL.ADS.CASOPS.Data2.CASContext _context;

        public DdcSearchModel(BL.ADS.CASOPS.Data2.CASContext context)
        {
            _context = context;
        }

        public IList<MasterList> MasterList { get;set; }

        public async Task OnGetAsync()
        {
            
			      try 
            {
                MasterList = await _context.MasterLists.Where(x => x.Ddc == null || x.Ddc == "")
                                                         .Where(s => s.Status == "l")
                                                         .OrderBy(n => n.Shelfmark)
                                                         .ToListAsync();
            }
            catch (Exception ex)
            {
                Log.Error("Error in NoDdcSearch - {0}", ex.Message);
            }
        }
    }
}
