using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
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
            if (!ModelState.IsValid)
            {
                return Page();
            }
            //if (!Regex.IsMatch(Request.Form["Issn"].ToString(), @"^\d{4}\-\d{4}\b") & (Request.Form["Issn"].ToString()!=null))
            //{
            //  //IssnMsg = "Incorrect Dewey decimal code format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Publisher"].ToString(), @"^\w+"))
            //{
            //  //PubMsg = "Incorrect Publisher format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Ddc"].ToString(), @"^\d{3}(\.)"))
            //{
            //  //DdcMsg = "Incorrect Dewey decimal code format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Sc"].ToString(), @"^\w+"))
            //{
            //  //ScMsg = "Incorrect Subject code format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Copies"].ToString(), @"^\d{1,3}\b"))
            //{
            //  //CopyMsg = "Incorrect Copies format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Freq"].ToString(), @"^\w+"))
            //{
            //  //FreqMsg = "Incorrect Freq format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Cty"].ToString(), @"^\d{1,3}\b"))
            //{
            //  //CtyMsg = "Incorrect Cty format";
            //  return Page();
            //}
            //if (!Regex.IsMatch(Request.Form["Status"].ToString(), @"^\d{1}\b"))
            //{
            //  //StatusMsg = "Incorrect Status format";
            //  return Page();
            //}
            _context.Attach(MasterList).State = EntityState.Modified;
           
            try
            {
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
