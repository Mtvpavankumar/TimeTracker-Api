using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace organisation.Models
{
    public class ApplyLeaveData
    {
        public string SendBy { get; set; }
        public string SendTo { get; set; }
        public string LeaveType { get; set; }
        public int NoOfDays { get; set; }
        public string Subject { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }
    }
}