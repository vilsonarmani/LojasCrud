using System;
using System.Web;
using Atlas.WebForms.Bootstrap;

namespace Atlas.WebForms
{
    public class GlobalApplication : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            WebStoresBootstrapper.InitializeApplication();
        }
    }
}
