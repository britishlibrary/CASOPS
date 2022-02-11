using System;
using System.Collections.Generic;

#nullable disable

namespace BL.ADS.CASOPS.Domain2
{
    public partial class MasterList
    {
        public string Shelfmark { get; set; }
        public string Issn { get; set; }
        public string Title { get; set; }
        public string Publisher { get; set; }
        public string Status { get; set; }
        public DateTime? Added { get; set; }
        public DateTime? Removed { get; set; }
        public string Ddc { get; set; }
        public string Sc { get; set; }
        public string Lc { get; set; }
        public string Clax { get; set; }
        public string Copy { get; set; }
        public byte? Copies { get; set; }
        public string Lban { get; set; }
        public string Adonis { get; set; }
        public string Freq { get; set; }
        public string Cty { get; set; }
        public string Rr { get; set; }
        public string Cs { get; set; }
    }
}
