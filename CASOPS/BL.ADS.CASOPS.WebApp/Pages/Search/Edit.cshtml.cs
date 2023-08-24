using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using System.Text.RegularExpressions;
using Serilog;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
	public class EditModel : PageModel
    {
        private readonly CASContext _context;

        public EditModel(CASContext context)
        {
            _context = context;
        }
        [ViewData]
        public string IssnMsg { get; set; }
        [ViewData]
        public string CtyMsg { get; set; }
        [ViewData]
        public string FreqMsg { get; set; }
        [ViewData]
        public string PubMsg { get; set; }
        [ViewData]
        public string CopiesMsg { get; set; }
        [ViewData]
        public string StatusMsg { get; set; }


        [BindProperty]
        public static string ShelfmarkId { get; set; }

        [BindProperty]
        public MasterList MasterList { get; set; }

         
        public async Task<IActionResult> OnGetAsync(string id)
        {
            ShelfmarkId = id;
            

            if (id == null)
            {
                return NotFound();
            }

            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == id);

            if (MasterList == null)
            {
                return NotFound();
            }
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            bool isfalse = false;
            MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);

            if (!ModelState.IsValid)
            {
                return Page();
            }
          
            if (!string.IsNullOrWhiteSpace(Request.Form["Issn"].ToString()) & !Regex.IsMatch(Request.Form["Issn"].ToString().Trim(), @"^\w{4}\-"))
			      {
				      IssnMsg = "Incorrect Issn format";
              isfalse = true;
   		      }
      
            if (!string.IsNullOrWhiteSpace(Request.Form["Frequency"].ToString()) & !Regex.IsMatch(Request.Form["Frequency"].ToString().Trim(), @"^[a-zA-Z]$"))
			      {
				       FreqMsg = "Incorrect Frequency format";
				       isfalse = true;
			      }
           
            int _copies = 0;

            if (!Regex.IsMatch(Request.Form["Copies"].ToString().Trim(), @"^\d{1,3}\b"))
            {
              _copies = 1;
            }
			      else 
            {
              _copies = Convert.ToByte(Request.Form["Copies"].ToString().Trim());
            }
            			
			      if (isfalse)
			      {
              return Page();
            }

			      try
            {
              MasterList.Issn = Request.Form["Issn"].ToString();
              MasterList.Publisher = Request.Form["Pub"].ToString().Trim();
              MasterList.Copies = (byte)_copies;
              MasterList.Freq = Request.Form["Frequency"].ToString().ToUpper();
              MasterList.Cty = Request.Form["Cty"].ToString().Trim();
              MasterList.Ddc = Request.Form["Ddc"].ToString().Trim();
              MasterList.Sc = Request.Form["Sc"].ToString().Trim();
              MasterList.Status = Request.Form["Status"].ToString().Trim();

              _context.Update(MasterList);

              await _context.SaveChangesAsync();

              return Redirect("./USearch/?Id=" + MasterList.Shelfmark);
            }
            catch (Exception ex)
            {
                if (!MasterListExists(MasterList.Shelfmark))
                {
                    return NotFound();
                }
                else
                {
                    Log.Error("Error in Edit - {0}", ex.Message);
                    return Page();
                }
            }
        }

        private bool MasterListExists(string id)
        {
            return _context.MasterLists.Any(e => e.Shelfmark == id);
        }
    }
}
