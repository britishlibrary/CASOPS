using System;
using System.Collections.Generic;

#nullable disable

namespace BL.ADS.CASOPS.Domain2
{
    public partial class TitleChange
    {
        public long Id { get; set; }
        public string OldShelfmark { get; set; }
        public string OldIssn { get; set; }
        public string NewShelfmark { get; set; }
        public string NewIssn { get; set; }
        public string OldTitle { get; set; }
        public string NewTitle { get; set; }
        public string Reason { get; set; }
        public string LastIssue { get; set; }
        public DateTime Dateofchange { get; set; }
    }
}
