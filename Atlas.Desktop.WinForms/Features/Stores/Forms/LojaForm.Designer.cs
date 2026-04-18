namespace Atlas.Desktop.WinForms.Features.Stores.Forms
{
    partial class LojaForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.GroupBox grpIdentificacao;
        private System.Windows.Forms.GroupBox grpContato;
        private System.Windows.Forms.GroupBox grpEndereco;
        private System.Windows.Forms.TableLayoutPanel tlpIdentificacao;
        private System.Windows.Forms.TableLayoutPanel tlpContato;
        private System.Windows.Forms.TableLayoutPanel tlpEndereco;
        private System.Windows.Forms.FlowLayoutPanel pnlBotoes;
        private System.Windows.Forms.TextBox txtCodigoLoja;
        private System.Windows.Forms.TextBox txtNomeFantasia;
        private System.Windows.Forms.TextBox txtRazaoSocial;
        private System.Windows.Forms.TextBox txtCnpj;
        private System.Windows.Forms.TextBox txtInscricaoEstadual;
        private System.Windows.Forms.TextBox txtResponsavel;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtEndereco;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.TextBox txtComplemento;
        private System.Windows.Forms.TextBox txtBairro;
        private System.Windows.Forms.TextBox txtCidade;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.TextBox txtCep;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblCodigoLoja;
        private System.Windows.Forms.Label lblNomeFantasia;
        private System.Windows.Forms.Label lblRazaoSocial;
        private System.Windows.Forms.Label lblCnpj;
        private System.Windows.Forms.Label lblInscricaoEstadual;
        private System.Windows.Forms.Label lblResponsavel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblEndereco;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblComplemento;
        private System.Windows.Forms.Label lblBairro;
        private System.Windows.Forms.Label lblCidade;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblCep;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.grpIdentificacao = new System.Windows.Forms.GroupBox();
            this.tlpIdentificacao = new System.Windows.Forms.TableLayoutPanel();
            this.lblCodigoLoja = new System.Windows.Forms.Label();
            this.txtCodigoLoja = new System.Windows.Forms.TextBox();
            this.lblNomeFantasia = new System.Windows.Forms.Label();
            this.txtNomeFantasia = new System.Windows.Forms.TextBox();
            this.lblRazaoSocial = new System.Windows.Forms.Label();
            this.txtRazaoSocial = new System.Windows.Forms.TextBox();
            this.lblCnpj = new System.Windows.Forms.Label();
            this.txtCnpj = new System.Windows.Forms.TextBox();
            this.lblInscricaoEstadual = new System.Windows.Forms.Label();
            this.txtInscricaoEstadual = new System.Windows.Forms.TextBox();
            this.lblResponsavel = new System.Windows.Forms.Label();
            this.txtResponsavel = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.grpContato = new System.Windows.Forms.GroupBox();
            this.tlpContato = new System.Windows.Forms.TableLayoutPanel();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.txtTelefone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.grpEndereco = new System.Windows.Forms.GroupBox();
            this.tlpEndereco = new System.Windows.Forms.TableLayoutPanel();
            this.lblEndereco = new System.Windows.Forms.Label();
            this.txtEndereco = new System.Windows.Forms.TextBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.lblComplemento = new System.Windows.Forms.Label();
            this.txtComplemento = new System.Windows.Forms.TextBox();
            this.lblBairro = new System.Windows.Forms.Label();
            this.txtBairro = new System.Windows.Forms.TextBox();
            this.lblCidade = new System.Windows.Forms.Label();
            this.txtCidade = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtEstado = new System.Windows.Forms.TextBox();
            this.lblCep = new System.Windows.Forms.Label();
            this.txtCep = new System.Windows.Forms.TextBox();
            this.pnlBotoes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.tlpMain.SuspendLayout();
            this.grpIdentificacao.SuspendLayout();
            this.tlpIdentificacao.SuspendLayout();
            this.grpContato.SuspendLayout();
            this.tlpContato.SuspendLayout();
            this.grpEndereco.SuspendLayout();
            this.tlpEndereco.SuspendLayout();
            this.pnlBotoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.grpIdentificacao, 0, 0);
            this.tlpMain.Controls.Add(this.grpContato, 0, 1);
            this.tlpMain.Controls.Add(this.grpEndereco, 0, 2);
            this.tlpMain.Controls.Add(this.pnlBotoes, 0, 3);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);
            this.tlpMain.RowCount = 4;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMain.Size = new System.Drawing.Size(758, 403);
            this.tlpMain.TabIndex = 0;
            // 
            // grpIdentificacao
            // 
            this.grpIdentificacao.Controls.Add(this.tlpIdentificacao);
            this.grpIdentificacao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpIdentificacao.Location = new System.Drawing.Point(13, 13);
            this.grpIdentificacao.Name = "grpIdentificacao";
            this.grpIdentificacao.Padding = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.grpIdentificacao.Size = new System.Drawing.Size(732, 130);
            this.grpIdentificacao.TabIndex = 0;
            this.grpIdentificacao.TabStop = false;
            this.grpIdentificacao.Text = "Identificacao";
            // 
            // tlpIdentificacao
            // 
            this.tlpIdentificacao.ColumnCount = 4;
            this.tlpIdentificacao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpIdentificacao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpIdentificacao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpIdentificacao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpIdentificacao.Controls.Add(this.lblCodigoLoja, 0, 0);
            this.tlpIdentificacao.Controls.Add(this.txtCodigoLoja, 1, 0);
            this.tlpIdentificacao.Controls.Add(this.lblNomeFantasia, 2, 0);
            this.tlpIdentificacao.Controls.Add(this.txtNomeFantasia, 3, 0);
            this.tlpIdentificacao.Controls.Add(this.lblRazaoSocial, 0, 1);
            this.tlpIdentificacao.Controls.Add(this.txtRazaoSocial, 1, 1);
            this.tlpIdentificacao.Controls.Add(this.lblCnpj, 2, 1);
            this.tlpIdentificacao.Controls.Add(this.txtCnpj, 3, 1);
            this.tlpIdentificacao.Controls.Add(this.lblInscricaoEstadual, 0, 2);
            this.tlpIdentificacao.Controls.Add(this.txtInscricaoEstadual, 1, 2);
            this.tlpIdentificacao.Controls.Add(this.lblResponsavel, 2, 2);
            this.tlpIdentificacao.Controls.Add(this.txtResponsavel, 3, 2);
            this.tlpIdentificacao.Controls.Add(this.lblStatus, 0, 3);
            this.tlpIdentificacao.Controls.Add(this.chkAtivo, 1, 3);
            this.tlpIdentificacao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpIdentificacao.Location = new System.Drawing.Point(9, 22);
            this.tlpIdentificacao.Name = "tlpIdentificacao";
            this.tlpIdentificacao.RowCount = 4;
            this.tlpIdentificacao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIdentificacao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIdentificacao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIdentificacao.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpIdentificacao.Size = new System.Drawing.Size(714, 99);
            this.tlpIdentificacao.TabIndex = 0;
            // 
            // lblCodigoLoja
            // 
            this.lblCodigoLoja.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCodigoLoja.AutoSize = true;
            this.lblCodigoLoja.Location = new System.Drawing.Point(3, 7);
            this.lblCodigoLoja.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblCodigoLoja.Name = "lblCodigoLoja";
            this.lblCodigoLoja.Size = new System.Drawing.Size(43, 13);
            this.lblCodigoLoja.TabIndex = 0;
            this.lblCodigoLoja.Text = "Codigo:";
            // 
            // txtCodigoLoja
            // 
            this.txtCodigoLoja.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCodigoLoja.Location = new System.Drawing.Point(85, 3);
            this.txtCodigoLoja.Name = "txtCodigoLoja";
            this.txtCodigoLoja.Size = new System.Drawing.Size(264, 20);
            this.txtCodigoLoja.TabIndex = 1;
            // 
            // lblNomeFantasia
            // 
            this.lblNomeFantasia.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNomeFantasia.AutoSize = true;
            this.lblNomeFantasia.Location = new System.Drawing.Point(357, 7);
            this.lblNomeFantasia.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblNomeFantasia.Name = "lblNomeFantasia";
            this.lblNomeFantasia.Size = new System.Drawing.Size(81, 13);
            this.lblNomeFantasia.TabIndex = 2;
            this.lblNomeFantasia.Text = "Nome Fantasia:";
            // 
            // txtNomeFantasia
            // 
            this.txtNomeFantasia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNomeFantasia.Location = new System.Drawing.Point(446, 3);
            this.txtNomeFantasia.Name = "txtNomeFantasia";
            this.txtNomeFantasia.Size = new System.Drawing.Size(265, 20);
            this.txtNomeFantasia.TabIndex = 3;
            // 
            // lblRazaoSocial
            // 
            this.lblRazaoSocial.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRazaoSocial.AutoSize = true;
            this.lblRazaoSocial.Location = new System.Drawing.Point(3, 33);
            this.lblRazaoSocial.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblRazaoSocial.Name = "lblRazaoSocial";
            this.lblRazaoSocial.Size = new System.Drawing.Size(73, 13);
            this.lblRazaoSocial.TabIndex = 4;
            this.lblRazaoSocial.Text = "Razao Social:";
            // 
            // txtRazaoSocial
            // 
            this.txtRazaoSocial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRazaoSocial.Location = new System.Drawing.Point(85, 29);
            this.txtRazaoSocial.Name = "txtRazaoSocial";
            this.txtRazaoSocial.Size = new System.Drawing.Size(264, 20);
            this.txtRazaoSocial.TabIndex = 5;
            // 
            // lblCnpj
            // 
            this.lblCnpj.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCnpj.AutoSize = true;
            this.lblCnpj.Location = new System.Drawing.Point(357, 33);
            this.lblCnpj.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblCnpj.Name = "lblCnpj";
            this.lblCnpj.Size = new System.Drawing.Size(37, 13);
            this.lblCnpj.TabIndex = 6;
            this.lblCnpj.Text = "CNPJ:";
            // 
            // txtCnpj
            // 
            this.txtCnpj.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCnpj.Location = new System.Drawing.Point(446, 29);
            this.txtCnpj.Name = "txtCnpj";
            this.txtCnpj.Size = new System.Drawing.Size(265, 20);
            this.txtCnpj.TabIndex = 7;
            // 
            // lblInscricaoEstadual
            // 
            this.lblInscricaoEstadual.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblInscricaoEstadual.AutoSize = true;
            this.lblInscricaoEstadual.Location = new System.Drawing.Point(3, 59);
            this.lblInscricaoEstadual.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblInscricaoEstadual.Name = "lblInscricaoEstadual";
            this.lblInscricaoEstadual.Size = new System.Drawing.Size(74, 13);
            this.lblInscricaoEstadual.TabIndex = 8;
            this.lblInscricaoEstadual.Text = "Inscricao Est.:";
            // 
            // txtInscricaoEstadual
            // 
            this.txtInscricaoEstadual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInscricaoEstadual.Location = new System.Drawing.Point(85, 55);
            this.txtInscricaoEstadual.Name = "txtInscricaoEstadual";
            this.txtInscricaoEstadual.Size = new System.Drawing.Size(264, 20);
            this.txtInscricaoEstadual.TabIndex = 9;
            // 
            // lblResponsavel
            // 
            this.lblResponsavel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblResponsavel.AutoSize = true;
            this.lblResponsavel.Location = new System.Drawing.Point(357, 59);
            this.lblResponsavel.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblResponsavel.Name = "lblResponsavel";
            this.lblResponsavel.Size = new System.Drawing.Size(72, 13);
            this.lblResponsavel.TabIndex = 10;
            this.lblResponsavel.Text = "Responsavel:";
            // 
            // txtResponsavel
            // 
            this.txtResponsavel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResponsavel.Location = new System.Drawing.Point(446, 55);
            this.txtResponsavel.Name = "txtResponsavel";
            this.txtResponsavel.Size = new System.Drawing.Size(265, 20);
            this.txtResponsavel.TabIndex = 11;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(3, 84);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 13);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Status:";
            // 
            // chkAtivo
            // 
            this.chkAtivo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(85, 81);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(50, 17);
            this.chkAtivo.TabIndex = 13;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // grpContato
            // 
            this.grpContato.Controls.Add(this.tlpContato);
            this.grpContato.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpContato.Location = new System.Drawing.Point(13, 149);
            this.grpContato.Name = "grpContato";
            this.grpContato.Padding = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.grpContato.Size = new System.Drawing.Size(732, 60);
            this.grpContato.TabIndex = 1;
            this.grpContato.TabStop = false;
            this.grpContato.Text = "Contato";
            // 
            // tlpContato
            // 
            this.tlpContato.ColumnCount = 4;
            this.tlpContato.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpContato.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpContato.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpContato.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpContato.Controls.Add(this.lblTelefone, 0, 0);
            this.tlpContato.Controls.Add(this.txtTelefone, 1, 0);
            this.tlpContato.Controls.Add(this.lblEmail, 2, 0);
            this.tlpContato.Controls.Add(this.txtEmail, 3, 0);
            this.tlpContato.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContato.Location = new System.Drawing.Point(9, 22);
            this.tlpContato.Name = "tlpContato";
            this.tlpContato.RowCount = 1;
            this.tlpContato.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpContato.Size = new System.Drawing.Size(714, 29);
            this.tlpContato.TabIndex = 0;
            // 
            // lblTelefone
            // 
            this.lblTelefone.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Location = new System.Drawing.Point(3, 9);
            this.lblTelefone.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(52, 13);
            this.lblTelefone.TabIndex = 0;
            this.lblTelefone.Text = "Telefone:";
            // 
            // txtTelefone
            // 
            this.txtTelefone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTelefone.Location = new System.Drawing.Point(63, 4);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(206, 20);
            this.txtTelefone.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(277, 9);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(38, 13);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "E-mail:";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Location = new System.Drawing.Point(323, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(388, 20);
            this.txtEmail.TabIndex = 3;
            // 
            // grpEndereco
            // 
            this.grpEndereco.Controls.Add(this.tlpEndereco);
            this.grpEndereco.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEndereco.Location = new System.Drawing.Point(13, 215);
            this.grpEndereco.Name = "grpEndereco";
            this.grpEndereco.Padding = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.grpEndereco.Size = new System.Drawing.Size(732, 137);
            this.grpEndereco.TabIndex = 2;
            this.grpEndereco.TabStop = false;
            this.grpEndereco.Text = "Endereco";
            // 
            // tlpEndereco
            // 
            this.tlpEndereco.ColumnCount = 4;
            this.tlpEndereco.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpEndereco.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpEndereco.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpEndereco.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpEndereco.Controls.Add(this.lblEndereco, 0, 0);
            this.tlpEndereco.Controls.Add(this.txtEndereco, 1, 0);
            this.tlpEndereco.Controls.Add(this.lblNumero, 2, 0);
            this.tlpEndereco.Controls.Add(this.txtNumero, 3, 0);
            this.tlpEndereco.Controls.Add(this.lblComplemento, 0, 1);
            this.tlpEndereco.Controls.Add(this.txtComplemento, 1, 1);
            this.tlpEndereco.Controls.Add(this.lblBairro, 2, 1);
            this.tlpEndereco.Controls.Add(this.txtBairro, 3, 1);
            this.tlpEndereco.Controls.Add(this.lblCidade, 0, 2);
            this.tlpEndereco.Controls.Add(this.txtCidade, 1, 2);
            this.tlpEndereco.Controls.Add(this.lblEstado, 2, 2);
            this.tlpEndereco.Controls.Add(this.txtEstado, 3, 2);
            this.tlpEndereco.Controls.Add(this.lblCep, 0, 3);
            this.tlpEndereco.Controls.Add(this.txtCep, 1, 3);
            this.tlpEndereco.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEndereco.Location = new System.Drawing.Point(9, 22);
            this.tlpEndereco.Name = "tlpEndereco";
            this.tlpEndereco.RowCount = 4;
            this.tlpEndereco.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEndereco.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEndereco.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEndereco.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpEndereco.Size = new System.Drawing.Size(714, 106);
            this.tlpEndereco.TabIndex = 0;
            // 
            // lblEndereco
            // 
            this.lblEndereco.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEndereco.AutoSize = true;
            this.lblEndereco.Location = new System.Drawing.Point(3, 7);
            this.lblEndereco.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblEndereco.Name = "lblEndereco";
            this.lblEndereco.Size = new System.Drawing.Size(56, 13);
            this.lblEndereco.TabIndex = 0;
            this.lblEndereco.Text = "Endereco:";
            // 
            // txtEndereco
            // 
            this.txtEndereco.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEndereco.Location = new System.Drawing.Point(85, 3);
            this.txtEndereco.Name = "txtEndereco";
            this.txtEndereco.Size = new System.Drawing.Size(330, 20);
            this.txtEndereco.TabIndex = 1;
            // 
            // lblNumero
            // 
            this.lblNumero.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(423, 7);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(47, 13);
            this.lblNumero.TabIndex = 2;
            this.lblNumero.Text = "Numero:";
            // 
            // txtNumero
            // 
            this.txtNumero.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNumero.Location = new System.Drawing.Point(493, 3);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(218, 20);
            this.txtNumero.TabIndex = 3;
            // 
            // lblComplemento
            // 
            this.lblComplemento.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblComplemento.AutoSize = true;
            this.lblComplemento.Location = new System.Drawing.Point(3, 33);
            this.lblComplemento.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblComplemento.Name = "lblComplemento";
            this.lblComplemento.Size = new System.Drawing.Size(74, 13);
            this.lblComplemento.TabIndex = 4;
            this.lblComplemento.Text = "Complemento:";
            // 
            // txtComplemento
            // 
            this.txtComplemento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtComplemento.Location = new System.Drawing.Point(85, 29);
            this.txtComplemento.Name = "txtComplemento";
            this.txtComplemento.Size = new System.Drawing.Size(330, 20);
            this.txtComplemento.TabIndex = 5;
            // 
            // lblBairro
            // 
            this.lblBairro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBairro.AutoSize = true;
            this.lblBairro.Location = new System.Drawing.Point(423, 33);
            this.lblBairro.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblBairro.Name = "lblBairro";
            this.lblBairro.Size = new System.Drawing.Size(37, 13);
            this.lblBairro.TabIndex = 6;
            this.lblBairro.Text = "Bairro:";
            // 
            // txtBairro
            // 
            this.txtBairro.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBairro.Location = new System.Drawing.Point(493, 29);
            this.txtBairro.Name = "txtBairro";
            this.txtBairro.Size = new System.Drawing.Size(218, 20);
            this.txtBairro.TabIndex = 7;
            // 
            // lblCidade
            // 
            this.lblCidade.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCidade.AutoSize = true;
            this.lblCidade.Location = new System.Drawing.Point(3, 59);
            this.lblCidade.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblCidade.Name = "lblCidade";
            this.lblCidade.Size = new System.Drawing.Size(43, 13);
            this.lblCidade.TabIndex = 8;
            this.lblCidade.Text = "Cidade:";
            // 
            // txtCidade
            // 
            this.txtCidade.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCidade.Location = new System.Drawing.Point(85, 55);
            this.txtCidade.Name = "txtCidade";
            this.txtCidade.Size = new System.Drawing.Size(330, 20);
            this.txtCidade.TabIndex = 9;
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(423, 59);
            this.lblEstado.Margin = new System.Windows.Forms.Padding(5, 5, 5, 3);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(62, 13);
            this.lblEstado.TabIndex = 10;
            this.lblEstado.Text = "Estado/UF:";
            // 
            // txtEstado
            // 
            this.txtEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEstado.Location = new System.Drawing.Point(493, 55);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.Size = new System.Drawing.Size(218, 20);
            this.txtEstado.TabIndex = 11;
            // 
            // lblCep
            // 
            this.lblCep.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCep.AutoSize = true;
            this.lblCep.Location = new System.Drawing.Point(3, 86);
            this.lblCep.Margin = new System.Windows.Forms.Padding(3, 5, 5, 3);
            this.lblCep.Name = "lblCep";
            this.lblCep.Size = new System.Drawing.Size(31, 13);
            this.lblCep.TabIndex = 12;
            this.lblCep.Text = "CEP:";
            // 
            // txtCep
            // 
            this.txtCep.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtCep.Location = new System.Drawing.Point(85, 82);
            this.txtCep.Name = "txtCep";
            this.txtCep.Size = new System.Drawing.Size(138, 20);
            this.txtCep.TabIndex = 13;
            // 
            // pnlBotoes
            // 
            this.pnlBotoes.AutoSize = true;
            this.pnlBotoes.Controls.Add(this.btnCancelar);
            this.pnlBotoes.Controls.Add(this.btnGuardar);
            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBotoes.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlBotoes.Location = new System.Drawing.Point(13, 358);
            this.pnlBotoes.Name = "pnlBotoes";
            this.pnlBotoes.Size = new System.Drawing.Size(732, 32);
            this.pnlBotoes.TabIndex = 3;
            this.pnlBotoes.WrapContents = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(648, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(81, 26);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(561, 3);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(81, 26);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // LojaForm
            // 
            this.AcceptButton = this.btnGuardar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(758, 403);
            this.Controls.Add(this.tlpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(774, 442);
            this.Name = "LojaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Loja";
            this.Load += new System.EventHandler(this.LojaForm_Load);
            this.tlpMain.ResumeLayout(false);
            this.tlpMain.PerformLayout();
            this.grpIdentificacao.ResumeLayout(false);
            this.tlpIdentificacao.ResumeLayout(false);
            this.tlpIdentificacao.PerformLayout();
            this.grpContato.ResumeLayout(false);
            this.tlpContato.ResumeLayout(false);
            this.tlpContato.PerformLayout();
            this.grpEndereco.ResumeLayout(false);
            this.tlpEndereco.ResumeLayout(false);
            this.tlpEndereco.PerformLayout();
            this.pnlBotoes.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}


