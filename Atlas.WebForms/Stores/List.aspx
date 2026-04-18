<%@ Page Title="Stores" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="Atlas.WebForms.Stores.ListPage" %>
<asp:Content ID="TitleContent" ContentPlaceHolderID="HeadTitle" runat="server">
    Stores
</asp:Content>
<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-column flex-lg-row justify-content-between align-items-lg-center gap-3 mb-4">
        <div>
            <h1 class="h3 mb-1">Stores</h1>
            <p class="text-muted mb-0">Manage the Stores module from the Atlas Web Forms host.</p>
        </div>
        <a class="btn btn-primary" href="<%= ResolveUrl("~/Stores/Edit.aspx") %>">New Store</a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" CssClass="alert" Visible="false" role="alert">
        <asp:Literal ID="ltlMessage" runat="server" />
    </asp:Panel>

    <div class="card atlas-card mb-4">
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-6">
                    <label class="form-label" for="<%= txtPesquisa.ClientID %>">Search</label>
                    <asp:TextBox ID="txtPesquisa" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-3">
                    <label class="form-label" for="<%= ddlStatus.ClientID %>">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" />
                </div>
                <div class="col-md-3">
                    <div class="d-grid gap-2 d-md-flex justify-content-md-end">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-outline-primary" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-outline-secondary" OnClick="btnClear_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="card atlas-card">
        <div class="card-body">
            <div class="table-responsive">
                <asp:GridView
                    ID="gvStores"
                    runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover align-middle mb-0"
                    GridLines="None"
                    EmptyDataText="No stores found."
                    OnRowCommand="gvStores_RowCommand"
                    OnRowDataBound="gvStores_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="CodigoLoja" HeaderText="Code" />
                        <asp:BoundField DataField="NomeFantasia" HeaderText="Store Name" />
                        <asp:BoundField DataField="Cidade" HeaderText="City" />
                        <asp:BoundField DataField="Estado" HeaderText="State" />
                        <asp:BoundField DataField="Telefone" HeaderText="Phone" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <span class='badge <%# (bool)Eval("Ativo") ? "text-bg-success" : "text-bg-secondary" %>'>
                                    <%# (bool)Eval("Ativo") ? "Active" : "Inactive" %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DataAtualizacao" HeaderText="Updated" DataFormatString="{0:dd/MM/yyyy HH:mm}" HtmlEncode="false" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <div class="d-flex gap-2">
                                    <a class="btn btn-sm btn-outline-primary" href='<%# ResolveUrl("~/Stores/Edit.aspx?id=" + Eval("Id")) %>'>Edit</a>
                                    <asp:LinkButton
                                        ID="btnDelete"
                                        runat="server"
                                        Text="Delete"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false"
                                        CommandName="DeleteStore"
                                        CommandArgument='<%# Eval("Id") %>' />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle CssClass="table-light" />
                    <EmptyDataRowStyle CssClass="text-center text-muted" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
