using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Atlas.Contracts.Exceptions;
using Atlas.Contracts.Stores.DataTransferObjects;
using Atlas.Contracts.Stores.Enums;
using Atlas.Contracts.Stores.Requests;

namespace Atlas.WebForms.Stores
{
    public partial class ListPage : StoresPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindStatusFilter();
                DisplayFlashMessage();
                BindGrid();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            ddlStatus.SelectedValue = ((int)StatusLojaFiltro.Todos).ToString();
            HideMessage();
            BindGrid();
        }

        protected void gvStores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "DeleteStore", StringComparison.Ordinal))
            {
                return;
            }

            int storeId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out storeId))
            {
                ShowError("The selected store could not be identified.");
                return;
            }

            try
            {
                LojaAppService.Excluir(storeId);
                SetFlashSuccess("Store deleted successfully.");
                Response.Redirect("~/Stores/List.aspx", true);
            }
            catch (BusinessValidationException ex)
            {
                ShowValidationErrors(ex.Errors);
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowError("Could not delete the store.<br /><br />" + EncodeMultiline(ex.Message));
                BindGrid();
            }
        }

        protected void gvStores_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            var item = e.Row.DataItem as LojaListItemDto;
            var deleteButton = e.Row.FindControl("btnDelete") as LinkButton;
            if (item == null || deleteButton == null)
            {
                return;
            }

            var name = (item.NomeFantasia ?? "the selected store")
                .Replace("\\", "\\\\")
                .Replace("'", "\\'");

            deleteButton.OnClientClick = string.Format("return confirm('Delete store \"{0}\"?');", name);
        }

        private void BindStatusFilter()
        {
            ddlStatus.Items.Clear();
            ddlStatus.Items.Add(new ListItem("All", ((int)StatusLojaFiltro.Todos).ToString()));
            ddlStatus.Items.Add(new ListItem("Active", ((int)StatusLojaFiltro.Ativos).ToString()));
            ddlStatus.Items.Add(new ListItem("Inactive", ((int)StatusLojaFiltro.Inativos).ToString()));
        }

        private void BindGrid()
        {
            if (!string.IsNullOrWhiteSpace(InitializationErrorMessage))
            {
                gvStores.DataSource = new LojaListItemDto[0];
                gvStores.DataBind();
                ShowError("The Stores module could not be initialized.<br /><br />" + EncodeMultiline(InitializationErrorMessage));
                return;
            }

            try
            {
                gvStores.DataSource = LojaAppService.Listar(CreateFilter());
                gvStores.DataBind();
            }
            catch (Exception ex)
            {
                gvStores.DataSource = new LojaListItemDto[0];
                gvStores.DataBind();
                ShowError("Could not load the stores list.<br /><br />" + EncodeMultiline(ex.Message));
            }
        }

        private LojaFiltroRequest CreateFilter()
        {
            return new LojaFiltroRequest
            {
                TextoPesquisa = txtPesquisa.Text,
                Status = ParseSelectedStatus()
            };
        }

        private StatusLojaFiltro ParseSelectedStatus()
        {
            int value;
            if (int.TryParse(ddlStatus.SelectedValue, out value) && Enum.IsDefined(typeof(StatusLojaFiltro), value))
            {
                return (StatusLojaFiltro)value;
            }

            return StatusLojaFiltro.Todos;
        }

        private void DisplayFlashMessage()
        {
            var message = PopFlashSuccess();
            if (!string.IsNullOrWhiteSpace(message))
            {
                ShowSuccess(message);
            }
        }

        private void ShowSuccess(string message)
        {
            pnlMessage.CssClass = "alert alert-success";
            ltlMessage.Text = Server.HtmlEncode(message);
            pnlMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            pnlMessage.CssClass = "alert alert-danger";
            ltlMessage.Text = message;
            pnlMessage.Visible = true;
        }

        private void ShowValidationErrors(IEnumerable<string> errors)
        {
            var html = "<strong>Please review the data provided:</strong><ul class=\"mb-0 mt-2\">";
            foreach (var error in errors)
            {
                html += "<li>" + Server.HtmlEncode(error) + "</li>";
            }

            html += "</ul>";
            pnlMessage.CssClass = "alert alert-warning";
            ltlMessage.Text = html;
            pnlMessage.Visible = true;
        }

        private void HideMessage()
        {
            pnlMessage.Visible = false;
            ltlMessage.Text = string.Empty;
        }

        private string EncodeMultiline(string value)
        {
            return Server.HtmlEncode(value ?? string.Empty).Replace(Environment.NewLine, "<br />");
        }
    }
}
