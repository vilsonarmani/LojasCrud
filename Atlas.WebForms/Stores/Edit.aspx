<%@ Page Title="Store" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Inherits="Atlas.WebForms.Stores.EditPage" %>
<asp:Content ID="TitleContent" ContentPlaceHolderID="HeadTitle" runat="server">
    Store
</asp:Content>
<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-column flex-lg-row justify-content-between align-items-lg-center gap-3 mb-4">
        <div>
            <h1 class="h3 mb-1"><asp:Literal ID="ltlPageTitle" runat="server" /></h1>
            <p class="text-muted mb-0"><asp:Literal ID="ltlPageSubtitle" runat="server" /></p>
        </div>
        <a class="btn btn-outline-secondary" href="<%= ResolveUrl("~/Stores/List.aspx") %>">Back to list</a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" CssClass="alert" Visible="false" role="alert">
        <asp:Literal ID="ltlMessage" runat="server" />
    </asp:Panel>

    <div class="card atlas-card mb-4">
        <div class="card-header bg-white border-0 pt-4 px-4">
            <h2 class="h5 mb-0">Identification</h2>
        </div>
        <div class="card-body pt-3">
            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtCodigoLoja.ClientID %>">Code</label>
                    <asp:TextBox ID="txtCodigoLoja" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtNomeFantasia.ClientID %>">Store Name</label>
                    <asp:TextBox ID="txtNomeFantasia" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtRazaoSocial.ClientID %>">Corporate Name</label>
                    <asp:TextBox ID="txtRazaoSocial" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtCnpj.ClientID %>">CNPJ</label>
                    <asp:TextBox ID="txtCnpj" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtInscricaoEstadual.ClientID %>">State Registration</label>
                    <asp:TextBox ID="txtInscricaoEstadual" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtResponsavel.ClientID %>">Responsible</label>
                    <asp:TextBox ID="txtResponsavel" runat="server" CssClass="form-control" />
                </div>
                <div class="col-12">
                    <div class="form-check mt-2">
                        <asp:CheckBox ID="chkAtivo" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="<%= chkAtivo.ClientID %>">Active</label>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card atlas-card mb-4">
        <div class="card-header bg-white border-0 pt-4 px-4">
            <h2 class="h5 mb-0">Contact</h2>
        </div>
        <div class="card-body pt-3">
            <div class="row g-3">
                <div class="col-md-4">
                    <label class="form-label" for="<%= txtTelefone.ClientID %>">Phone</label>
                    <asp:TextBox ID="txtTelefone" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-8">
                    <label class="form-label" for="<%= txtEmail.ClientID %>">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
                </div>
            </div>
        </div>
    </div>

    <div class="card atlas-card mb-4">
        <div class="card-header bg-white border-0 pt-4 px-4">
            <h2 class="h5 mb-0">Address</h2>
        </div>
        <div class="card-body pt-3">
            <div class="row g-3">
                <div class="col-md-8">
                    <label class="form-label" for="<%= txtEndereco.ClientID %>">Address</label>
                    <asp:TextBox ID="txtEndereco" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-4">
                    <label class="form-label" for="<%= txtNumero.ClientID %>">Number</label>
                    <asp:TextBox ID="txtNumero" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtComplemento.ClientID %>">Complement</label>
                    <asp:TextBox ID="txtComplemento" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtBairro.ClientID %>">District</label>
                    <asp:TextBox ID="txtBairro" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtCidade.ClientID %>">City</label>
                    <asp:TextBox ID="txtCidade" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <label class="form-label" for="<%= txtEstado.ClientID %>">State</label>
                    <asp:TextBox ID="txtEstado" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <label class="form-label" for="<%= txtCep.ClientID %>">ZIP Code</label>
                    <asp:TextBox ID="txtCep" runat="server" CssClass="form-control" />
                </div>
            </div>
        </div>
    </div>

    <div class="d-flex justify-content-end gap-2">
        <asp:Button ID="btnCancelar" runat="server" Text="Cancel" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnCancelar_Click" />
        <asp:Button ID="btnGuardar" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
    </div>
</asp:Content>
