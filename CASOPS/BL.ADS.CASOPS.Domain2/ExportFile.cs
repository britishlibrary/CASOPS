using System;
using System.Collections.Generic;

#nullable disable

namespace BL.ADS.CASOPS.Domain2
{
    public partial class ExportFile
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public DateTime? DateExportedRequested { get; set; }
        public string Status { get; set; }
    }
}
