using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


using HelpMateApp.UI;             
using HelpMateApp.UI.Theming;     

namespace HelpMate.desktop
{
    public partial class FormTemplates : BaseForm
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=HelpMateDB;Trusted_Connection=True;";
        private int selectedId = -1;

        public FormTemplates()
        {
            InitializeComponent();

            
            Text = "Templates de Resposta";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;

            
            if (btnSalvar != null) btnSalvar.Tag = "primary";
            if (btnNovo != null) btnNovo.Tag = "ghost";
            if (btnExcluir != null) btnExcluir.Tag = "ghost";
            if (btnSair != null) btnSair.Tag = "ghost";

            
            if (btnSalvar != null) this.AcceptButton = btnSalvar;
            if (btnSair != null) this.CancelButton = btnSair;

            
            AppStyle.Apply(this);

            
            if (dgvTemplates != null)
                dgvTemplates.SelectionChanged -= dgvTemplates_SelectionChanged;
                dgvTemplates.SelectionChanged += dgvTemplates_SelectionChanged;
        }

        private void FormTemplates_Load(object sender, EventArgs e)
        {
            LoadTemplates();
        }

        
        private void LoadTemplates()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT ID_Template, Titulo, Conteudo, Data_Criacao FROM TemplatesResposta ORDER BY Data_Criacao DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvTemplates.DataSource = dt;

                        
                        if (dgvTemplates.Columns["ID_Template"] != null)
                            dgvTemplates.Columns["ID_Template"].HeaderText = "ID";

                        if (dgvTemplates.Columns["Titulo"] != null)
                            dgvTemplates.Columns["Titulo"].HeaderText = "Título";

                        if (dgvTemplates.Columns["Conteudo"] != null)
                        {
                            dgvTemplates.Columns["Conteudo"].HeaderText = "Conteúdo";
                            dgvTemplates.Columns["Conteudo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        }

                        if (dgvTemplates.Columns["Data_Criacao"] != null)
                            dgvTemplates.Columns["Data_Criacao"].HeaderText = "Criado em";

                        
                        dgvTemplates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                        dgvTemplates.MultiSelect = false;

                        
                        dgvTemplates.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar templates: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnNovo_Click(object sender, EventArgs e)
        {
            selectedId = -1;
            txtTitulo.Clear();
            txtConteudo.Clear();
            txtTitulo.Focus();
            if (dgvTemplates != null) dgvTemplates.ClearSelection();
        }

        
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtConteudo.Text))
            {
                MessageBox.Show("Preencha título e conteúdo antes de salvar!", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql;

                    if (selectedId == -1)
                        sql = @"INSERT INTO TemplatesResposta (Titulo, Conteudo, Criado_Por, Data_Criacao)
                                VALUES (@t, @c, @p, GETDATE())";
                    else
                        sql = @"UPDATE TemplatesResposta SET Titulo=@t, Conteudo=@c WHERE ID_Template=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@t", txtTitulo.Text.Trim());
                        cmd.Parameters.AddWithValue("@c", txtConteudo.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", SessaoUsuario.CurrentUserId ?? "ADM001");
                        if (selectedId != -1)
                            cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Template salvo com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadTemplates();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar template: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void dgvTemplates_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvTemplates.SelectedRows != null && dgvTemplates.SelectedRows.Count > 0)
                {
                    var row = dgvTemplates.SelectedRows[0];
                    selectedId = Convert.ToInt32(row.Cells["ID_Template"].Value);
                    txtTitulo.Text = row.Cells["Titulo"]?.Value?.ToString() ?? "";
                    txtConteudo.Text = row.Cells["Conteudo"]?.Value?.ToString() ?? "";
                }
                else
                {
                    
                    selectedId = -1;
                    
                }
            }
            catch
            {
                
            }
        }

        
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Selecione um template para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resp = MessageBox.Show("Deseja realmente excluir este template?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "DELETE FROM TemplatesResposta WHERE ID_Template=@id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Template excluído com sucesso.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadTemplates();
                selectedId = -1;
                txtTitulo.Clear();
                txtConteudo.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir template: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnSair_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }
    }
}