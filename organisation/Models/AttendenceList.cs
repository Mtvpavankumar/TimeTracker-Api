using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace organisation.Models
{
    public class AttendenceList
    {
    
        public string EmpName { get; set; }
        public int EmpId { get; set; }
        public string Attendence_Date { get; set; }
        public TimeSpan Attendence_InTime { get; set; }
        public TimeSpan Attendence_OutTime { get; set; }
        public string Gross_Hours { get; set; }
        public string Effective_Hours { get; set; }
        public string Status { get; set; }
        public string PunchRecords { get; set; }
    }
}