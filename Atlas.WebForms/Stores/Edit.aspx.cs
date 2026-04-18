using System;
using System.Collections.Generic;
using System.Text;
using Atlas.Contracts.Exceptions;
using Atlas.Contracts.Stores.DataTransferObjects;
using Atlas.Contracts.Stores.Requests;
using Atlas.Domain.Stores.Validation;

namespace Atlas.WebForms.Stores
{
    public partial class EditPage : StoresPageBase
    {
        private int? StoreId
        {
            get
            {
                int value;
                if (int.TryParse(Request.QueryString["id"], out value) && value > 0)
                {
                    return value;
                }

                return null;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ConfigureFieldLengths();
            ConfigurePageText();

            if (!IsPostBack)
            {
                if (!string.IsNullOrWhiteSpace(InitializationErrorMessage))
                {
                    ShowError("The Stores module could not be initialized.<br /><br />" + EncodeMultiline(InitializationErrorMessage));
                    btnGuardar.Enabled = false;
                    return;
                }

                if (StoreId.HasValue)
                {
                    LoadStore();
                }
                else
                {
                    chkAtivo.Checked = true;
                }
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                LojaAppService.Salvar(CreateRequest());
                SetFlashSuccess(StoreId.HasValue ? "Store updated successfully." : "Store created successfully.");
                Response.Redirect("~/Stores/List.aspx", true);
            }
            catch (BusinessValidationException ex)
            {
                ShowValidationErrors(ex.Errors);
            }
            catch (Exception ex)
            {
                ShowError("Could not save the store.<br /><br />" + EncodeMultiline(ex.Message));
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Stores/List.aspx", true);
        }

        private void ConfigurePageText()
        {
            if (StoreId.HasValue)
            {
                ltlPageTitle.Text = "Edit Store";
                ltlPageSubtitle.Text = "Update the current store information.";
                Page.Title = "Edit Store";
                return;
            }

            ltlPageTitle.Text = "New Store";
            ltlPageSubtitle.Text = "Create a new store record in Atlas.";
            Page.Title = "New Store";
        }

        private void ConfigureFieldLengths()
        {
            txtCodigoLoja.MaxLength = LojaFieldLengths.CodigoLoja;
            txtNomeFantasia.MaxLength = LojaFieldLengths.NomeFantasia;
            txtRazaoSocial.MaxLength = LojaFieldLengths.RazaoSocial;
            txtCnpj.MaxLength = LojaFieldLengths.Cnpj;
            txtInscricaoEstadual.MaxLength = LojaFieldLengths.InscricaoEstadual;
            txtTelefone.MaxLength = LojaFieldLengths.Telefone;
            txtEmail.MaxLength = LojaFieldLengths.Email;
            txtResponsavel.MaxLength = LojaFieldLengths.Responsavel;
            txtEndereco.MaxLength = LojaFieldLengths.Endereco;
            txtNumero.MaxLength = LojaFieldLengths.Numero;
            txtComplemento.MaxLength = LojaFieldLengths.Complemento;
            txtBairro.MaxLength = LojaFieldLengths.Bairro;
            txtCidade.MaxLength = LojaFieldLengths.Cidade;
            txtEstado.MaxLength = LojaFieldLengths.Estado;
            txtCep.MaxLength = LojaFieldLengths.Cep;
        }

        private void LoadStore()
        {
            var store = LojaAppService.ObterPorId(StoreId.Value);
            if (store == null)
            {
                ShowError("The selected store could not be found.");
                btnGuardar.Enabled = false;
                return;
            }

            FillFields(store);
        }

        private void FillFields(LojaDto store)
        {
            txtCodigoLoja.Text = store.CodigoLoja;
            txtNomeFantasia.Text = store.NomeFantasia;
            txtRazaoSocial.Text = store.RazaoSocial;
            txtCnpj.Text = store.Cnpj;
            txtInscricaoEstadual.Text = store.InscricaoEstadual;
            txtTelefone.Text = store.Telefone;
            txtEmail.Text = store.Email;
            txtResponsavel.Text = store.Responsavel;
            txtEndereco.Text = store.Endereco;
            txtNumero.Text = store.Numero;
            txtComplemento.Text = store.Complemento;
            txtBairro.Text = store.Bairro;
            txtCidade.Text = store.Cidade;
            txtEstado.Text = store.Estado;
            txtCep.Text = store.Cep;
            chkAtivo.Checked = store.Ativo;
        }

        private SalvarLojaRequest CreateRequest()
        {
            return new SalvarLojaRequest
            {
                Id = StoreId.GetValueOrDefault(),
                CodigoLoja = txtCodigoLoja.Text,
                NomeFantasia = txtNomeFantasia.Text,
                RazaoSocial = txtRazaoSocial.Text,
                Cnpj = txtCnpj.Text,
                InscricaoEstadual = txtInscricaoEstadual.Text,
                Telefone = txtTelefone.Text,
                Email = txtEmail.Text,
                Responsavel = txtResponsavel.Text,
                Endereco = txtEndereco.Text,
                Numero = txtNumero.Text,
                Complemento = txtComplemento.Text,
                Bairro = txtBairro.Text,
                Cidade = txtCidade.Text,
                Estado = txtEstado.Text,
                Cep = txtCep.Text,
                Ativo = chkAtivo.Checked
            };
        }

        private void ShowValidationErrors(IEnumerable<string> errors)
        {
            var builder = new StringBuilder();
            builder.Append("<strong>Please review the data provided:</strong><ul class=\"mb-0 mt-2\">");
            foreach (var error in errors)
            {
                builder.Append("<li>");
                builder.Append(Server.HtmlEncode(error));
                builder.Append("</li>");
            }

            builder.Append("</ul>");
            pnlMessage.CssClass = "alert alert-warning";
            ltlMessage.Text = builder.ToString();
            pnlMessage.Visible = true;
        }

        private void ShowError(string message)
        {
            pnlMessage.CssClass = "alert alert-danger";
            ltlMessage.Text = message;
            pnlMessage.Visible = true;
        }

        private string EncodeMultiline(string value)
        {
            return Server.HtmlEncode(value ?? string.Empty).Replace(Environment.NewLine, "<br />");
        }
    }
}
