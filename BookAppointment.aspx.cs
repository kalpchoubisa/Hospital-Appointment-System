using System;
using System.Linq;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem
{
    public partial class BookAppointment : System.Web.UI.Page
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
                BindDoctors();
            }
        }

        private void BindDoctors()
        {
            using (var db = new HospitalDbContext())
            {
                var doctors = db.Doctors
                    .OrderBy(d => d.FullName)
                    .Select(d => new
                    {
                        d.DoctorId,
                        DisplayText = d.FullName + " - " + d.Specialization
                    })
                    .ToList();

                ddlDoctor.DataSource = doctors;
                ddlDoctor.DataBind();
            }
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!DateTime.TryParse(txtDate.Text, out DateTime appointmentDate))
            {
                lblMessage.CssClass = "text-danger d-block mb-2";
                lblMessage.Text = "Please enter a valid date and time.";
                return;
            }

            if (appointmentDate < DateTime.Now)
            {
                lblMessage.CssClass = "text-danger d-block mb-2";
                lblMessage.Text = "Appointment date must be in the future.";
                return;
            }

            int patientUserId = Convert.ToInt32(Session["UserId"]);
            int doctorId = Convert.ToInt32(ddlDoctor.SelectedValue);

            using (var db = new HospitalDbContext())
            {
                db.Appointments.Add(new Appointment
                {
                    PatientUserId = patientUserId,
                    DoctorId = doctorId,
                    AppointmentDate = appointmentDate,
                    Reason = txtReason.Text.Trim(),
                    Status = "Pending"
                });
                db.SaveChanges();
            }

            lblMessage.CssClass = "text-success d-block mb-2";
            lblMessage.Text = "Appointment requested successfully! You can track its status under 'My Appointments'.";
            txtReason.Text = "";
        }
    }
}
