using System;
using System.Linq;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem
{
    public partial class ManageAppointments : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || (Session["Role"] as string) != "Admin")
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
            using (var db = new HospitalDbContext())
            {
                var appointments = db.Appointments
                    .OrderByDescending(a => a.AppointmentDate)
                    .Select(a => new
                    {
                        a.AppointmentId,
                        PatientName = a.Patient.FullName,
                        DoctorName = a.Doctor.FullName,
                        a.AppointmentDate,
                        a.Reason,
                        a.Status
                    })
                    .ToList();

                gvAppointments.DataSource = appointments;
                gvAppointments.DataBind();
            }
        }

        protected void gvAppointments_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SetStatus") return;

            var parts = e.CommandArgument.ToString().Split('|');
            int appointmentId = Convert.ToInt32(parts[0]);
            string newStatus = parts[1];

            using (var db = new HospitalDbContext())
            {
                var appointment = db.Appointments.Find(appointmentId);
                if (appointment != null)
                {
                    appointment.Status = newStatus;
                    db.SaveChanges();
                }
            }

            BindAppointments();
        }
    }
}
