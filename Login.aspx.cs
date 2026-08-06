using System;
using System.Linq;
using System.Web.Security;
using HospitalAppointmentSystem.Helpers;
using HospitalAppointmentSystem.Models;

namespace HospitalAppointmentSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            using (var db = new HospitalDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == txtUsername.Text.Trim());

                if (user == null || !PasswordHelper.Verify(txtPassword.Text, user.PasswordHash))
                {
                    lblMessage.Text = "Invalid username or password.";
                    return;
                }

                // Store session info
                Session["UserId"] = user.UserId;
                Session["FullName"] = user.FullName;
                Session["Role"] = user.Role;

                FormsAuthentication.SetAuthCookie(user.Username, false);

                Response.Redirect(user.Role == "Admin" ? "~/ManageAppointments.aspx" : "~/BookAppointment.aspx");
            }
        }
    }
}
