using System;
using System.Linq;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem
{
    public partial class Doctors : System.Web.UI.Page
    {
        // Used by the GridView markup to show/hide the Remove button per row
        protected bool IsAdmin => (Session["Role"] as string) == "Admin";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            pnlAddDoctor.Visible = IsAdmin;

            if (!IsPostBack)
            {
                BindDoctors();
            }
        }

        private void BindDoctors()
        {
            using (var db = new HospitalDbContext())
            {
                gvDoctors.DataSource = db.Doctors.OrderBy(d => d.FullName).ToList();
                gvDoctors.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsAdmin) return;
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSpecialization.Text))
                return;

            using (var db = new HospitalDbContext())
            {
                db.Doctors.Add(new Doctor
                {
                    FullName = txtName.Text.Trim(),
                    Specialization = txtSpecialization.Text.Trim(),
                    AvailableDays = txtAvailableDays.Text.Trim(),
                    Phone = txtPhone.Text.Trim()
                });
                db.SaveChanges();
            }

            txtName.Text = txtSpecialization.Text = txtAvailableDays.Text = txtPhone.Text = "";
            BindDoctors();
        }

        protected void gvDoctors_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (!IsAdmin) return;

            if (e.CommandName == "DeleteDoctor")
            {
                int doctorId = Convert.ToInt32(e.CommandArgument);
                using (var db = new HospitalDbContext())
                {
                    var doctor = db.Doctors.Find(doctorId);
                    if (doctor != null)
                    {
                        db.Doctors.Remove(doctor);
                        db.SaveChanges();
                    }
                }
                BindDoctors();
            }
        }
    }
}
