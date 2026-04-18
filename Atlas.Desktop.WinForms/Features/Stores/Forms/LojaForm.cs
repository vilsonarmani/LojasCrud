using System;
using System.ComponentModel;
using System.Windows.Forms;
using Atlas.Contracts.Stores.DataTransferObjects;
using Atlas.Contracts.Exceptions;
using Atlas.Contracts.Stores.Requests;
using Atlas.Contracts.Stores.Services;
using Atlas.Domain.Stores.Validation;

namespace Atlas.Desktop.WinForms.Features.Stores.Forms
{
    public partial class LojaForm : Form
    {
        private readonly ILojaAppService _lojaAppService;
        private readonly int? _lojaId;

        public LojaForm()
            : this(null, null)
        {
        }

        public LojaForm(ILojaAppService lojaAppService, int? lojaId)
        {
            _lojaAppService = lojaAppService;
            _lojaId = lojaId;

            InitializeComponent();
            MontarLayout();
            ConfigureFieldLengths();
        }

        private void MontarLayout()
        {
            if (EmModoDesign())
            {
                return;
            }

            ConfigurarTabela(tlpIdentificacao);
            ConfigurarTabela(tlpContato);
            ConfigurarTabela(tlpEndereco);

            grpIdentificacao.AutoSize = false;
            grpContato.AutoSize = false;
            grpEndereco.AutoSize = false;

            txtCodigoLoja.Dock = DockStyle.Fill;
            txtNomeFantasia.Dock = DockStyle.Fill;
            txtRazaoSocial.Dock = DockStyle.Fill;
            txtCnpj.Dock = DockStyle.Fill;
            txtInscricaoEstadual.Dock = DockStyle.Fill;
            txtResponsavel.Dock = DockStyle.Fill;
            txtTelefone.Dock = DockStyle.Fill;
            txtEmail.Dock = DockStyle.Fill;
            txtEndereco.Dock = DockStyle.Fill;
            txtNumero.Dock = DockStyle.Fill;
            txtComplemento.Dock = DockStyle.Fill;
            txtBairro.Dock = DockStyle.Fill;
            txtCidade.Dock = DockStyle.Fill;
            txtEstado.Dock = DockStyle.Fill;

            txtCep.Dock = DockStyle.None;
            txtCep.Width = 160;
            txtCep.Anchor = AnchorStyles.Left;

            chkAtivo.AutoSize = true;
            chkAtivo.Anchor = AnchorStyles.Left;
            chkAtivo.Margin = new Padding(3);

            pnlBotoes.WrapContents = false;
            pnlBotoes.AutoSize = true;
            pnlBotoes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlBotoes.Padding = Padding.Empty;
            pnlBotoes.Margin = new Padding(3, 6, 3, 3);
        }

        private static void ConfigurarTabela(TableLayoutPanel tabela)
        {
            tabela.Dock = DockStyle.Fill;
            tabela.AutoSize = false;
            tabela.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tabela.Margin = Padding.Empty;
            tabela.Padding = Padding.Empty;
            tabela.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
        }

        private static bool EmModoDesign()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        private void LojaForm_Load(object sender, EventArgs e)
        {
            if (EmModoDesign())
            {
                return;
            }

            if (_lojaId.HasValue)
            {
                Text = "Editar Loja";
                CarregarLoja();
                return;
            }

            Text = "Nova Loja";
            chkAtivo.Checked = true;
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

        private void CarregarLoja()
        {
            if (_lojaAppService == null)
            {
                return;
            }

            var loja = _lojaAppService.ObterPorId(_lojaId.Value);
            if (loja == null)
            {
                MessageBox.Show("A loja selecionada nao foi encontrada.", "ATLAS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            PreencherCampos(loja);
        }

        private void PreencherCampos(LojaDto loja)
        {
            txtCodigoLoja.Text = loja.CodigoLoja;
            txtNomeFantasia.Text = loja.NomeFantasia;
            txtRazaoSocial.Text = loja.RazaoSocial;
            txtCnpj.Text = loja.Cnpj;
            txtInscricaoEstadual.Text = loja.InscricaoEstadual;
            txtTelefone.Text = loja.Telefone;
            txtEmail.Text = loja.Email;
            txtResponsavel.Text = loja.Responsavel;
            txtEndereco.Text = loja.Endereco;
            txtNumero.Text = loja.Numero;
            txtComplemento.Text = loja.Complemento;
            txtBairro.Text = loja.Bairro;
            txtCidade.Text = loja.Cidade;
            txtEstado.Text = loja.Estado;
            txtCep.Text = loja.Cep;
            chkAtivo.Checked = loja.Ativo;
        }

        private SalvarLojaRequest CriarRequest()
        {
            return new SalvarLojaRequest
            {
                Id = _lojaId.GetValueOrDefault(),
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lojaAppService == null)
                {
                    MessageBox.Show("O servico da aplicacao nao foi configurado.", "ATLAS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _lojaAppService.Salvar(CriarRequest());

                MessageBox.Show("Loja guardada com sucesso.", "ATLAS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessValidationException ex)
            {
                MessageBox.Show(
                    "Verifique os dados informados:" + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, ex.Errors),
                    "Validacao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nao foi possivel guardar a loja." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "ATLAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}


