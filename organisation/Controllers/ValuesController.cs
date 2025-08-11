using organisation.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Remoting.Lifetime;
using System.Web.Http;
using System.Web.UI.WebControls;

namespace organisation.Controllers
{
    [RoutePrefix("api/values")]
    public class ValuesController : ApiController
    {
        string s = ConfigurationManager.ConnectionStrings["Conn"].ToString();

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(LoginModel db)
        {
            string msg = "";
            try
            {
                string role = "";
                int empId = 0;
                string team = "";
                string allteams = "";

                using (SqlConnection cn = new SqlConnection(s))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("sp_login", cn);
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.Parameters.AddWithValue("@mail", db.MailId);
                    cm.Parameters.AddWithValue("@pwd", db.Password);
                    using (SqlDataReader reader = cm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            role = reader["Designation"].ToString();
                            empId = Convert.ToInt32(reader["EmpId"]);
                            team = reader["Team"].ToString();
                        }
                        else
                        {
                            return Ok(new { Role = (string)null, EmpId = (int?)null, Team = (string)null, AllTeams = (string)null, Flag = false, Message = "Incorrect Mail ID / Password" });
                        }
                        if (team == "All" && reader.NextResult() && reader.Read())
                        {
                            allteams = reader["AllTeams"].ToString();
                        }
                    }
                }
                return Ok(new { Role = role, EmpId = empId, Team=team, AllTeams= allteams, Flag = true, Message = "Login Successful" });
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
            return Ok(new { Role = (string)null, EmpId = (int?)null, Team = (string)null, AllTeams = (string)null, Flag = false, Message = "Incorrect Mail ID / Password" });
        }

