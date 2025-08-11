using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace organisation.Models
{
    public class Leaves
    {
        public string MailId { get; set; }
        public int Comp_offs { get; set; }
        public int Marriage { get; set; }
        public int Paternity { get; set;}
        public int Previllage { get; set; }
        public int Sick { get; set; }

        public string Unpaid { get; set; }
        public string WOH { get; set; }
    }
}