using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


using HelpMateApp.UI;             
using HelpMateApp.UI.Theming;     

namespace HelpMate.desktop
{
    public partial class FormAdmin : BaseForm
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=HelpMateDB;Trusted_Connection=True;";
        private int selectedAgentId = -1;

        public FormAdmin()
        {
            InitializeComponent();
            TagUiForTheme();
        }

        public FormAdmin(string userId) : this()
        {
            if (!string.IsNullOrEmpty(userId))
            {
                this.Text = "Painel do Administrador - " + userId;
            }
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            
            AppStyle.Apply(this);

            
            if (btnAdicionar != null) this.AcceptButton = btnAdicionar;
            if (btnLogoutAdmin != null) this.CancelButton = btnLogoutAdmin;

            
            cmbNivelAcesso.Items.Clear();
            cmbNivelAcesso.Items.Add("Atendente");
            cmbNivelAcesso.Items.Add("Supervisor");
            cmbNivelAcesso.Items.Add("Administrador");
            cmbNivelAcesso.SelectedIndex = 0;

            btnAtualizar.Enabled = false;
            btnDesativar.Enabled = false;

            
            if (dgvAgentes != null)
            {
                dgvAgentes.SelectionChanged -= dgvAgentes_SelectionChanged;
                dgvAgentes.SelectionChanged += dgvAgentes_SelectionChanged;
            }

            LoadAgentes();
        }

        
        private void TagUiForTheme()
        {
            
            Panel mainPanel = null;
            foreach (Control c in this.Controls)
            {
                var p = c as Panel;
                if (p != null) { mainPanel = p; break; }
            }
            if (mainPanel != null && (mainPanel.Tag == null || mainPanel.Tag.ToString() == ""))
                mainPanel.Tag = "surface";

            
            if (btnAdicionar != null) btnAdicionar.Tag = "primary";
            if (btnAtualizar != null) btnAtualizar.Tag = "primary";
            if (btnDesativar != null) btnDesativar.Tag = "ghost";        
            if (btnRefreshAdmin != null) btnRefreshAdmin.Tag = "ghost";
            if (btnGerenciarCategorias != null) btnGerenciarCategorias.Tag = "ghost";
            if (btnTemplates != null) btnTemplates.Tag = "ghost";
            if (btnExportarCSV != null) btnExportarCSV.Tag = "ghost";
            if (btnGerarRelatorio != null) btnGerarRelatorio.Tag = "primary";
            if (btnLogoutAdmin != null) btnLogoutAdmin.Tag = "ghost";
        }

        
        private void LoadAgentes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT ID_Agente, Nome, Email, Telefone, Status_Ativo, Nivel_Acesso FROM Agentes ORDER BY Nome";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvAgentes.DataSource = dt;

                        if (dgvAgentes.Columns["ID_Agente"] != null) dgvAgentes.Columns["ID_Agente"].HeaderText = "ID";
                        if (dgvAgentes.Columns["Nome"] != null) dgvAgentes.Columns["Nome"].HeaderText = "Nome";
                        if (dgvAgentes.Columns["Email"] != null) dgvAgentes.Columns["Email"].HeaderText = "Email";
                        if (dgvAgentes.Columns["Telefone"] != null) dgvAgentes.Columns["Telefone"].HeaderText = "Telefone";
                        if (dgvAgentes.Columns["Status_Ativo"] != null) dgvAgentes.Columns["Status_Ativo"].HeaderText = "Ativo";
                        if (dgvAgentes.Columns["Nivel_Acesso"] != null) dgvAgentes.Columns["Nivel_Acesso"].HeaderText = "Nível";

                        
                        if (dgvAgentes.Columns["Nome"] != null)
                            dgvAgentes.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        if (dgvAgentes.Columns["Email"] != null)
                            dgvAgentes.Columns["Email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                        dgvAgentes.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar agentes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefone = txtTelefone.Text.Trim();
            bool ativo = chkAtivo.Checked;
            string nivel = cmbNivelAcesso.SelectedItem?.ToString() ?? "Atendente";

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Nome e Email são obrigatórios.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO Agentes (Nome, Email, Telefone, Status_Ativo, Nivel_Acesso)
                        VALUES (@nome, @email, @telefone, @ativo, @nivel);
                    ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@telefone", telefone);
                        cmd.Parameters.AddWithValue("@ativo", ativo ? 1 : 0);
                        cmd.Parameters.AddWithValue("@nivel", nivel);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Agente cadastrado com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAgentForm();
                LoadAgentes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar agente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (selectedAgentId <= 0)
            {
                MessageBox.Show("Selecione um agente para atualizar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefone = txtTelefone.Text.Trim();
            bool ativo = chkAtivo.Checked;
            string nivel = cmbNivelAcesso.SelectedItem?.ToString() ?? "Atendente";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        UPDATE Agentes
                        SET Nome = @nome, Email = @email, Telefone = @telefone, Status_Ativo = @ativo, Nivel_Acesso = @nivel
                        WHERE ID_Agente = @id;
                    ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@telefone", telefone);
                        cmd.Parameters.AddWithValue("@ativo", ativo ? 1 : 0);
                        cmd.Parameters.AddWithValue("@nivel", nivel);
                        cmd.Parameters.AddWithValue("@id", selectedAgentId);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Agente atualizado.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Nenhuma linha atualizada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                ClearAgentForm();
                LoadAgentes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar agente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAgentes_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvAgentes.SelectedRows != null && dgvAgentes.SelectedRows.Count > 0)
                {
                    var row = dgvAgentes.SelectedRows[0];
                    selectedAgentId = Convert.ToInt32(row.Cells["ID_Agente"].Value);
                    txtNome.Text = row.Cells["Nome"].Value?.ToString();
                    txtEmail.Text = row.Cells["Email"].Value?.ToString();
                    txtTelefone.Text = row.Cells["Telefone"].Value?.ToString();

                    bool ativo = false;
                    if (row.Cells["Status_Ativo"].Value != DBNull.Value)
                        ativo = Convert.ToBoolean(row.Cells["Status_Ativo"].Value);
                    chkAtivo.Checked = ativo;

                    string nivel = row.Cells["Nivel_Acesso"].Value?.ToString();
                    if (!string.IsNullOrEmpty(nivel))
                    {
                        int idx = cmbNivelAcesso.FindStringExact(nivel);
                        if (idx >= 0) cmbNivelAcesso.SelectedIndex = idx;
                    }

                    btnAtualizar.Enabled = true;
                    btnDesativar.Enabled = true;
                }
                else
                {
                    ClearAgentForm();
                }
            }
            catch
            {
                ClearAgentForm();
            }
        }

