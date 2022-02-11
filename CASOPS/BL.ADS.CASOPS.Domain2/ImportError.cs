using System;
using System.Collections.Generic;

#nullable disable

namespace BL.ADS.CASOPS.Domain2
{
    public partial class ImportError
    {
        public int Id { get; set; }
        public int? ImportFilesId { get; set; }
        public string Description { get; set; }
    }
}
