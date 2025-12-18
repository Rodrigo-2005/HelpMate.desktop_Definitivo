namespace HelpMate.desktop
{
    partial class FormAgente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvChamadosAbertos = new System.Windows.Forms.DataGridView();
            this.btnAssumirChamado = new System.Windows.Forms.Button();
            this.btnRefreshAgente = new System.Windows.Forms.Button();
            this.btnLogoutAgente = new System.Windows.Forms.Button();
            this.cmbFiltroPrioridade = new System.Windows.Forms.ComboBox();
            this.cmbFiltroCategoria = new System.Windows.Forms.ComboBox();
            this.dgvAnexos = new System.Windows.Forms.DataGridView();
            this.btnDownloadAnexo = new System.Windows.Forms.Button();
            this.lblAnexoResposta = new System.Windows.Forms.Label();
            this.btnAnexarResposta = new System.Windows.Forms.Button();
            this.lblTemplates = new System.Windows.Forms.Label();
            this.cmbTemplates = new System.Windows.Forms.ComboBox();
            this.txtResposta = new System.Windows.Forms.TextBox();
            this.btnEnviarResposta = new System.Windows.Forms.Button();
            this.btnFinalizarChamado = new System.Windows.Forms.Button();
            this.lblChamadoSelecionado = new System.Windows.Forms.Label();
            this.btnAtualizarTemplates = new System.Windows.Forms.Button();
            this.pnlHeader5 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChamadosAbertos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnexos)).BeginInit();
            this.pnlHeader5.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvChamadosAbertos
            // 
            this.dgvChamadosAbertos.AllowUserToAddRows = false;
            this.dgvChamadosAbertos.AllowUserToDeleteRows = false;
            this.dgvChamadosAbertos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChamadosAbertos.Location = new System.Drawing.Point(16, 90);
            this.dgvChamadosAbertos.MultiSelect = false;
            this.dgvChamadosAbertos.Name = "dgvChamadosAbertos";
            this.dgvChamadosAbertos.ReadOnly = true;
            this.dgvChamadosAbertos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChamadosAbertos.Size = new System.Drawing.Size(740, 200);
            this.dgvChamadosAbertos.TabIndex = 1;
            this.dgvChamadosAbertos.SelectionChanged += new System.EventHandler(this.dgvChamadosAbertos_SelectionChanged);
            // 
            // btnAssumirChamado
            // 
            this.btnAssumirChamado.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssumirChamado.Location = new System.Drawing.Point(16, 300);
            this.btnAssumirChamado.Name = "btnAssumirChamado";
            this.btnAssumirChamado.Size = new System.Drawing.Size(110, 28);
            this.btnAssumirChamado.TabIndex = 2;
            this.btnAssumirChamado.Text = "Assumir Chamado";
            this.btnAssumirChamado.UseVisualStyleBackColor = true;
            this.btnAssumirChamado.Click += new System.EventHandler(this.btnAssumirChamado_Click);
            // 
            // btnRefreshAgente
            // 
            this.btnRefreshAgente.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshAgente.Location = new System.Drawing.Point(148, 300);
            this.btnRefreshAgente.Name = "btnRefreshAgente";
            this.btnRefreshAgente.Size = new System.Drawing.Size(110, 28);
            this.btnRefreshAgente.TabIndex = 3;
            this.btnRefreshAgente.Text = "Atualizar Lista";
            this.btnRefreshAgente.UseVisualStyleBackColor = true;
            this.btnRefreshAgente.Click += new System.EventHandler(this.btnRefreshAgente_Click);
            // 
            // btnLogoutAgente
            // 
            this.btnLogoutAgente.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogoutAgente.Location = new System.Drawing.Point(1106, 502);
            this.btnLogoutAgente.Name = "btnLogoutAgente";
            this.btnLogoutAgente.Size = new System.Drawing.Size(110, 28);
            this.btnLogoutAgente.TabIndex = 4;
            this.btnLogoutAgente.Text = "Sair";
            this.btnLogoutAgente.UseVisualStyleBackColor = true;
            this.btnLogoutAgente.Click += new System.EventHandler(this.btnLogoutAgente_Click);
            // 
            // cmbFiltroPrioridade
            // 
            this.cmbFiltroPrioridade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroPrioridade.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFiltroPrioridade.FormattingEnabled = true;
            this.cmbFiltroPrioridade.Location = new System.Drawing.Point(16, 348);
            this.cmbFiltroPrioridade.Name = "cmbFiltroPrioridade";
            this.cmbFiltroPrioridade.Size = new System.Drawing.Size(150, 21);
            this.cmbFiltroPrioridade.TabIndex = 5;
            // 
            // cmbFiltroCategoria
            // 
            this.cmbFiltroCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroCategoria.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFiltroCategoria.FormattingEnabled = true;
            this.cmbFiltroCategoria.Location = new System.Drawing.Point(180, 348);
            this.cmbFiltroCategoria.Name = "cmbFiltroCategoria";
            this.cmbFiltroCategoria.Size = new System.Drawing.Size(200, 21);
            this.cmbFiltroCategoria.TabIndex = 6;
            // 
            // dgvAnexos
            // 
            this.dgvAnexos.AllowUserToAddRows = false;
            this.dgvAnexos.AllowUserToDeleteRows = false;
            this.dgvAnexos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAnexos.Location = new System.Drawing.Point(16, 386);
            this.dgvAnexos.MultiSelect = false;
            this.dgvAnexos.Name = "dgvAnexos";
            this.dgvAnexos.ReadOnly = true;
            this.dgvAnexos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAnexos.Size = new System.Drawing.Size(556, 120);
            this.dgvAnexos.TabIndex = 7;
            // 
            // btnDownloadAnexo
            // 
            this.btnDownloadAnexo.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownloadAnexo.Location = new System.Drawing.Point(592, 386);
            this.btnDownloadAnexo.Name = "btnDownloadAnexo";
            this.btnDownloadAnexo.Size = new System.Drawing.Size(120, 28);
            this.btnDownloadAnexo.TabIndex = 8;
            this.btnDownloadAnexo.Text = "Download Anexo";
            this.btnDownloadAnexo.UseVisualStyleBackColor = true;
            this.btnDownloadAnexo.Click += new System.EventHandler(this.btnDownloadAnexo_Click);
            // 
            // lblAnexoResposta
            // 
            this.lblAnexoResposta.AutoSize = true;
            this.lblAnexoResposta.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnexoResposta.Location = new System.Drawing.Point(592, 422);
            this.lblAnexoResposta.Name = "lblAnexoResposta";
            this.lblAnexoResposta.Size = new System.Drawing.Size(158, 13);
            this.lblAnexoResposta.TabIndex = 9;
            this.lblAnexoResposta.Text = "Nenhum arquivo selecionado";
            // 
            // btnAnexarResposta
            // 
            this.btnAnexarResposta.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnexarResposta.Location = new System.Drawing.Point(974, 369);
            this.btnAnexarResposta.Name = "btnAnexarResposta";
            this.btnAnexarResposta.Size = new System.Drawing.Size(120, 28);
            this.btnAnexarResposta.TabIndex = 10;
            this.btnAnexarResposta.Text = "Anexar à Resposta...";
            this.btnAnexarResposta.UseVisualStyleBackColor = true;
            this.btnAnexarResposta.Click += new System.EventHandler(this.btnAnexarResposta_Click);
            // 
            // lblTemplates
            // 
            this.lblTemplates.AutoSize = true;
            this.lblTemplates.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemplates.Location = new System.Drawing.Point(807, 82);
            this.lblTemplates.Name = "lblTemplates";
            this.lblTemplates.Size = new System.Drawing.Size(130, 13);
            this.lblTemplates.TabIndex = 11;
            this.lblTemplates.Text = "RESPOSTAS CHAMADOS";
            // 
            // cmbTemplates
            // 
            this.cmbTemplates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplates.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTemplates.FormattingEnabled = true;
            this.cmbTemplates.Location = new System.Drawing.Point(810, 98);
            this.cmbTemplates.Name = "cmbTemplates";
            this.cmbTemplates.Size = new System.Drawing.Size(260, 21);
            this.cmbTemplates.TabIndex = 12;
            this.cmbTemplates.SelectedIndexChanged += new System.EventHandler(this.cmbTemplates_SelectedIndexChanged);
            this.cmbTemplates.Click += new System.EventHandler(this.cmbTemplates_SelectedIndexChanged);
            // 
            // txtResposta
            // 
            this.txtResposta.Location = new System.Drawing.Point(810, 162);
            this.txtResposta.Multiline = true;
            this.txtResposta.Name = "txtResposta";
            this.txtResposta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResposta.Size = new System.Drawing.Size(406, 190);
            this.txtResposta.TabIndex = 13;
            // 
            // btnEnviarResposta
            // 
            this.btnEnviarResposta.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviarResposta.Location = new System.Drawing.Point(834, 369);
            this.btnEnviarResposta.Name = "btnEnviarResposta";
            this.btnEnviarResposta.Size = new System.Drawing.Size(120, 28);
            this.btnEnviarResposta.TabIndex = 14;
            this.btnEnviarResposta.Text = "Enviar Resposta";
            this.btnEnviarResposta.UseVisualStyleBackColor = true;
            this.btnEnviarResposta.Click += new System.EventHandler(this.btnEnviarResposta_Click);
            // 
            // btnFinalizarChamado
            // 
            this.btnFinalizarChamado.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalizarChamado.Location = new System.Drawing.Point(834, 418);
            this.btnFinalizarChamado.Name = "btnFinalizarChamado";
            this.btnFinalizarChamado.Size = new System.Drawing.Size(120, 28);
            this.btnFinalizarChamado.TabIndex = 15;
            this.btnFinalizarChamado.Text = "Finalizar Chamado";
            this.btnFinalizarChamado.UseVisualStyleBackColor = true;
            this.btnFinalizarChamado.Click += new System.EventHandler(this.btnFinalizarChamado_Click);
            // 
            // lblChamadoSelecionado
            // 
            this.lblChamadoSelecionado.AutoSize = true;
            this.lblChamadoSelecionado.Location = new System.Drawing.Point(16, 353);
            this.lblChamadoSelecionado.Name = "lblChamadoSelecionado";
            this.lblChamadoSelecionado.Size = new System.Drawing.Size(61, 13);
            this.lblChamadoSelecionado.TabIndex = 16;
            this.lblChamadoSelecionado.Text = "Chamado: -";
            // 
            // btnAtualizarTemplates
            // 
            this.btnAtualizarTemplates.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizarTemplates.Location = new System.Drawing.Point(810, 125);
            this.btnAtualizarTemplates.Name = "btnAtualizarTemplates";
            this.btnAtualizarTemplates.Size = new System.Drawing.Size(117, 31);
            this.btnAtualizarTemplates.TabIndex = 17;
            this.btnAtualizarTemplates.Text = "Atualizar Templates";
            this.btnAtualizarTemplates.UseVisualStyleBackColor = true;
            this.btnAtualizarTemplates.Click += new System.EventHandler(this.btnAtualizarTemplates_Click);
            // 
            // pnlHeader5
            // 
            this.pnlHeader5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlHeader5.Controls.Add(this.label1);
            this.pnlHeader5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlHeader5.Location = new System.Drawing.Point(-2, -6);
            this.pnlHeader5.Name = "pnlHeader5";
            this.pnlHeader5.Size = new System.Drawing.Size(1232, 78);
            this.pnlHeader5.TabIndex = 18;
            this.pnlHeader5.Tag = "header";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(16, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(304, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Painel do Agente - Chamados";
            // 
            // FormAgente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 542);
            this.Controls.Add(this.btnAtualizarTemplates);
            this.Controls.Add(this.lblChamadoSelecionado);
            this.Controls.Add(this.btnFinalizarChamado);
            this.Controls.Add(this.btnEnviarResposta);
            this.Controls.Add(this.txtResposta);
            this.Controls.Add(this.cmbTemplates);
            this.Controls.Add(this.lblTemplates);
            this.Controls.Add(this.btnAnexarResposta);
            this.Controls.Add(this.lblAnexoResposta);
            this.Controls.Add(this.btnDownloadAnexo);
            this.Controls.Add(this.dgvAnexos);
            this.Controls.Add(this.cmbFiltroCategoria);
            this.Controls.Add(this.cmbFiltroPrioridade);
            this.Controls.Add(this.btnLogoutAgente);
            this.Controls.Add(this.btnRefreshAgente);
            this.Controls.Add(this.btnAssumirChamado);
            this.Controls.Add(this.dgvChamadosAbertos);
            this.Controls.Add(this.pnlHeader5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormAgente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Painel do Agente - Chamados Abertos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvChamadosAbertos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnexos)).EndInit();
            this.pnlHeader5.ResumeLayout(false);
            this.pnlHeader5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvChamadosAbertos;
        private System.Windows.Forms.Button btnAssumirChamado;
        private System.Windows.Forms.Button btnRefreshAgente;
        private System.Windows.Forms.Button btnLogoutAgente;
        private System.Windows.Forms.ComboBox cmbFiltroPrioridade;
        private System.Windows.Forms.ComboBox cmbFiltroCategoria;
        private System.Windows.Forms.TextBox txtResposta;
        private System.Windows.Forms.Button btnEnviarResposta;
        private System.Windows.Forms.Button btnFinalizarChamado;
        private System.Windows.Forms.Label lblChamadoSelecionado;
        private System.Windows.Forms.DataGridView dgvAnexos;
        private System.Windows.Forms.Button btnDownloadAnexo;
        private System.Windows.Forms.Button btnAnexarResposta;
        private System.Windows.Forms.Label lblAnexoResposta;
        private System.Windows.Forms.ComboBox cmbTemplates;
        private System.Windows.Forms.Label lblTemplates;
        private System.Windows.Forms.Button btnAtualizarTemplates;
        private System.Windows.Forms.Panel pnlHeader5;
        private System.Windows.Forms.Label label1;
    }
}