        [HttpPost]
        [Route("getdetails")]
        public IHttpActionResult GetEmployeeDetails(GetDetailsByMailId Model)
        {
            if (Model.MailId == "")
                return Ok(new { Message = "Details Not Found" });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_getDetails", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@mailId", Model.MailId ?? (object)DBNull.Value);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Message = "Found No Details" });
                        }

                        EmployeeDetails emp = new EmployeeDetails();
                        DataTable dt = ds.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            emp = new EmployeeDetails
                            {
                                EmpId = Convert.ToInt32(row["EmpId"]),
                                MailId = (string)row["MailId"],
                                Password = (string)row["Password"],
                                EmpName = (string)row["EmpName"],
                                PerMailId = (string)row["PerMailId"],
                                Gender = (string)row["Gender"],
                                DateOfBirth = Convert.ToDateTime(row["DateOfbirth"]),
                                BloodGroup = (string)row["BloodGroup"],
                                MaritalStatus = (string)row["MaritalStatus"],
                                MobileNumber = (long)row["MobileNumber"],
                                AadharNumber = (long)row["AadharNumber"],
                                PanNumber = (string)row["PanNumber"],
                                JoiningDate = Convert.ToDateTime(row["JoiningDate"]),
                                Designation = (string)row["Designation"],
                                ReportingManage = (string)row["ReportingManager"],
                            };
                        }
                        return Ok(new { Data = emp, Message = "Ok" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Ok(new { Data = (string)null, Message = ex.Message });
            }
            finally
            { }
        }

        [HttpPost]
        [Route("postorpoll")]
        public IHttpActionResult PostAPostOrPoll(PostData Model)
        {
            try
            {
                if (Model == null)
                    return Ok(new { Data = (string)null, Message = "Inbox is empty" });
                using (SqlConnection cn = new SqlConnection(s))
                {
                    if (Model.Type == "Post")
                    {
                        using (SqlCommand cm = new SqlCommand("sp_insertpost", cn))
                        {
                            cm.CommandType = CommandType.StoredProcedure;
                            cm.Parameters.AddWithValue("@type", Model.Type);
                            cm.Parameters.AddWithValue("@note", Model.Note);
                            cm.Parameters.AddWithValue("@url", Model.ImageUrl);
                            cm.ExecuteNonQuery();
                            cm.Dispose();
                        }
                    }
                    else if (Model.Type == "Poll")
                    {
                        using (SqlCommand cm = new SqlCommand("sp_insertpoll", cn))
                        {
                            cm.CommandType = CommandType.StoredProcedure;
                            cm.Parameters.AddWithValue("@type", Model.Type);
                            cm.Parameters.AddWithValue("@note", Model.Note);
                            cm.Parameters.AddWithValue("@option", Model.OptionList);
                            cm.Parameters.AddWithValue("@expiry", Model.ExpiresOn);
                            cm.ExecuteNonQuery();
                            cm.Dispose();
                        }
                    }
                }
                return Ok(new { Message = "Successfully Posted" });
            }
            catch (Exception ex)
            {
                return Ok(new { Message = ex.Message });
            }
        }

        [HttpGet]
        [Route("gethomedata")]
        public IHttpActionResult GetLeavesAnnivarsayAndJoinees()
        {
            try
            {
                SqlConnection cn = new SqlConnection(s);
                SqlCommand cm = new SqlCommand("sp_getbirthdayannivarsaryandjoineelist", cn);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0 && ds.Tables[1].Rows.Count == 0 && ds.Tables[2].Rows.Count == 0)
                {
                    return Ok(new { Birthday = (object)null, Anniversary = (object)null, Joinees = (object)null, Message = "Details Not Found" });
                }

                List<EmployeeDetails> Birthday = new List<EmployeeDetails>();
                DataTable dt1 = ds.Tables[0];

                foreach (DataRow row in dt1.Rows)
                {
                    Birthday.Add(new EmployeeDetails
                    {
                        EmpId = Convert.ToInt32(row["EmpId"]),
                        MailId = (string)row["MailId"],
                        Password = (string)row["Password"],
                        EmpName = (string)row["EmpName"],
                        PerMailId = (string)row["PerMailId"],
                        Gender = (string)row["Gender"],
                        DateOfBirth = Convert.ToDateTime(row["DateOfbirth"]),
                        BloodGroup = (string)row["BloodGroup"],
                        MaritalStatus = (string)row["MaritalStatus"],
                        MobileNumber = (long)row["MobileNumber"],
                        AadharNumber = (long)row["AadharNumber"],
                        PanNumber = (string)row["PanNumber"],
                        JoiningDate = Convert.ToDateTime(row["JoiningDate"]),
                        Designation = (string)row["Designation"],
                        ReportingManage = (string)row["ReportingManager"],
                    });

                }

                List<EmployeeDetails> Anniversary = new List<EmployeeDetails>();
                DataTable dt2 = ds.Tables[1];
                
                foreach (DataRow row in dt2.Rows)
                {
                    Anniversary.Add(new EmployeeDetails
                    {
                        EmpId = Convert.ToInt32(row["EmpId"]),
                        MailId = (string)row["MailId"],
                        Password = (string)row["Password"],
                        EmpName = (string)row["EmpName"],
                        PerMailId = (string)row["PerMailId"],
                        Gender = (string)row["Gender"],
                        DateOfBirth = Convert.ToDateTime(row["DateOfbirth"]),
                        BloodGroup = (string)row["BloodGroup"],
                        MaritalStatus = (string)row["MaritalStatus"],
                        MobileNumber = (long)row["MobileNumber"],
                        AadharNumber = (long)row["AadharNumber"],
                        PanNumber = (string)row["PanNumber"],
                        JoiningDate = Convert.ToDateTime(row["JoiningDate"]),
                        Designation = (string)row["Designation"],
                        ReportingManage = (string)row["ReportingManager"],
                    });

                }


                List<EmployeeDetails> Joinees = new List<EmployeeDetails>();
                DataTable dt3 = ds.Tables[2];

                foreach (DataRow row in dt3.Rows)
                {
                    Joinees.Add(new EmployeeDetails
                    {
                        EmpId = Convert.ToInt32(row["EmpId"]),
                        MailId = (string)row["MailId"],
                        Password = (string)row["Password"],
                        EmpName = (string)row["EmpName"],
                        PerMailId = (string)row["PerMailId"],
                        Gender = (string)row["Gender"],
                        DateOfBirth = Convert.ToDateTime(row["DateOfbirth"]),
                        BloodGroup = (string)row["BloodGroup"],
                        MaritalStatus = (string)row["MaritalStatus"],
                        MobileNumber = (long)row["MobileNumber"],
                        AadharNumber = (long)row["AadharNumber"],
                        PanNumber = (string)row["PanNumber"],
                        JoiningDate = Convert.ToDateTime(row["JoiningDate"]),
                        Designation = (string)row["Designation"],
                        ReportingManage = (string)row["ReportingManager"],
                    });

                }

                return Ok(new { Birthday = Birthday, Anniversary = Anniversary, Joinees = Joinees, Message = "Success" });


            }
            catch (Exception ex)
            {
                return Ok( new { Birthday = (object)null, Anniversary = (object)null, Joinees = (object)null, Error = ex.Message });
            }
        }

        [HttpPost]
        [Route("totalleaves")]
        public IHttpActionResult GetLeavesDetails(GetDetailsByMailId Model)
        {
            try
            {
                SqlConnection cn = new SqlConnection(s);
                cn.Open();
                SqlCommand cm = new SqlCommand("SELECT * FROM totalLeave WHERE MailId = @mailId", cn);
                cm.Parameters.AddWithValue("@mailId", Model.MailId);
                SqlDataAdapter da = new SqlDataAdapter(cm);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    return Ok(new { Leaves = (object)null, Message = "Details Not Found" });
                }

                Leaves data = new Leaves();
                DataTable dt = ds.Tables[0];

                foreach (DataRow row in dt.Rows)
                {
                    data = new Leaves
                    {
                        MailId = (string)row["MailId"],
                        Comp_offs = (int)row["Comp_offs"],
                        Marriage = (int)row["Marriage"],
                        Paternity = (int)row["Paternity"],
                        Previllage = (int)row["Previllage"],
                        Sick = (int)row["Sick"],
                        Unpaid = (string)row["Unpaid"],
                        WOH = (string)row["WOH"]
                    };
                }
                return Ok(new { Leaves = data, Message = "Ok" });
            }
            catch (Exception ex)
            {
                return Ok(new {Leaves = string.Empty, Message = ex.Message});
            }

        }

        [HttpGet]
        [Route("getnameandmailid")]
        public IHttpActionResult GetNameAndMailId()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("select EmpName,MailId from employeeDetails", cn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Leaves = (object)null, Message = "Data Not Found" });
                        }

                        DataTable dt = ds.Tables[0];
                        List<EmployeeDetails> emplist = new List<EmployeeDetails>();

                        foreach (DataRow row in dt.Rows)
                        {
                            emplist.Add(new EmployeeDetails
                            {
                                EmpName = (string)row["EmpName"],
                                MailId = (string)row["MailId"]
                            });
                        }
                        return Ok(new { Data = emplist, Message = "Ok" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Ok(new { Data = (string)null, Message = ex.Message });
            }
            finally
            { }
        }

        [HttpPost]
        [Route("applyleave")]
        public IHttpActionResult ApplyLeave(ApplyLeaveData data)
        {
            if (data == null)
                return Ok(new { Message = "Invalid leave request data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_applyleave", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@sendby", data.SendBy ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@sendto", data.SendTo ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@leavetype", data.LeaveType ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@noofdays", data.NoOfDays);
                        cm.Parameters.AddWithValue("@subject", data.Subject ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@note", data.Note ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@status", data.Status ?? (object)DBNull.Value);
                        cn.Open();
                        cm.ExecuteNonQuery();
                    }
                }
                return Ok(new { Message = "Request sent" });
            }
            catch (Exception ex)
            {
                return Ok(new { Message = ex.Message });
            }
            finally
            { }
        }

        [HttpPost]
        [Route("getmail")]

        public IHttpActionResult GetMails(MailRequest Model)
        {

            if (Model.MailId == "")
                return Ok(new { Data = (string)null, Message = "Inbox is empty" });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_getMails", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@mailid", Model.MailId ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@type", Model.Type ?? (object)DBNull.Value);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Data = (string)null, Message = "Inbox Is Null" });
                        }

                        List<ApplyLeaveData> data = new List<ApplyLeaveData>();
                        DataTable dt = ds.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            data.Add(new ApplyLeaveData
                            {
                                SendBy = row["SendBy"].ToString(),
                                SendTo = row["SendTo"].ToString(),
                                NoOfDays = Convert.ToInt32(row["NoOfDays"]),
                                Subject = row["Subject"].ToString(),
                                Note = row["Note"].ToString(),
                                Status = row["Status"].ToString()
                            });
                        }
                        return Ok(new { Data = data, Message = "Ok" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Ok(new { Data = (string)null, Message = ex.Message });
            }
            finally
            { }
        }
        [HttpPost]
        [Route("leaveresponse")]

        public IHttpActionResult LeaveResponse(LeaveResponse Model)
        {
            if (Model == null)
                return Ok(new { Message = "Invalid leave request data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_leaveResponse", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@mail", Model.Mail ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@subject", Model.Subject ?? (object)DBNull.Value);
                        cm.Parameters.AddWithValue("@status", Model.Status ?? (object)DBNull.Value);
                        cn.Open();
                        cm.ExecuteNonQuery();
                    }
                }
                return Ok(new { Message = "Request sent" });
            }
            catch (Exception ex)
            {
                return Ok(new { Message = ex.Message });
            }
            finally
            { }
        }

        [HttpPost]
        [Route("attendencelist")]
        public IHttpActionResult AttendenceList(GetByEmpId Model)
        {
            if (Model == null)
                return Ok(new { Message = "Invalid leave request data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_getAttendenceLogs", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@empid", Model.EmpId);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Data = (string)null, Message = "Inbox Is Null" });
                        }

                        List<AttendenceList> data = new List<AttendenceList>();
                        DataTable dt = ds.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            data.Add(new AttendenceList
                            {
                                EmpName = "",
                                EmpId = Convert.ToInt32(row["EmpId"]),
                                Attendence_Date = Convert.ToDateTime(row["Attendence_Date"]).ToString("yyyy/MM/dd"),
                                Attendence_InTime = row["Attendence_InTime"] != DBNull.Value ? TimeSpan.Parse(row["Attendence_InTime"].ToString()) : TimeSpan.Zero,
                                Attendence_OutTime = row["Attendence_OutTime"] != DBNull.Value ? TimeSpan.Parse(row["Attendence_OutTime"].ToString()) : TimeSpan.Zero,
                                Gross_Hours = row["Gross_Hours"].ToString(),
                                Effective_Hours = row["Effective_Hours"].ToString(),
                                Status = row["Status"].ToString(),
                                PunchRecords = row["PunchRecords"].ToString()
                            });
                        }
                        return Ok(new { Data = data, Message = "Ok attendencelist" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Ok(new { Message = ex.Message });
            }
            finally
            { }
        }

        [HttpPost]
        [Route("gettodaylog")]
        public IHttpActionResult GetTodayLog(GetByEmpId Model)
        {

            if (Model == null)
                return Ok(new { Message = "Invalid leave request data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using(SqlCommand cm = new SqlCommand("sp_todaylog", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@empId", Model.EmpId);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Data = (string)null, Message = "No Entries Found For Today." });
                        }

                        List<AttendenceList> data = new List<AttendenceList>();

                        DataTable dt = ds.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            data.Add(new AttendenceList
                            {
                                EmpName = "",
                                EmpId = Convert.ToInt32(row["EmpId"]),
                                Attendence_Date = Convert.ToDateTime(row["Attendence_Date"]).ToString("yyyy/MM/dd"),
                                Attendence_InTime = row["Attendence_InTime"] != DBNull.Value ? TimeSpan.Parse(row["Attendence_InTime"].ToString()) : TimeSpan.Zero,
                                Attendence_OutTime = row["Attendence_OutTime"] != DBNull.Value ? TimeSpan.Parse(row["Attendence_OutTime"].ToString()) : TimeSpan.Zero,
                                Gross_Hours = row["Gross_Hours"].ToString(),
                                Effective_Hours = row["Effective_Hours"].ToString(),
                                Status = row["Status"].ToString(),
                                PunchRecords = row["PunchRecords"].ToString()
                            });
                        }

                        return Ok(new { Data = data, Message = "Ok gettodaylog" });
                    }

                }
            }
            catch (Exception ex)
            {
                return Ok(new {Data = string.Empty, Meassage= ex.Message});
            }
        }

        [HttpPost]
        [Route("managerattendencelist")]
        public IHttpActionResult ManagerHolidayList(GetByDateAndTeam Model)
        {
            if (Model == null)
                return Ok(new { Message = "Invalid leave request data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_getAllAttendenceRecords", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@team", Model.Team);
                        cm.Parameters.AddWithValue("@startdate", Model.StartDate);
                        cm.Parameters.AddWithValue("enddate", Model.EndDate);
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Data = (string)null, Message = "No Entries Found For Today." });
                        }

                        List<AttendenceList> data = new List<AttendenceList>();

                        DataTable dt = ds.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            data.Add(new AttendenceList
                            {
                                EmpName = row["EmpName"].ToString(),
                                EmpId = Convert.ToInt32(row["EmpId"]),
                                Attendence_Date = Convert.ToDateTime(row["Attendence_Date"]).ToString("yyyy/MM/dd"),
                                Attendence_InTime = row["Attendence_InTime"] != DBNull.Value ? TimeSpan.Parse(row["Attendence_InTime"].ToString()) : TimeSpan.Zero,
                                Attendence_OutTime = row["Attendence_OutTime"] != DBNull.Value ? TimeSpan.Parse(row["Attendence_OutTime"].ToString()) : TimeSpan.Zero,
                                Gross_Hours = row["Gross_Hours"].ToString(),
                                Effective_Hours = row["Effective_Hours"].ToString(),
                                Status = row["Status"].ToString(),
                                PunchRecords = row["PunchRecords"].ToString()
                            });
                        }

                        return Ok(new { Data = data, Message = "Ok gettodaylog" });
                    }

                }
            }
            catch (Exception ex)
            {
                return Ok(new { Data = string.Empty, Meassage = ex.Message });
            }
        }

        [HttpPost]
        [Route("checkin")]
        public IHttpActionResult CheckIn(GetByEmpId Model)
        {
            if (Model == null || Model.EmpId <= 0)
                return Ok(new { Message = "Invalid data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_InPunch", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@EmpId", Model.EmpId);
                        cn.Open();
                        cm.ExecuteNonQuery();
                    }
                }
                return Ok(new { Message = "LogIn punch recorded successfully." });
            }
            catch (Exception ex) 
            {
                return Ok(new { Message = ex.Message});
            }

        }

        [HttpPost]
        [Route("checkout")]
        public IHttpActionResult CheckOut(GetByEmpId Model)
        {
            if (Model == null || Model.EmpId <= 0)
                return Ok(new { Message = "Invalid data." });
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("sp_OutPunch", cn))
                    {
                        cm.CommandType = CommandType.StoredProcedure;
                        cm.Parameters.AddWithValue("@EmpId", Model.EmpId);
                        cn.Open();
                        cm.ExecuteNonQuery();
                    }
                }
                return Ok(new { Message = "Logout punch recorded successfully." });
            }
            catch (Exception ex)
            {
                return Ok(new { Message = ex.Message });
            }

        }

        [HttpGet]
        [Route("holidaylist")]
        public IHttpActionResult HolidayList()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(s))
                {
                    using (SqlCommand cm = new SqlCommand("select * from HolidayList order by Holiday_Date", cn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cm);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                        {
                            return Ok(new { Data = (string)null, Message = "No Entries Found For Today." });
                        }

                        List<HolidayList> data = new List<HolidayList>();

                        DataTable dt = ds.Tables[0];

                        foreach (DataRow row in dt.Rows)
                        {
                            data.Add(new HolidayList
                            {
                                YearNo = Convert.ToInt32(row["YearNo"]),
                                Holiday_Date = Convert.ToDateTime(row["Holiday_Date"]).ToString("yyyy/MM/dd"),
                                Holiday_Day = row["Holiday_Day"].ToString(),
                                Holiday_Name = row["Holiday_Name"].ToString(),
                                Background_Image = row["Background_Image"].ToString()
                            });
                        }

                        return Ok(new { Data = data, Message = "Ok" });
                    }
                    
                }
            }
            catch (Exception ex)
            {
                return Ok(new { Message = ex.Message });
            }
        }

    } 

}

