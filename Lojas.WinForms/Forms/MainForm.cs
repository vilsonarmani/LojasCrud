using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Lojas.Contracts.DataTransferObjects;
using Lojas.Contracts.Enums;
using Lojas.Contracts.Requests;
using Lojas.Contracts.Services;
using Lojas.WinForms.Presentation;

namespace Lojas.WinForms.Forms
{
    public partial class MainForm : Form
    {
        private readonly ILojaAppService _lojaAppService;

        public MainForm(ILojaAppService lojaAppService)
        {
            _lojaAppService = lojaAppService;
            InitializeComponent();
            ConfigureStatusFilter();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CarregarLojas();
        }

        private void ConfigureStatusFilter()
        {
            cmbStatus.DisplayMember = "Descricao";
            cmbStatus.ValueMember = "Valor";
            cmbStatus.DataSource = new List<StatusFiltroItem>
            {
                new StatusFiltroItem { Descricao = "Todos", Valor = StatusLojaFiltro.Todos },
                new StatusFiltroItem { Descricao = "Ativos", Valor = StatusLojaFiltro.Ativos },
                new StatusFiltroItem { Descricao = "Inativos", Valor = StatusLojaFiltro.Inativos }
            };
        }

        private void CarregarLojas()
        {
            try
            {
                var filtro = new LojaFiltroRequest
                {
                    TextoPesquisa = txtPesquisa.Text,
                    Status = cmbStatus.SelectedValue is StatusLojaFiltro
                        ? (StatusLojaFiltro)cmbStatus.SelectedValue
                        : StatusLojaFiltro.Todos
                };

                dgvLojas.DataSource = _lojaAppService.Listar(filtro);
                lblTotalRegistros.Text = string.Format("Total de lojas: {0}", dgvLojas.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível carregar a lista de lojas." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Lojas CRUD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? ObterLojaSelecionada()
        {
            if (dgvLojas.CurrentRow == null || dgvLojas.CurrentRow.DataBoundItem == null)
            {
                return null;
            }

            var item = dgvLojas.CurrentRow.DataBoundItem as LojaListItemDto;
            return item != null ? (int?)item.Id : null;
        }

        private void AbrirFormularioEdicao(int? lojaId)
        {
            using (var form = new LojaForm(_lojaAppService, lojaId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    CarregarLojas();
                }
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            AbrirFormularioEdicao(null);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var lojaId = ObterLojaSelecionada();
            if (!lojaId.HasValue)
            {
                MessageBox.Show("Selecione uma loja para editar.", "Lojas CRUD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AbrirFormularioEdicao(lojaId.Value);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var lojaId = ObterLojaSelecionada();
            if (!lojaId.HasValue)
            {
                MessageBox.Show("Selecione uma loja para eliminar.", "Lojas CRUD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = dgvLojas.CurrentRow.DataBoundItem as LojaListItemDto;
            var descricao = item != null ? item.NomeFantasia : "a loja selecionada";

            if (MessageBox.Show(
                    string.Format("Confirma a eliminação de \"{0}\"?", descricao),
                    "Confirmar eliminação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _lojaAppService.Excluir(lojaId.Value);
                MessageBox.Show("Loja eliminada com sucesso.", "Lojas CRUD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarLojas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Não foi possível eliminar a loja." + Environment.NewLine + Environment.NewLine + ex.Message,
                    "Lojas CRUD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarLojas();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvLojas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditar_Click(sender, EventArgs.Empty);
            }
        }

        private void txtPesquisa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                CarregarLojas();
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                CarregarLojas();
            }
        }
    }
}
