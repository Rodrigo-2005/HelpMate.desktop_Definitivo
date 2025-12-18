using System;
using System.ComponentModel;            
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

using HelpMateApp.UI;                   

namespace HelpMate.desktop
{
    public partial class FormUsuario : BaseForm
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=HelpMateDB;Trusted_Connection=True;";

        private string currentUserId;

        private string pendingAttachmentPath = null;
        private string pendingAttachmentOriginalName = null;

        

        public FormUsuario(string userId)
        {
            InitializeComponent();
            currentUserId = userId;
            AfterInitStyling();
        }

        public FormUsuario()
        {
            InitializeComponent();
            currentUserId = SessaoUsuario.CurrentUserId;
            AfterInitStyling();
        }

        
        private void AfterInitStyling()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            
            var pnlMain = this.Controls.OfType<Panel>()
                .FirstOrDefault(p => p.Name.Equals("pnlMain", StringComparison.OrdinalIgnoreCase));
            if (pnlMain == null)
            {
                
                pnlMain = this.Controls.OfType<Panel>().FirstOrDefault(p => p.Visible);
            }
            if (pnlMain != null) pnlMain.Tag = "surface";

            
            TryTag(btnEnviarChamado, "primary");
            TryTag(btnReabrirChamado, "primary");
            TryTag(btnMarcarComoLida, "primary");
            TryTag(btnVerNotificacao, null); 
            TryTag(btnAnexarArquivo, null);  
            TryTag(btnAvaliarChamado, null); 
            TryTag(btnRefresh, null);        
            TryTag(btnLogout, "ghost");

            
            if (btnEnviarChamado != null) this.AcceptButton = btnEnviarChamado;
            if (btnLogout != null) this.CancelButton = btnLogout;

            
            if (cmbPrioridade != null) cmbPrioridade.FlatStyle = FlatStyle.Flat;
            if (cmbCategoria != null) cmbCategoria.FlatStyle = FlatStyle.Flat;

            
            if (dgvMeusChamados != null)
            {
                dgvMeusChamados.RowHeadersVisible = false;
                dgvMeusChamados.AllowUserToAddRows = false;
                dgvMeusChamados.AllowUserToDeleteRows = false;
                dgvMeusChamados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMeusChamados.MultiSelect = false;
            }
            if (dgvNotificacoes != null)
            {
                dgvNotificacoes.RowHeadersVisible = false;
                dgvNotificacoes.AllowUserToAddRows = false;
                dgvNotificacoes.AllowUserToDeleteRows = false;
                dgvNotificacoes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNotificacoes.MultiSelect = false;
            }
        }

        private static void TryTag(Button b, string tag)
        {
            if (b == null) return;
            if (!string.IsNullOrEmpty(tag)) b.Tag = tag;
        }

        

        private void FormUsuario_Load(object sender, EventArgs e)
        {
           
            if (cmbPrioridade != null)
            {
                cmbPrioridade.Items.Clear();
                cmbPrioridade.Items.Add("Baixa");
                cmbPrioridade.Items.Add("Média");
                cmbPrioridade.Items.Add("Alta");
                cmbPrioridade.Items.Add("Crítica");
                cmbPrioridade.SelectedIndex = 1; 
            }

            LoadCategorias();
            LoadMeusChamados();
            LoadNotificacoes();

            if (btnVerNotificacao != null) btnVerNotificacao.Enabled = false;
            if (btnMarcarComoLida != null) btnMarcarComoLida.Enabled = false;
            if (btnReabrirChamado != null) btnReabrirChamado.Enabled = false;

            
            if (dgvMeusChamados != null)
                dgvMeusChamados.SelectionChanged += dgvMeusChamados_SelectionChanged;
            if (dgvNotificacoes != null)
                dgvNotificacoes.SelectionChanged += dgvNotificacoes_SelectionChanged;
        }

        private void LoadCategorias()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT ID_Categoria, Nome_Categoria FROM Categorias WHERE Ativa = 1 ORDER BY Nome_Categoria";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cmbCategoria.DisplayMember = "Nome_Categoria";
                        cmbCategoria.ValueMember = "ID_Categoria";
                        cmbCategoria.DataSource = dt;

                        if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnviarChamado_Click(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text.Trim();
            string descricao = txtDescricao.Text.Trim();
            int idCategoria = cmbCategoria.SelectedValue != null ? Convert.ToInt32(cmbCategoria.SelectedValue) : 0;
            string prioridade = cmbPrioridade.SelectedItem?.ToString() ?? "Média";

            if (string.IsNullOrEmpty(titulo))
            {
                MessageBox.Show("Informe o título do chamado.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sqlInsertChamado = @"
                        INSERT INTO Chamados (ID_Usuario, ID_Categoria, Prioridade, Titulo, Descricao)
                        VALUES (@ID_Usuario, @ID_Categoria, @Prioridade, @Titulo, @Descricao);
                        SELECT SCOPE_IDENTITY();
                    ";

                    int newChamadoId;
                    using (SqlCommand cmd = new SqlCommand(sqlInsertChamado, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID_Usuario", currentUserId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@ID_Categoria", idCategoria);
                        cmd.Parameters.AddWithValue("@Prioridade", prioridade);
                        cmd.Parameters.AddWithValue("@Titulo", titulo);
                        cmd.Parameters.AddWithValue("@Descricao", descricao);

                        object o = cmd.ExecuteScalar();
                        newChamadoId = Convert.ToInt32(o);
                    }

                    
                    if (!string.IsNullOrEmpty(pendingAttachmentPath) && File.Exists(pendingAttachmentPath))
                    {
                        string anexosFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Anexos");
                        if (!Directory.Exists(anexosFolder)) Directory.CreateDirectory(anexosFolder);

                        string ext = Path.GetExtension(pendingAttachmentPath);
                        string uniqueName = Guid.NewGuid().ToString("N") + ext;
                        string destPath = Path.Combine(anexosFolder, uniqueName);

                        File.Copy(pendingAttachmentPath, destPath);

                        string sqlInsertArquivo = @"
                            INSERT INTO ArquivosChamado (ID_Chamado, NomeArquivoOriginal, NomeArquivoSalvo, CaminhoArquivo, TamanhoBytes, ContentType)
                            VALUES (@idChamado, @nomeOriginal, @nomeSalvo, @caminho, @tamanho, @contentType);
                        ";

                        FileInfo fi = new FileInfo(destPath);
                        string contentType = GetContentType(pendingAttachmentOriginalName);

                        using (SqlCommand cmd2 = new SqlCommand(sqlInsertArquivo, conn))
                        {
                            cmd2.Parameters.AddWithValue("@idChamado", newChamadoId);
                            cmd2.Parameters.AddWithValue("@nomeOriginal", pendingAttachmentOriginalName ?? Path.GetFileName(destPath));
                            cmd2.Parameters.AddWithValue("@nomeSalvo", uniqueName);
                            cmd2.Parameters.AddWithValue("@caminho", destPath);
                            cmd2.Parameters.AddWithValue("@tamanho", fi.Length);
                            cmd2.Parameters.AddWithValue("@contentType", (object)contentType ?? DBNull.Value);
                            cmd2.ExecuteNonQuery();
                        }

                        pendingAttachmentPath = null;
                        pendingAttachmentOriginalName = null;
                        if (lblAnexoSelecionado != null) lblAnexoSelecionado.Text = "Nenhum arquivo selecionado";
                    }

                    MessageBox.Show("Chamado criado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    txtTitulo.Clear();
                    txtDescricao.Clear();
                    if (cmbPrioridade.Items.Count > 0) cmbPrioridade.SelectedIndex = 1;
                    if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;

                    LoadMeusChamados();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao criar chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetContentType(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return null;
            string ext = Path.GetExtension(fileName).ToLowerInvariant();
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".txt": return "text/plain";
                default: return null;
            }
        }

        private void LoadMeusChamados()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT ID_Chamado, Titulo, Prioridade, Status, Data_Abertura
                        FROM Chamados
                        WHERE ID_Usuario = @ID_Usuario
                        ORDER BY Data_Abertura DESC;
                    ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID_Usuario", currentUserId ?? (object)DBNull.Value);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMeusChamados.DataSource = dt;

                            
                            dgvMeusChamados.ClearSelection();

                            if (dgvMeusChamados.Columns["ID_Chamado"] != null) dgvMeusChamados.Columns["ID_Chamado"].HeaderText = "ID";
                            if (dgvMeusChamados.Columns["Titulo"] != null) dgvMeusChamados.Columns["Titulo"].HeaderText = "Título";
                            if (dgvMeusChamados.Columns["Prioridade"] != null) dgvMeusChamados.Columns["Prioridade"].HeaderText = "Prioridade";
                            if (dgvMeusChamados.Columns["Status"] != null) dgvMeusChamados.Columns["Status"].HeaderText = "Status";
                            if (dgvMeusChamados.Columns["Data_Abertura"] != null) dgvMeusChamados.Columns["Data_Abertura"].HeaderText = "Abertura";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar chamados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMeusChamados();
            LoadNotificacoes();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            var login = new LoginForm();
            login.Show();
        }

        
        private void LoadNotificacoes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT ID_Notificacao, Mensagem, Data_Envio AS DataEnvio, Lida
                        FROM Notificacoes
                        WHERE ID_Usuario = @idUsuario
                        ORDER BY Data_Envio DESC;
                    ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idUsuario", currentUserId ?? SessaoUsuario.CurrentUserId);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvNotificacoes.DataSource = dt;

                            if (dgvNotificacoes.Columns["ID_Notificacao"] != null) dgvNotificacoes.Columns["ID_Notificacao"].HeaderText = "ID";
                            if (dgvNotificacoes.Columns["Mensagem"] != null) dgvNotificacoes.Columns["Mensagem"].HeaderText = "Mensagem";
                            if (dgvNotificacoes.Columns["DataEnvio"] != null) dgvNotificacoes.Columns["DataEnvio"].HeaderText = "Data";
                            if (dgvNotificacoes.Columns["Lida"] != null) dgvNotificacoes.Columns["Lida"].HeaderText = "Lida";

                            if (dgvNotificacoes.Columns["Mensagem"] != null)
                                dgvNotificacoes.Columns["Mensagem"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar notificações: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedNotificacaoId()
        {
            int id = -1;
            try
            {
                if (dgvNotificacoes == null) return -1;

                if (dgvNotificacoes.SelectedRows != null && dgvNotificacoes.SelectedRows.Count > 0)
                {
                    var val = dgvNotificacoes.SelectedRows[0].Cells["ID_Notificacao"]?.Value;
                    if (val != null) int.TryParse(val.ToString(), out id);
                }
                else if (dgvNotificacoes.CurrentRow != null && dgvNotificacoes.CurrentRow.Cells["ID_Notificacao"] != null)
                {
                    var val = dgvNotificacoes.CurrentRow.Cells["ID_Notificacao"].Value;
                    if (val != null) int.TryParse(val.ToString(), out id);
                }
            }
            catch { id = -1; }
            return id;
        }

        private void dgvNotificacoes_SelectionChanged(object sender, EventArgs e)
        {
            int id = GetSelectedNotificacaoId();
            if (btnVerNotificacao != null) btnVerNotificacao.Enabled = id > 0;
            if (btnMarcarComoLida != null) btnMarcarComoLida.Enabled = id > 0;
        }

        private void btnVerNotificacao_Click(object sender, EventArgs e)
        {
            int id = GetSelectedNotificacaoId();
            if (id <= 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Mensagem, Data_Envio, Lida FROM Notificacoes WHERE ID_Notificacao = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string msg = reader["Mensagem"]?.ToString();
                                DateTime data = reader["Data_Envio"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["Data_Envio"]);
                                bool lida = reader["Lida"] != DBNull.Value && Convert.ToBoolean(reader["Lida"]);
                                var status = lida ? "Lida" : "Nova";
                                MessageBox.Show($"[{status}] {data:G}\n\n{msg}", "Detalhe da Notificação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }

                    
                    using (SqlCommand cmdUpd = new SqlCommand("UPDATE Notificacoes SET Lida = 1 WHERE ID_Notificacao = @id", conn))
                    {
                        cmdUpd.Parameters.AddWithValue("@id", id);
                        cmdUpd.ExecuteNonQuery();
                    }
                }

                LoadNotificacoes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao ler notificação: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarcarComoLida_Click(object sender, EventArgs e)
        {
            int id = GetSelectedNotificacaoId();
            if (id <= 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE Notificacoes SET Lida = 1 WHERE ID_Notificacao = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Notificação marcada como lida.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadNotificacoes();
                        }
                        else
                        {
                            MessageBox.Show("Não foi possível atualizar a notificação.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao marcar notificação: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnAnexarArquivo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecione um arquivo para anexar";
                ofd.Multiselect = false;
                ofd.Filter = "Arquivos suportados (*.pdf;*.jpg;*.jpeg;*.png;*.docx;*.xlsx;*.txt)|*.pdf;*.jpg;*.jpeg;*.png;*.docx;*.xlsx;*.txt|Todos os arquivos (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(ofd.FileName).ToLowerInvariant();
                    string[] allowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png", ".docx", ".xlsx", ".txt" };
                    long maxFileSizeBytes = 10L * 1024L * 1024L; // 10 MB

                    if (Array.IndexOf(allowedExtensions, ext) < 0)
                    {
                        MessageBox.Show("Tipo de arquivo não permitido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    FileInfo fi = new FileInfo(ofd.FileName);
                    if (fi.Length > maxFileSizeBytes)
                    {
                        MessageBox.Show("Arquivo muito grande. Limite: 10 MB.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    pendingAttachmentPath = ofd.FileName;
                    pendingAttachmentOriginalName = Path.GetFileName(ofd.FileName);
                    if (lblAnexoSelecionado != null) lblAnexoSelecionado.Text = pendingAttachmentOriginalName;
                }
            }
        }

        
        private void btnAvaliarChamado_Click(object sender, EventArgs e)
        {
            int idChamado = GetSelectedChamadoIdUsuario();
            if (idChamado <= 0)
            {
                MessageBox.Show("Selecione um chamado para avaliar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Status FROM Chamados WHERE ID_Chamado = @idChamado";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idChamado", idChamado);
                        object o = cmd.ExecuteScalar();
                        if (o == null)
                        {
                            MessageBox.Show("Chamado não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        string status = o.ToString();
                        if (!status.Equals("Finalizado", StringComparison.OrdinalIgnoreCase))
                        {
                            var resp = MessageBox.Show("Este chamado ainda não está finalizado. Deseja avaliar mesmo assim?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (resp != DialogResult.Yes) return;
                        }
                    }
                }

                using (var frm = new FormAvaliacao(idChamado, connectionString, currentUserId))
                {
                    var dr = frm.ShowDialog();
                    if (dr == DialogResult.OK)
                    {
                        LoadMeusChamados();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao preparar avaliação: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedChamadoIdUsuario()
        {
            try
            {
                int id = -1;
                if (dgvMeusChamados == null) return -1;

                if (dgvMeusChamados.SelectedRows != null && dgvMeusChamados.SelectedRows.Count > 0)
                {
                    var val = dgvMeusChamados.SelectedRows[0].Cells["ID_Chamado"]?.Value;
                    if (val != null) int.TryParse(val.ToString(), out id);
                }
                else if (dgvMeusChamados.CurrentRow != null && dgvMeusChamados.CurrentRow.Cells["ID_Chamado"] != null)
                {
                    var val = dgvMeusChamados.CurrentRow.Cells["ID_Chamado"].Value;
                    if (val != null) int.TryParse(val.ToString(), out id);
                }
                return id;
            }
            catch
            {
                return -1;
            }
        }

        
        private void btnReabrirChamado_Click(object sender, EventArgs e)
        {
            int idChamado = GetSelectedChamadoIdUsuario();
            if (idChamado <= 0)
            {
                MessageBox.Show("Selecione um chamado para reabrir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string motivo = Prompt.ShowDialog("Explique por que está reabrindo este chamado (máx 1000 caracteres):", "Reabrir Chamado");
            if (motivo == null) return; 
            if (motivo.Length > 1000) motivo = motivo.Substring(0, 1000);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    
                    string sqlUpdate = @"
                UPDATE Chamados
                SET Status = @status,
                    Data_Reabertura = GETDATE(),
                    Reaberto_Por = @reabertoPor,
                    Motivo_Reabertura = @motivo,
                    Agente_Responsavel = NULL,       -- libera o chamado novamente
                    Data_Atualizacao = GETDATE()
                WHERE ID_Chamado = @idChamado;
            ";

                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", "Reaberto");
                        cmd.Parameters.AddWithValue("@reabertoPor", currentUserId ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@motivo", motivo);
                        cmd.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd.ExecuteNonQuery();
                    }

                    
                    string sqlHist = @"
                INSERT INTO AtualizacoesChamado (ID_Chamado, Autor, Mensagem)
                VALUES (@idChamado, @autor, @mensagem);
            ";
                    using (SqlCommand cmd2 = new SqlCommand(sqlHist, conn))
                    {
                        string mensagem = $"Chamado reaberto pelo usuário {currentUserId}. Motivo: {motivo}";
                        cmd2.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd2.Parameters.AddWithValue("@autor", currentUserId ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@mensagem", mensagem);
                        cmd2.ExecuteNonQuery();
                    }

                    
                    string msg = $"Chamado #{idChamado} foi REABERTO pelo usuário. Motivo: {(motivo.Length > 100 ? motivo.Substring(0, 100) + "..." : motivo)}";

                    string sqlNotifAll = @"
    INSERT INTO Notificacoes (ID_Usuario, Mensagem)
    SELECT u.ID_Usuario, @mensagem
    FROM Usuarios u
    WHERE EXISTS (
        SELECT 1 FROM Agentes a 
        WHERE a.Status_Ativo = 1
    );
";
                    using (SqlCommand cmd5 = new SqlCommand(sqlNotifAll, conn))
                    {
                        cmd5.Parameters.AddWithValue("@mensagem", msg);
                        cmd5.ExecuteNonQuery();
                    }


                }

                MessageBox.Show("Chamado reaberto com sucesso! Um agente será notificado e poderá reassumir o atendimento.",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMeusChamados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao reabrir chamado: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvMeusChamados_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                int id = GetSelectedChamadoIdUsuario();
                if (btnReabrirChamado != null) btnReabrirChamado.Enabled = false;

                if (id > 0 && dgvMeusChamados.Columns.Contains("Status") &&
                    dgvMeusChamados.SelectedRows != null && dgvMeusChamados.SelectedRows.Count > 0)
                {
                    var cell = dgvMeusChamados.SelectedRows[0].Cells["Status"];
                    if (cell != null)
                    {
                        string status = cell.Value?.ToString() ?? "";
                        if (btnReabrirChamado != null)
                            btnReabrirChamado.Enabled = status.Equals("Finalizado", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch
            {
                if (btnReabrirChamado != null) btnReabrirChamado.Enabled = false;
            }
        }
    }
}