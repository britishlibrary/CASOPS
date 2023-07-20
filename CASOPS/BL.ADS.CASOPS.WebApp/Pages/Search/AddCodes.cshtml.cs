using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BL.ADS.CASOPS.Data2;
using BL.ADS.CASOPS.Domain2;
using System.Text.RegularExpressions;
using System;
using Serilog;

namespace BL.ADS.CASOPS.WebApp.Pages.Search
{
    public class AddCodesModel : PageModel
    {
        private readonly CASContext _context;

        public AddCodesModel(CASContext context)
        {
            _context = context;
        }
        [ViewData]
        public string DdcMsg { get; set; }
        
        [ViewData]
        public string ScMsg { get; set; }

        [ViewData]
        public string PubMsg { get; set; }

        [BindProperty]
        public MasterList MasterList { get; set; }

        [BindProperty]
        public static string ShelfmarkId { get; set; }
    
        public async Task<IActionResult> OnGetAsync(string id, string Ddc)
        {
            ShelfmarkId = id;
            if (id == null)
            {
                return NotFound();
            }
            try
			      {
                MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == id);
                if (MasterList == null)
                {
                  return NotFound();
                }

                MasterList.Ddc = Ddc;
                string simpleddc = Ddc.Substring(0, 3);

                Codes myCode = await _context.Codes.FirstOrDefaultAsync(m => m.Ddc == simpleddc);
                MasterList.Sc = myCode.Sc;
            }
            catch(Exception e)
			      {
                Log.Error(" error - {0)", e.Message);
            }
                       
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
           
            if (!ModelState.IsValid)
            {
                return Page();
            }
            if (!Regex.IsMatch(Request.Form["Ddc"].ToString(), @"^\d{3}"))
            {
              DdcMsg = "Incorrect Dewey Decimal Code format";
              return Page();
            }
            if (!Regex.IsMatch(Request.Form["Sc"].ToString(), @"^\w+"))
            {
              ScMsg = "Incorrect Subject code format";
              return Page();
            }

            try
            {
                MasterList = await _context.MasterLists.FirstOrDefaultAsync(m => m.Shelfmark == ShelfmarkId);
                MasterList.Shelfmark = ShelfmarkId;
                MasterList.Ddc = Request.Form["Ddc"].ToString();
                MasterList.Sc = Request.Form["Sc"].ToString();
                MasterList.Publisher = Request.Form["Pub"].ToString();
                MasterList.Status = "l";
                MasterList.Ddc = MasterList.Ddc.TrimEnd('.');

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
            catch (Exception ex)
            {
                Log.Error(" error - {0)", ex.Message);
            }

             return Redirect("../NoDdcSearch");
        }

        private bool MasterListExists(string id)
        {
            return _context.MasterLists.Any(e => e.Shelfmark == id);
        }
    }
}
