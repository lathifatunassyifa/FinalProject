using System;

namespace HandsOnLab.WebFormClient
{
    public partial class Success : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var code = Request.QueryString["code"];
                lblBookingCode.Text = string.IsNullOrEmpty(code) ? "Kode Booking tidak tersedia." : $"Kode Booking Anda: {code}";
            }
        }
    }
}
