using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using System.Text.RegularExpressions;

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
                 
			      if (!Regex.IsMatch(Request.Form["Issn"].ToString().Trim(), @"^\w{4}\-"))
			      {
				      IssnMsg = "Incorrect Issn format";
              isfalse = true;
              //return Page();
			      }
			    
            //if (!Regex.IsMatch(Request.Form["Publisher"].ToString().Trim(), @"^\w+"))
			      //{
				     // PubMsg = "Incorrect Publisher format";
				     
			      //}
      			
			      //if (!Regex.IsMatch(Request.Form["Copies"].ToString().Trim(), @"^\d{1,3}\b"))
			      //{
				     // CopiesMsg = "Incorrect Copies format";
         //     isfalse = true;
        
			      //}
    
			      //if (!Regex.IsMatch(Request.Form["Freq"].ToString().Trim(), @"^\w\b"))
			      //{
				     // FreqMsg = "Incorrect Freq format";
         //     isfalse = true;
        
			      //}

         //   if (!Regex.IsMatch(Request.Form["Cty"].ToString().Trim(), @"^\d{1,3}\b"))
         //   {
         //     CtyMsg = "Incorrect Cty format";
         //     isfalse = true;
        
         //   }
			    
			          //if (!Regex.IsMatch(Request.Form["Status"].ToString(), @"^\d{1}\b"))
			          //{
			          //	//StatusMsg = "Incorrect Status format";
			          //	return Page();
			          //}
             if(isfalse)
			       {
                return Page();
             }
			      try
            {
              
              MasterList.Issn = Request.Form["Issn"].ToString();
              //MasterList.Publisher = Request.Form["Publisher"].ToString().Trim();
              MasterList.Copies = Convert.ToByte(Request.Form["Copies"].ToString().Trim());
              MasterList.Freq = Request.Form["Freq"].ToString().Trim();
              MasterList.Cty = Request.Form["Cty"].ToString().Trim();
              MasterList.Ddc = Request.Form["Ddc"].ToString().Trim();
              MasterList.Sc = Request.Form["Sc"].ToString().Trim();
              _context.Update(MasterList);
              await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MasterListExists(MasterList.Shelfmark))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Redirect("./USearch/?Id="+ MasterList.Shelfmark);
        }

        private bool MasterListExists(string id)
        {
            return _context.MasterLists.Any(e => e.Shelfmark == id);
        }
    }
}
