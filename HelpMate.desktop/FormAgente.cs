using HelpMateApp.UI;             
using HelpMateApp.UI.Theming;     
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using System.Linq;

namespace HelpMate.desktop
{
    public partial class FormAgente : BaseForm
    {
        private string pendingResponseAttachmentPath = null;
        private string pendingResponseAttachmentOriginalName = null;

        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=HelpMateDB;Trusted_Connection=True;";
        private string currentUserId;

        public FormAgente()
        {
            InitializeComponent();

            currentUserId = SessaoUsuario.CurrentUserId;

            
            TryTagButtons();
            TryTagPanels();
        }

        public FormAgente(string userId) : this()
        {
            if (!string.IsNullOrEmpty(userId)) currentUserId = userId;
        }

        private void FormAgente_Load(object sender, EventArgs e)
        {
            
            AppStyle.Apply(this);

            
            if (btnEnviarResposta != null) this.AcceptButton = btnEnviarResposta;
            if (btnLogoutAgente != null) this.CancelButton = btnLogoutAgente;

            if (cmbFiltroPrioridade == null || cmbFiltroCategoria == null || dgvChamadosAbertos == null)
            {
                MessageBox.Show("Controles não inicializados. Confira o Designer do FormAgente.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(currentUserId))
            {
                MessageBox.Show("ID do agente não definido. Volte para o login.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            
            cmbFiltroPrioridade.Items.Clear();
            cmbFiltroPrioridade.Items.AddRange(new object[] { "Todas", "Baixa", "Média", "Alta", "Crítica" });
            cmbFiltroPrioridade.SelectedIndex = 0;

            
            if (dgvChamadosAbertos != null)
            {
                dgvChamadosAbertos.SelectionChanged -= dgvChamadosAbertos_SelectionChanged;
                dgvChamadosAbertos.SelectionChanged += dgvChamadosAbertos_SelectionChanged;
            }
            if (cmbTemplates != null)
            {
                cmbTemplates.SelectedIndexChanged -= cmbTemplates_SelectedIndexChanged;
                cmbTemplates.SelectedIndexChanged += cmbTemplates_SelectedIndexChanged;
            }

            LoadCategoriasFiltro();
            LoadChamadosAbertos();
            LoadTemplates();

            btnEnviarResposta.Enabled = false;
            btnFinalizarChamado.Enabled = false;
            lblChamadoSelecionado.Text = "Chamado: -";
            if (lblAnexoResposta != null) lblAnexoResposta.Text = "Nenhum arquivo selecionado";
            this.Shown += (s, ev) => LoadTemplates();

        }

        

        private void TryTagButtons()
        {
            
            if (btnAssumirChamado != null) btnAssumirChamado.Tag = "primary";
            if (btnEnviarResposta != null) btnEnviarResposta.Tag = "primary";
            if (btnFinalizarChamado != null) btnFinalizarChamado.Tag = "primary";

            
            if (btnRefreshAgente != null) btnRefreshAgente.Tag = "ghost";
            if (btnDownloadAnexo != null) btnDownloadAnexo.Tag = "ghost";
            if (btnAnexarResposta != null) btnAnexarResposta.Tag = "ghost";
            if (btnLogoutAgente != null) btnLogoutAgente.Tag = "ghost";
        }

        private void TryTagPanels()
        {
            
            var mainPanel = this.Controls.OfType<Panel>().FirstOrDefault();
            if (mainPanel != null && (mainPanel.Tag == null || mainPanel.Tag.ToString() == ""))
                mainPanel.Tag = "surface";
        }

        

        private void LoadCategoriasFiltro()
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

                        
                        DataRow all = dt.NewRow();
                        all["ID_Categoria"] = 0;
                        all["Nome_Categoria"] = "Todas";
                        dt.Rows.InsertAt(all, 0);

                        cmbFiltroCategoria.DisplayMember = "Nome_Categoria";
                        cmbFiltroCategoria.ValueMember = "ID_Categoria";
                        cmbFiltroCategoria.DataSource = dt;
                        cmbFiltroCategoria.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar categorias: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChamadosAbertos()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                SELECT c.ID_Chamado, c.Titulo, c.Prioridade, c.Status, c.Data_Abertura,
                       u.Nome AS Usuario, cat.Nome_Categoria AS Categoria, 
                       c.ID_Usuario, c.Agente_Responsavel
                FROM Chamados c
                LEFT JOIN Usuarios u ON c.ID_Usuario = u.ID_Usuario
                LEFT JOIN Categorias cat ON c.ID_Categoria = cat.ID_Categoria
                WHERE 
                    (
                        c.Status IN ('Aberto', 'Reaberto', 'Escalonado')
                        OR (c.Status = 'Em andamento' AND c.Agente_Responsavel = @agenteResponsavel)
                    )
            ";

                    string prioridadeFiltro = cmbFiltroPrioridade.SelectedItem?.ToString();
                    object categoriaValor = cmbFiltroCategoria.SelectedValue;

                    if (!string.IsNullOrEmpty(prioridadeFiltro) && prioridadeFiltro != "Todas")
                        sql += " AND c.Prioridade = @prioridade ";

                    if (categoriaValor != null && Convert.ToInt32(categoriaValor) != 0)
                        sql += " AND c.ID_Categoria = @idCategoria ";

                    sql += " ORDER BY c.Data_Abertura DESC;";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@agenteResponsavel", currentUserId);

                        if (!string.IsNullOrEmpty(prioridadeFiltro) && prioridadeFiltro != "Todas")
                            cmd.Parameters.AddWithValue("@prioridade", prioridadeFiltro);

                        if (categoriaValor != null && Convert.ToInt32(categoriaValor) != 0)
                            cmd.Parameters.AddWithValue("@idCategoria", Convert.ToInt32(categoriaValor));

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        dgvChamadosAbertos.DataSource = dt;

                        
                        if (dgvChamadosAbertos.Columns["ID_Chamado"] != null) dgvChamadosAbertos.Columns["ID_Chamado"].HeaderText = "ID";
                        if (dgvChamadosAbertos.Columns["Titulo"] != null) dgvChamadosAbertos.Columns["Titulo"].HeaderText = "Título";
                        if (dgvChamadosAbertos.Columns["Prioridade"] != null) dgvChamadosAbertos.Columns["Prioridade"].HeaderText = "Prioridade";
                        if (dgvChamadosAbertos.Columns["Status"] != null) dgvChamadosAbertos.Columns["Status"].HeaderText = "Status";
                        if (dgvChamadosAbertos.Columns["Data_Abertura"] != null) dgvChamadosAbertos.Columns["Data_Abertura"].HeaderText = "Abertura";
                        if (dgvChamadosAbertos.Columns["Usuario"] != null) dgvChamadosAbertos.Columns["Usuario"].HeaderText = "Usuário";
                        if (dgvChamadosAbertos.Columns["Categoria"] != null) dgvChamadosAbertos.Columns["Categoria"].HeaderText = "Categoria";

                        if (dgvChamadosAbertos.Columns["ID_Usuario"] != null) dgvChamadosAbertos.Columns["ID_Usuario"].Visible = false;
                        if (dgvChamadosAbertos.Columns["Agente_Responsavel"] != null) dgvChamadosAbertos.Columns["Agente_Responsavel"].Visible = false;

                        if (dgvChamadosAbertos.Columns["Titulo"] != null)
                            dgvChamadosAbertos.Columns["Titulo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar chamados: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            VerificarEscalonamento();
        }


        private void VerificarEscalonamento()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        UPDATE Chamados
                        SET Status = 'Escalonado',
                            Data_Atualizacao = GETDATE()
                        WHERE 
                            (Status = 'Aberto' AND DATEDIFF(HOUR, Data_Abertura, GETDATE()) > 24)
                            OR 
                            (Status = 'Em andamento' AND DATEDIFF(HOUR, Data_Atualizacao, GETDATE()) > 48)
                            AND Status <> 'Finalizado';
                    ";

                    int escalonados = 0;
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        escalonados = cmd.ExecuteNonQuery();
                    }

                    if (escalonados > 0)
                    {
                        string sqlNotif = @"
                            INSERT INTO Notificacoes (ID_Usuario, Mensagem)
                            SELECT ID_Usuario, 
                                   CONCAT('Chamado escalonado automaticamente: #', ID_Chamado, '. Verifique com urgência.')
                            FROM Chamados
                            WHERE Status = 'Escalonado';
                        ";
                        using (SqlCommand cmd2 = new SqlCommand(sqlNotif, conn))
                        {
                            cmd2.ExecuteNonQuery();
                        }

                        MessageBox.Show($"{escalonados} chamado(s) foram escalonados automaticamente.",
                                        "Escalonamento Automático",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao verificar escalonamento: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void btnRefreshAgente_Click(object sender, EventArgs e)
        {
            LoadChamadosAbertos();
            VerificarEscalonamento();
        }

        private void btnAssumirChamado_Click(object sender, EventArgs e)
        {
            if (dgvChamadosAbertos.SelectedRows == null || dgvChamadosAbertos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um chamado na lista.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idChamado = GetSelectedChamadoId();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sqlUpdate = @"
                        UPDATE Chamados
                        SET Agente_Responsavel = @agente, Status = @status, Data_Atualizacao = GETDATE()
                        WHERE ID_Chamado = @idChamado AND (Status = 'Aberto' OR Status = 'Escalonado');
                    ";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, conn))
                    {
                        cmd.Parameters.AddWithValue("@agente", currentUserId);
                        cmd.Parameters.AddWithValue("@status", "Em andamento");
                        cmd.Parameters.AddWithValue("@idChamado", idChamado);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            MessageBox.Show("Não foi possível assumir o chamado. Talvez já tenha sido assumido por outro agente.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadChamadosAbertos();
                            return;
                        }
                    }
                    string sqlInsertUpdate = @"
                        INSERT INTO AtualizacoesChamado (ID_Chamado, Autor, Mensagem)
                        VALUES (@idChamado, @autor, @mensagem);
                    ";
                    using (SqlCommand cmd2 = new SqlCommand(sqlInsertUpdate, conn))
                    {
                        cmd2.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd2.Parameters.AddWithValue("@autor", currentUserId);
                        cmd2.Parameters.AddWithValue("@mensagem", "Chamado assumido pelo agente: " + currentUserId);
                        cmd2.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Chamado assumido com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadChamadosAbertos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao assumir chamado: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvChamadosAbertos_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                int idChamado = GetSelectedChamadoId();

                if (idChamado > 0)
                {
                    lblChamadoSelecionado.Text = "Chamado: " + idChamado;
                    btnEnviarResposta.Enabled = true;
                    btnFinalizarChamado.Enabled = true;
                    LoadAttachmentsForChamado(idChamado);
                }
                else
                {
                    lblChamadoSelecionado.Text = "Chamado: -";
                    btnEnviarResposta.Enabled = false;
                    btnFinalizarChamado.Enabled = false;
                    dgvAnexos.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao detectar seleção: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetSelectedChamadoId()
        {
            int id = -1;
            if (dgvChamadosAbertos.SelectedRows != null && dgvChamadosAbertos.SelectedRows.Count > 0)
            {
                var v = dgvChamadosAbertos.SelectedRows[0].Cells["ID_Chamado"].Value;
                if (v != null) int.TryParse(v.ToString(), out id);
            }
            else if (dgvChamadosAbertos.CurrentRow != null)
            {
                var v = dgvChamadosAbertos.CurrentRow.Cells["ID_Chamado"].Value;
                if (v != null) int.TryParse(v.ToString(), out id);
            }
            return id;
        }

        private void btnAnexarResposta_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecione um arquivo para anexar à resposta";
                ofd.Multiselect = false;
                ofd.Filter = "Arquivos suportados (*.pdf;*.jpg;*.jpeg;*.png;*.docx;*.xlsx;*.txt)|*.pdf;*.jpg;*.jpeg;*.png;*.docx;*.xlsx;*.txt|Todos os arquivos (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string ext = Path.GetExtension(ofd.FileName).ToLowerInvariant();
                    string[] allowed = { ".pdf", ".jpg", ".jpeg", ".png", ".docx", ".xlsx", ".txt" };
                    if (Array.IndexOf(allowed, ext) < 0)
                    {
                        MessageBox.Show("Tipo de arquivo não permitido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    FileInfo fi = new FileInfo(ofd.FileName);
                    if (fi.Length > 10L * 1024L * 1024L)
                    {
                        MessageBox.Show("Arquivo muito grande. Limite: 10 MB.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    pendingResponseAttachmentPath = ofd.FileName;
                    pendingResponseAttachmentOriginalName = Path.GetFileName(ofd.FileName);
                    if (lblAnexoResposta != null) lblAnexoResposta.Text = pendingResponseAttachmentOriginalName;
                }
            }
        }

        private void btnEnviarResposta_Click(object sender, EventArgs e)
        {
            if (dgvChamadosAbertos.SelectedRows == null || dgvChamadosAbertos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um chamado para responder.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idChamado = GetSelectedChamadoId();
            string resposta = txtResposta.Text.Trim();
            if (string.IsNullOrEmpty(resposta))
            {
                MessageBox.Show("Digite a mensagem de resposta antes de enviar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResposta.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sqlInsert = @"
                        INSERT INTO AtualizacoesChamado (ID_Chamado, Autor, Mensagem)
                        VALUES (@idChamado, @autor, @mensagem);
                    ";
                    using (SqlCommand cmd = new SqlCommand(sqlInsert, conn))
                    {
                        cmd.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd.Parameters.AddWithValue("@autor", currentUserId);
                        cmd.Parameters.AddWithValue("@mensagem", resposta);
                        cmd.ExecuteNonQuery();
                    }

                    if (!string.IsNullOrEmpty(pendingResponseAttachmentPath) && File.Exists(pendingResponseAttachmentPath))
                    {
                        string anexosFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Anexos");
                        if (!Directory.Exists(anexosFolder)) Directory.CreateDirectory(anexosFolder);
                        string ext = Path.GetExtension(pendingResponseAttachmentPath);
                        string unique = Guid.NewGuid().ToString("N") + ext;
                        string dest = Path.Combine(anexosFolder, unique);
                        File.Copy(pendingResponseAttachmentPath, dest);
                        FileInfo fi = new FileInfo(dest);

                        string sqlInsertArquivo = @"
                            INSERT INTO ArquivosChamado (ID_Chamado, NomeArquivoOriginal, NomeArquivoSalvo, CaminhoArquivo, TamanhoBytes, ContentType)
                            VALUES (@idChamado, @nomeOriginal, @nomeSalvo, @caminho, @tamanho, @contentType);
                        ";
                        using (SqlCommand cmdFile = new SqlCommand(sqlInsertArquivo, conn))
                        {
                            cmdFile.Parameters.AddWithValue("@idChamado", idChamado);
                            cmdFile.Parameters.AddWithValue("@nomeOriginal", pendingResponseAttachmentOriginalName ?? Path.GetFileName(dest));
                            cmdFile.Parameters.AddWithValue("@nomeSalvo", unique);
                            cmdFile.Parameters.AddWithValue("@caminho", dest);
                            cmdFile.Parameters.AddWithValue("@tamanho", fi.Length);
                            cmdFile.Parameters.AddWithValue("@contentType", DBNull.Value);
                            cmdFile.ExecuteNonQuery();
                        }

                        pendingResponseAttachmentPath = null;
                        pendingResponseAttachmentOriginalName = null;
                        if (lblAnexoResposta != null) lblAnexoResposta.Text = "Nenhum arquivo selecionado";
                    }

                    using (SqlCommand cmd2 = new SqlCommand(@"UPDATE Chamados SET Data_Atualizacao = GETDATE() WHERE ID_Chamado = @idChamado;", conn))
                    {
                        cmd2.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd2.ExecuteNonQuery();
                    }

                    string userIdDoChamado = null;
                    using (SqlCommand cmd3 = new SqlCommand("SELECT ID_Usuario FROM Chamados WHERE ID_Chamado = @idChamado", conn))
                    {
                        cmd3.Parameters.AddWithValue("@idChamado", idChamado);
                        object o = cmd3.ExecuteScalar();
                        if (o != null) userIdDoChamado = o.ToString();
                    }

                    if (!string.IsNullOrEmpty(userIdDoChamado))
                    {
                        string mensagemNotificacao = $"Seu chamado #{idChamado} recebeu uma resposta do agente {currentUserId}.";
                        using (SqlCommand cmd4 = new SqlCommand(@"INSERT INTO Notificacoes (ID_Usuario, Mensagem) VALUES (@idUsuario, @mensagem);", conn))
                        {
                            cmd4.Parameters.AddWithValue("@idUsuario", userIdDoChamado);
                            cmd4.Parameters.AddWithValue("@mensagem", mensagemNotificacao);
                            cmd4.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Resposta enviada e usuário notificado.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtResposta.Clear();
                LoadChamadosAbertos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar resposta: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFinalizarChamado_Click(object sender, EventArgs e)
        {
            if (dgvChamadosAbertos.SelectedRows == null || dgvChamadosAbertos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um chamado para finalizar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idChamado = GetSelectedChamadoId();
            if (idChamado <= 0)
            {
                MessageBox.Show("ID do chamado inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resp = MessageBox.Show("Tem certeza que deseja finalizar este chamado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sqlUpdate = @"
                        UPDATE Chamados
                        SET 
                            Status = 'Finalizado',
                            Data_Encerramento = GETDATE(),
                            Tempo_Atendimento_Horas = DATEDIFF(HOUR, Data_Abertura, GETDATE()),
                            Encerrado_Por = @encerradoPor,
                            Data_Atualizacao = GETDATE()
                        WHERE ID_Chamado = @idChamado;
                    ";
                    using (SqlCommand cmd = new SqlCommand(sqlUpdate, conn))
                    {
                        cmd.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd.Parameters.AddWithValue("@encerradoPor", currentUserId ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    string sqlInsertHist = @"
                        INSERT INTO AtualizacoesChamado (ID_Chamado, Autor, Mensagem)
                        VALUES (@idChamado, @autor, @mensagem);
                    ";
                    using (SqlCommand cmd2 = new SqlCommand(sqlInsertHist, conn))
                    {
                        cmd2.Parameters.AddWithValue("@idChamado", idChamado);
                        cmd2.Parameters.AddWithValue("@autor", currentUserId ?? (object)DBNull.Value);
                        cmd2.Parameters.AddWithValue("@mensagem", "Chamado finalizado pelo agente: " + (currentUserId ?? "Sistema"));
                        cmd2.ExecuteNonQuery();
                    }

                    string userIdDoChamado = null;
                    using (SqlCommand cmd3 = new SqlCommand("SELECT ID_Usuario FROM Chamados WHERE ID_Chamado = @idChamado", conn))
                    {
                        cmd3.Parameters.AddWithValue("@idChamado", idChamado);
                        object o = cmd3.ExecuteScalar();
                        if (o != null) userIdDoChamado = o.ToString();
                    }

                    if (!string.IsNullOrEmpty(userIdDoChamado))
                    {
                        string mensagemNotificacao = $"Seu chamado #{idChamado} foi finalizado. Por favor, avalie o atendimento.";
                        using (SqlCommand cmd4 = new SqlCommand(@"INSERT INTO Notificacoes (ID_Usuario, Mensagem) VALUES (@idUsuario, @mensagem);", conn))
                        {
                            cmd4.Parameters.AddWithValue("@idUsuario", userIdDoChamado);
                            cmd4.Parameters.AddWithValue("@mensagem", mensagemNotificacao);
                            cmd4.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Chamado finalizado e usuário notificado para avaliação.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadChamadosAbertos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao finalizar chamado: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDownloadAnexo_Click(object sender, EventArgs e)
        {
            if (dgvAnexos.SelectedRows == null || dgvAnexos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um anexo para download.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvAnexos.SelectedRows[0];
            string caminho = row.Cells["CaminhoArquivo"].Value?.ToString();
            string nomeOriginal = row.Cells["NomeArquivoOriginal"].Value?.ToString();

            if (string.IsNullOrEmpty(caminho) || !File.Exists(caminho))
            {
                MessageBox.Show("Arquivo não encontrado no servidor.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.FileName = nomeOriginal;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Copy(caminho, sfd.FileName, overwrite: true);
                        MessageBox.Show("Arquivo baixado com sucesso.", "Sucesso",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao salvar o arquivo: " + ex.Message, "Erro",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLogoutAgente_Click(object sender, EventArgs e)
        {
            SessaoUsuario.ClearSession();
            Close();
            new LoginForm().Show();
        }

        private void LoadAttachmentsForChamado(int idChamado)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT ID_Arquivo, NomeArquivoOriginal, NomeArquivoSalvo, CaminhoArquivo, TamanhoBytes, DataUpload
                        FROM ArquivosChamado
                        WHERE ID_Chamado = @idChamado
                        ORDER BY DataUpload DESC;
                    ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idChamado", idChamado);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        dgvAnexos.DataSource = dt;

                        if (dgvAnexos.Columns["NomeArquivoOriginal"] != null)
                            dgvAnexos.Columns["NomeArquivoOriginal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar anexos: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTemplates()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT ID_Template, Titulo, Conteudo FROM TemplatesResposta ORDER BY Data_Criacao DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cmbTemplates.DataSource = dt;
                        cmbTemplates.DisplayMember = "Titulo";
                        cmbTemplates.ValueMember = "ID_Template";
                        cmbTemplates.SelectedIndex = -1; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar templates: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void cmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTemplates.SelectedValue == null) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Conteudo FROM TemplatesResposta WHERE ID_Template = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cmbTemplates.SelectedValue);
                        var conteudo = cmd.ExecuteScalar()?.ToString();
                        if (!string.IsNullOrEmpty(conteudo))
                            txtResposta.Text = conteudo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar conteúdo do template: " + ex.Message);
            }
        }
        private void btnAtualizarTemplates_Click(object sender, EventArgs e)
        {
            LoadTemplates();
            MessageBox.Show("Templates atualizados com sucesso!", "Atualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}