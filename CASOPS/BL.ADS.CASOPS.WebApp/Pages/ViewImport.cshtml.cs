
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Domain2;
using BL.ADS.CASOPS.Data2;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BL.ADS.CASOPS.WebApp.Pages
{
    public class ViewImportModel : PageModel
    {

        private readonly CASContext _context;

        public ViewImportModel(CASContext context)
		    {
           _context = context;
        }

        public ImportFile ImportFile { get; set; }

        public async Task OnGetAsync()
        {
          int idx = await _context.ImportFiles.MaxAsync(i => i.Id);

          ImportFile = await _context.ImportFiles.FirstOrDefaultAsync(i => i.Id == idx);
        }
  }
}
