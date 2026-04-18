using System;

namespace Atlas.WebForms
{
    public partial class DefaultPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/Stores/List.aspx", true);
        }
    }
}
