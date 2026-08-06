using System;

namespace HospitalAppointmentSystem
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            pnlGuest.Visible = !User.Identity.IsAuthenticated;
        }
    }
}
