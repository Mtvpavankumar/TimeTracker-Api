using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace organisation.Models
{
    public class EmployeeDetails
    {
        public int EmpId { get; set; }
        public string MailId { get; set; }
        public string Password { get; set; }
        public string EmpName { get; set; }
        public string PerMailId { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string BloodGroup { get; set; }
        public string MaritalStatus { get; set; }
        public long MobileNumber { get; set; }
        public long AadharNumber { get; set; }
        public string PanNumber { get; set; }
        public DateTime JoiningDate { get; set; }
        public string Designation {  get; set; }
        public string ReportingManage { get; set; }
    }
}