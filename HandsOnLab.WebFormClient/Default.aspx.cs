using System;

namespace HandsOnLab.WebFormClient
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnStart_Click(object sender, EventArgs e)
        {
            Response.Redirect("TestDriveForm.aspx");
        }
    }
}
