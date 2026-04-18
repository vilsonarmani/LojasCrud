using System;
using System.Web.UI;
using Atlas.Contracts.Stores.Services;
using Atlas.WebForms.Bootstrap;

namespace Atlas.WebForms.Stores
{
    public abstract class StoresPageBase : Page
    {
        protected ILojaAppService LojaAppService
        {
            get { return WebStoresBootstrapper.CreateStoreAppService(); }
        }

        protected string InitializationErrorMessage
        {
            get { return WebStoresBootstrapper.InitializationErrorMessage; }
        }

        protected override void OnInit(EventArgs e)
        {
            WebStoresBootstrapper.InitializeApplication();
            base.OnInit(e);
        }

        protected void SetFlashSuccess(string message)
        {
            Session["Stores.SuccessMessage"] = message;
        }

        protected string PopFlashSuccess()
        {
            var message = Session["Stores.SuccessMessage"] as string;
            Session.Remove("Stores.SuccessMessage");
            return message;
        }
    }
}
