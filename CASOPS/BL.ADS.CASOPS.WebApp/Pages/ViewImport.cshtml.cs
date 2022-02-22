
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Domain2;
using BL.ADS.CASOPS.Data2;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace BL.ADS.CASOPS.WebApp.Pages
{
  [Authorize(Policy = "AuthorisedGroupsOnly")]
  public class ViewImportModel : PageModel
    {

        private readonly CASContext _context;

        public ViewImportModel(CASContext context)
		    {
           _context = context;
        }

        public List<ImportFile> ImportFile { get; set; }

        public async Task OnGetAsync()
        {
          ImportFile = await _context.ImportFiles.ToListAsync();
        }
    }
}
