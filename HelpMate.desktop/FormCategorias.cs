using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


using HelpMateApp.UI;             
using HelpMateApp.UI.Theming;     

namespace HelpMate.desktop
{
    public partial class FormCategorias : BaseForm
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=HelpMateDB;Trusted_Connection=True;";
        private int selectedCategoriaId = -1;

        public FormCategorias()
        {
            InitializeComponent();

            
            Text = "Gerenciar Categorias";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;

            
            if (btnAdicionarCategoria != null) btnAdicionarCategoria.Tag = "primary";
            if (btnAtualizarCategoria != null) btnAtualizarCategoria.Tag = "primary";
            if (btnDesativarCategoria != null) btnDesativarCategoria.Tag = "ghost";
            if (btnRefreshCategorias != null) btnRefreshCategorias.Tag = "ghost";

            
            if (btnAdicionarCategoria != null) this.AcceptButton = btnAdicionarCategoria;
            if (btnDesativarCategoria != null) this.CancelButton = btnDesativarCategoria;

            
            AppStyle.Apply(this);
        }

        private void FormCategorias_Load(object sender, EventArgs e)
        {
            if (btnAtualizarCategoria != null) btnAtualizarCategoria.Enabled = false;
            if (btnDesativarCategoria != null) btnDesativarCategoria.Enabled = false;
            if (chkCategoriaAtiva != null) chkCategoriaAtiva.Checked = true;

            LoadCategorias();
        }

        private void LoadCategorias()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT ID_Categoria, Nome_Categoria, Descricao, Ativa FROM Categorias ORDER BY Nome_Categoria";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCategorias.DataSource = dt;

                        if (dgvCategorias.Columns["ID_Categoria"] != null) dgvCategorias.Columns["ID_Categoria"].HeaderText = "ID";
                        if (dgvCategorias.Columns["Nome_Categoria"] != null) dgvCategorias.Columns["Nome_Categoria"].HeaderText = "Nome";
                        if (dgvCategorias.Columns["Descricao"] != null) dgvCategorias.Columns["Descricao"].HeaderText = "Descrição";
                        if (dgvCategorias.Columns["Ativa"] != null) dgvCategorias.Columns["Ativa"].HeaderText = "Ativa";
                        if (dgvCategorias.Columns["Descricao"] != null) dgvCategorias.Columns["Descricao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                        
                        dgvCategorias.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdicionarCategoria_Click(object sender, EventArgs e)
        {
            string nome = txtNomeCategoria.Text.Trim();
            string descricao = txtDescricaoCategoria.Text.Trim();
            bool ativa = chkCategoriaAtiva.Checked;

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Informe o nome da categoria.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNomeCategoria.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO Categorias (Nome_Categoria, Descricao, Ativa)
                        VALUES (@nome, @descricao, @ativa);
                    ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@descricao", (object)descricao ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ativa", ativa ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Categoria adicionada.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCategoriaForm();
                LoadCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao adicionar categoria: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCategorias_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvCategorias.SelectedRows != null && dgvCategorias.SelectedRows.Count > 0)
                {
                    var row = dgvCategorias.SelectedRows[0];
                    selectedCategoriaId = Convert.ToInt32(row.Cells["ID_Categoria"].Value);
                    txtNomeCategoria.Text = row.Cells["Nome_Categoria"].Value?.ToString();
                    txtDescricaoCategoria.Text = row.Cells["Descricao"].Value?.ToString();

                    bool ativa = false;
                    if (row.Cells["Ativa"].Value != DBNull.Value)
                        ativa = Convert.ToBoolean(row.Cells["Ativa"].Value);
                    chkCategoriaAtiva.Checked = ativa;

                    btnAtualizarCategoria.Enabled = true;
                    btnDesativarCategoria.Enabled = true;
                }
                else
                {
                    ClearCategoriaForm();
                }
            }
            catch
            {
                ClearCategoriaForm();
            }
        }

        private void btnAtualizarCategoria_Click(object sender, EventArgs e)
        {
            if (selectedCategoriaId <= 0)
            {
                MessageBox.Show("Selecione uma categoria para atualizar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nome = txtNomeCategoria.Text.Trim();
            string descricao = txtDescricaoCategoria.Text.Trim();
            bool ativa = chkCategoriaAtiva.Checked;

            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Informe o nome da categoria.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        UPDATE Categorias
                        SET Nome_Categoria = @nome, Descricao = @descricao, Ativa = @ativa
                        WHERE ID_Categoria = @id;
                    ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@descricao", (object)descricao ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ativa", ativa ? 1 : 0);
                        cmd.Parameters.AddWithValue("@id", selectedCategoriaId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Categoria atualizada.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCategoriaForm();
                LoadCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar categoria: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesativarCategoria_Click(object sender, EventArgs e)
        {
            if (selectedCategoriaId <= 0)
            {
                MessageBox.Show("Selecione uma categoria para ativar/desativar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sqlToggle = @"
                        UPDATE Categorias
                        SET Ativa = CASE WHEN Ativa = 1 THEN 0 ELSE 1 END
                        WHERE ID_Categoria = @id;
                    ";
                    using (SqlCommand cmd = new SqlCommand(sqlToggle, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedCategoriaId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ação executada com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCategoriaForm();
                LoadCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao ativar/desativar categoria: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefreshCategorias_Click(object sender, EventArgs e)
        {
            LoadCategorias();
        }

        private void ClearCategoriaForm()
        {
            selectedCategoriaId = -1;
            txtNomeCategoria.Clear();
            txtDescricaoCategoria.Clear();
            chkCategoriaAtiva.Checked = true;
            btnAtualizarCategoria.Enabled = false;
            btnDesativarCategoria.Enabled = false;

            
            if (dgvCategorias != null) dgvCategorias.ClearSelection();
        }

        private void dgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}