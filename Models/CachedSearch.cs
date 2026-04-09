using System;

namespace gastrackerapp.Models
{
    public class CachedSearch
    {
        public int Id { get; set; }
        public string ZipCode { get; set; }
        public DateTime LastUpdated { get; set; }
        public string RawJsonData { get; set; }
    }
}
