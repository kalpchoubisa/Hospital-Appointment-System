using System;
using System.Linq;
using HospitalAppointmentSystem.Helpers;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            using (var db = new HospitalDbContext())
            {
                bool exists = db.Users.Any(u => u.Username == txtUsername.Text.Trim());
                if (exists)
                {
                    lblMessage.Text = "That username is already taken.";
                    return;
                }

                var newUser = new User
                {
                    Username = txtUsername.Text.Trim(),
                    PasswordHash = PasswordHelper.Hash(txtPassword.Text),
                    Role = "Patient",
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim()
                };

                db.Users.Add(newUser);
                db.SaveChanges();
            }

            Response.Redirect("~/Login.aspx");
        }
    }
}