        private void btnRefreshAdmin_Click(object sender, EventArgs e)
        {
            LoadAgentes();
        }

        private void btnLogoutAdmin_Click(object sender, EventArgs e)
        {
            SessaoUsuario.ClearSession();
            this.Close();
            var login = new LoginForm();
            login.Show();
        }

        private void ClearAgentForm()
        {
            selectedAgentId = -1;
            txtNome.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            chkAtivo.Checked = true;
            cmbNivelAcesso.SelectedIndex = 0;
            btnAtualizar.Enabled = false;
            btnDesativar.Enabled = false;
        }

        private void btnGerenciarCategorias_Click(object sender, EventArgs e)
        {
            try
            {
                using (var fc = new FormCategorias())
                {
                    fc.StartPosition = FormStartPosition.CenterParent;
                    fc.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir o gerenciador de categorias: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemplates_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new FormTemplates())
                {
                    form.StartPosition = FormStartPosition.CenterParent;
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir templates: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DesativarAgente(string idAgente)
        {
            if (string.IsNullOrEmpty(idAgente))
            {
                MessageBox.Show("ID do agente inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resp = MessageBox.Show(
                $"Deseja realmente desativar o agente {idAgente}?\nEle não poderá mais fazer login enquanto estiver inativo.",
                "Confirmar desativação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Agentes SET Status_Ativo = 0 WHERE ID_Agente = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idAgente);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Agente desativado com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAgentes();
                        }
                        else
                        {
                            MessageBox.Show("Agente não encontrado ou já desativado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao desativar agente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesativar_Click(object sender, EventArgs e)
        {
            if (dgvAgentes.SelectedRows == null || dgvAgentes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um agente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var id = dgvAgentes.SelectedRows[0].Cells["ID_Agente"].Value?.ToString();
            DesativarAgente(id);
        }

        
        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT 
                            C.Status,
                            C.Prioridade,
                            Cat.Nome_Categoria AS Categoria,
                            COUNT(*) AS TotalChamados,
                            AVG(DATEDIFF(HOUR, C.Data_Abertura, C.Data_Encerramento)) AS TempoMedioHoras
                        FROM Chamados C
                        LEFT JOIN Categorias Cat ON C.ID_Categoria = Cat.ID_Categoria
                        GROUP BY C.Status, C.Prioridade, Cat.Nome_Categoria
                        ORDER BY C.Status, C.Prioridade;
                    ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvRelatorios.DataSource = dt;

                        if (dgvRelatorios.Columns["Status"] != null)
                            dgvRelatorios.Columns["Status"].HeaderText = "Status";
                        if (dgvRelatorios.Columns["Prioridade"] != null)
                            dgvRelatorios.Columns["Prioridade"].HeaderText = "Prioridade";
                        if (dgvRelatorios.Columns["Categoria"] != null)
                            dgvRelatorios.Columns["Categoria"].HeaderText = "Categoria";
                        if (dgvRelatorios.Columns["TotalChamados"] != null)
                            dgvRelatorios.Columns["TotalChamados"].HeaderText = "Qtd Chamados";
                        if (dgvRelatorios.Columns["TempoMedioHoras"] != null)
                            dgvRelatorios.Columns["TempoMedioHoras"].HeaderText = "Tempo Médio (h)";

                        if (dgvRelatorios.Columns["Categoria"] != null)
                            dgvRelatorios.Columns["Categoria"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }

                    MessageBox.Show("Relatório gerado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarCSV_Click(object sender, EventArgs e)
        {
            if (dgvRelatorios == null || dgvRelatorios.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum dado para exportar. Gere o relatório primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Arquivos CSV (*.csv)|*.csv";
                sfd.Title = "Salvar Relatório";
                sfd.FileName = "Relatorio_HelpMate.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            
                            for (int i = 0; i < dgvRelatorios.Columns.Count; i++)
                            {
                                sw.Write(dgvRelatorios.Columns[i].HeaderText);
                                if (i < dgvRelatorios.Columns.Count - 1) sw.Write(";");
                            }
                            sw.WriteLine();

                           
                            foreach (DataGridViewRow row in dgvRelatorios.Rows)
                            {
                                if (row.IsNewRow) continue;
                                for (int i = 0; i < dgvRelatorios.Columns.Count; i++)
                                {
                                    var val = row.Cells[i].Value?.ToString()?.Replace(";", ",");
                                    sw.Write(val);
                                    if (i < dgvRelatorios.Columns.Count - 1) sw.Write(";");
                                }
                                sw.WriteLine();
                            }
                        }

                        MessageBox.Show("Relatório exportado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao exportar CSV: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }
    }
}