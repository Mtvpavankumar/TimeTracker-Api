using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace organisation.Models
{
    public class PostData
    {
        public string Type { get; set; }
        public string Note { get; set; }
        public string ImageUrl { get; set; }
        public string OptionList { get; set; }
        public DateTime ExpiresOn { get; set; }
    }
}