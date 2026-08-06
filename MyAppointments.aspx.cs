using System;
using System.Linq;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem
{
    public partial class MyAppointments : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || (Session["Role"] as string) == "Admin")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindAppointments();
            }
        }

        private void BindAppointments()
        {
            int patientUserId = Convert.ToInt32(Session["UserId"]);

            using (var db = new HospitalDbContext())
            {
                var appointments = db.Appointments
                    .Where(a => a.PatientUserId == patientUserId)
                    .OrderByDescending(a => a.AppointmentDate)
                    .Select(a => new
                    {
                        DoctorName = a.Doctor.FullName,
                        a.Doctor.Specialization,
                        a.AppointmentDate,
                        a.Reason,
                        a.Status
                    })
                    .ToList();

                gvMyAppointments.DataSource = appointments;
                gvMyAppointments.DataBind();
            }
        }

        protected string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "Confirmed": return "bg-success";
                case "Cancelled": return "bg-danger";
                case "Completed": return "bg-secondary";
                default: return "bg-warning text-dark"; // Pending
            }
        }
    }
}
