using System;
using System.Web.Security;

namespace HospitalAppointmentSystem
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                lblUserName.Text = Session["FullName"] as string ?? User.Identity.Name;
                string role = Session["Role"] as string ?? "";
                lblUserRole.Text = role;

                bool isAdmin = role == "Admin";
                // Patients book/view their own appointments; Admins manage doctors + all appointments.
                lnkBook.Visible = !isAdmin;
                lnkMyAppointments.Visible = !isAdmin;
                lnkManage.Visible = isAdmin;
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}
