using System;
using System.Collections.Generic;

#nullable disable

namespace BL.ADS.CASOPS.WebApp.Models
{
    public partial class ImportFile
    {
        public int Id { get; set; }
        public DateTime? ImportDate { get; set; }
        public string Status { get; set; }
        public string TotalNumberOfTitles { get; set; }
        public string NumberOfNewTitles { get; set; }
        public string NumberOfDeletedTitles { get; set; }
        public string ErrorMsg { get; set; }
    }
}
