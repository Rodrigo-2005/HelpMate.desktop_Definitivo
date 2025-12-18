namespace HelpMate.desktop
{
    partial class FormUsuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTituloForm = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblPrioridade = new System.Windows.Forms.Label();
            this.cmbPrioridade = new System.Windows.Forms.ComboBox();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.btnEnviarChamado = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.dgvMeusChamados = new System.Windows.Forms.DataGridView();
            this.lstNotificacoes = new System.Windows.Forms.ListBox();
            this.btnAvaliarChamado = new System.Windows.Forms.Button();
            this.dgvNotificacoes = new System.Windows.Forms.DataGridView();
            this.btnVerNotificacao = new System.Windows.Forms.Button();
            this.btnMarcarComoLida = new System.Windows.Forms.Button();
            this.btnAnexarArquivo = new System.Windows.Forms.Button();
            this.lblAnexoSelecionado = new System.Windows.Forms.Label();
            this.btnReabrirChamado = new System.Windows.Forms.Button();
            this.pnlHeaderBar3 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeusChamados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotificacoes)).BeginInit();
            this.pnlHeaderBar3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloForm
            // 
            this.lblTituloForm.AutoSize = true;
            this.lblTituloForm.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloForm.Font = new System.Drawing.Font("Segoe UI", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloForm.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTituloForm.Location = new System.Drawing.Point(28, -6);
            this.lblTituloForm.Name = "lblTituloForm";
            this.lblTituloForm.Size = new System.Drawing.Size(355, 30);
            this.lblTituloForm.TabIndex = 1;
            this.lblTituloForm.Text = "Painel do Usuário - Criar Chamado";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(26, 74);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(59, 21);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitulo.Location = new System.Drawing.Point(120, 74);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(121, 23);
            this.txtTitulo.TabIndex = 3;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoria.Location = new System.Drawing.Point(26, 112);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(88, 21);
            this.lblCategoria.TabIndex = 4;
            this.lblCategoria.Text = "Categoria:";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(120, 111);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(121, 23);
            this.cmbCategoria.TabIndex = 5;
            // 
            // lblPrioridade
            // 
            this.lblPrioridade.AutoSize = true;
            this.lblPrioridade.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrioridade.Location = new System.Drawing.Point(26, 146);
            this.lblPrioridade.Name = "lblPrioridade";
            this.lblPrioridade.Size = new System.Drawing.Size(94, 21);
            this.lblPrioridade.TabIndex = 6;
            this.lblPrioridade.Text = "Prioridade:";
            // 
            // cmbPrioridade
            // 
            this.cmbPrioridade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPrioridade.FormattingEnabled = true;
            this.cmbPrioridade.Location = new System.Drawing.Point(120, 148);
            this.cmbPrioridade.Name = "cmbPrioridade";
            this.cmbPrioridade.Size = new System.Drawing.Size(121, 23);
            this.cmbPrioridade.TabIndex = 7;
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao.Location = new System.Drawing.Point(26, 184);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(88, 21);
            this.lblDescricao.TabIndex = 8;
            this.lblDescricao.Text = "Descrição:";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescricao.Location = new System.Drawing.Point(120, 188);
            this.txtDescricao.Multiline = true;
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(121, 20);
            this.txtDescricao.TabIndex = 9;
            // 
            // btnEnviarChamado
            // 
            this.btnEnviarChamado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviarChamado.Location = new System.Drawing.Point(316, 154);
            this.btnEnviarChamado.Name = "btnEnviarChamado";
            this.btnEnviarChamado.Size = new System.Drawing.Size(123, 23);
            this.btnEnviarChamado.TabIndex = 10;
            this.btnEnviarChamado.Text = "Enviar Chamado";
            this.btnEnviarChamado.UseVisualStyleBackColor = true;
            this.btnEnviarChamado.Click += new System.EventHandler(this.btnEnviarChamado_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(8, 247);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(123, 23);
            this.btnRefresh.TabIndex = 11;
            this.btnRefresh.Text = "Atualizar Lista";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(1111, 504);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 31);
            this.btnLogout.TabIndex = 12;
            this.btnLogout.Text = "Sair";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // dgvMeusChamados
            // 
            this.dgvMeusChamados.AllowUserToAddRows = false;
            this.dgvMeusChamados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMeusChamados.Location = new System.Drawing.Point(8, 287);
            this.dgvMeusChamados.MultiSelect = false;
            this.dgvMeusChamados.Name = "dgvMeusChamados";
            this.dgvMeusChamados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMeusChamados.Size = new System.Drawing.Size(592, 210);
            this.dgvMeusChamados.TabIndex = 13;
            this.dgvMeusChamados.SelectionChanged += new System.EventHandler(this.dgvMeusChamados_SelectionChanged);
            // 
            // lstNotificacoes
            // 
            this.lstNotificacoes.FormattingEnabled = true;
            this.lstNotificacoes.Location = new System.Drawing.Point(730, 164);
            this.lstNotificacoes.Name = "lstNotificacoes";
            this.lstNotificacoes.Size = new System.Drawing.Size(120, 95);
            this.lstNotificacoes.TabIndex = 14;
            // 
            // btnAvaliarChamado
            // 
            this.btnAvaliarChamado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAvaliarChamado.Location = new System.Drawing.Point(182, 503);
            this.btnAvaliarChamado.Name = "btnAvaliarChamado";
            this.btnAvaliarChamado.Size = new System.Drawing.Size(113, 27);
            this.btnAvaliarChamado.TabIndex = 15;
            this.btnAvaliarChamado.Text = "Avaliar Chamado";
            this.btnAvaliarChamado.UseVisualStyleBackColor = true;
            this.btnAvaliarChamado.Click += new System.EventHandler(this.btnAvaliarChamado_Click);
            // 
            // dgvNotificacoes
            // 
            this.dgvNotificacoes.AllowUserToAddRows = false;
            this.dgvNotificacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotificacoes.Location = new System.Drawing.Point(597, 52);
            this.dgvNotificacoes.MultiSelect = false;
            this.dgvNotificacoes.Name = "dgvNotificacoes";
            this.dgvNotificacoes.ReadOnly = true;
            this.dgvNotificacoes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotificacoes.Size = new System.Drawing.Size(592, 210);
            this.dgvNotificacoes.TabIndex = 16;
            this.dgvNotificacoes.SelectionChanged += new System.EventHandler(this.dgvNotificacoes_SelectionChanged);
            // 
            // btnVerNotificacao
            // 
            this.btnVerNotificacao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerNotificacao.Location = new System.Drawing.Point(830, 272);
            this.btnVerNotificacao.Name = "btnVerNotificacao";
            this.btnVerNotificacao.Size = new System.Drawing.Size(113, 23);
            this.btnVerNotificacao.TabIndex = 17;
            this.btnVerNotificacao.Text = "Ver Detalhe";
            this.btnVerNotificacao.UseVisualStyleBackColor = true;
            this.btnVerNotificacao.Click += new System.EventHandler(this.btnVerNotificacao_Click);
            // 
            // btnMarcarComoLida
            // 
            this.btnMarcarComoLida.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarcarComoLida.Location = new System.Drawing.Point(830, 312);
            this.btnMarcarComoLida.Name = "btnMarcarComoLida";
            this.btnMarcarComoLida.Size = new System.Drawing.Size(113, 23);
            this.btnMarcarComoLida.TabIndex = 18;
            this.btnMarcarComoLida.Text = "Marcar como lida";
            this.btnMarcarComoLida.UseVisualStyleBackColor = true;
            this.btnMarcarComoLida.Click += new System.EventHandler(this.btnMarcarComoLida_Click);
            // 
            // btnAnexarArquivo
            // 
            this.btnAnexarArquivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnexarArquivo.Location = new System.Drawing.Point(316, 71);
            this.btnAnexarArquivo.Name = "btnAnexarArquivo";
            this.btnAnexarArquivo.Size = new System.Drawing.Size(123, 23);
            this.btnAnexarArquivo.TabIndex = 19;
            this.btnAnexarArquivo.Text = "Anexar Arquivo...";
            this.btnAnexarArquivo.UseVisualStyleBackColor = true;
            this.btnAnexarArquivo.Click += new System.EventHandler(this.btnAnexarArquivo_Click);
            // 
            // lblAnexoSelecionado
            // 
            this.lblAnexoSelecionado.Location = new System.Drawing.Point(335, 111);
            this.lblAnexoSelecionado.Name = "lblAnexoSelecionado";
            this.lblAnexoSelecionado.Size = new System.Drawing.Size(134, 23);
            this.lblAnexoSelecionado.TabIndex = 20;
            this.lblAnexoSelecionado.Text = "Nenhum arquivo selecionado";
            // 
            // btnReabrirChamado
            // 
            this.btnReabrirChamado.Enabled = false;
            this.btnReabrirChamado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReabrirChamado.Location = new System.Drawing.Point(320, 503);
            this.btnReabrirChamado.Name = "btnReabrirChamado";
            this.btnReabrirChamado.Size = new System.Drawing.Size(113, 27);
            this.btnReabrirChamado.TabIndex = 21;
            this.btnReabrirChamado.Text = "Reabrir Chamado";
            this.btnReabrirChamado.UseVisualStyleBackColor = true;
            this.btnReabrirChamado.Click += new System.EventHandler(this.btnReabrirChamado_Click);
            // 
            // pnlHeaderBar3
            // 
            this.pnlHeaderBar3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlHeaderBar3.Controls.Add(this.lblTituloForm);
            this.pnlHeaderBar3.Location = new System.Drawing.Point(-3, -3);
            this.pnlHeaderBar3.Name = "pnlHeaderBar3";
            this.pnlHeaderBar3.Size = new System.Drawing.Size(1202, 42);
            this.pnlHeaderBar3.TabIndex = 22;
            this.pnlHeaderBar3.Tag = "header";
            // 
            // FormUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1198, 547);
            this.Controls.Add(this.btnReabrirChamado);
            this.Controls.Add(this.lblAnexoSelecionado);
            this.Controls.Add(this.btnAnexarArquivo);
            this.Controls.Add(this.btnMarcarComoLida);
            this.Controls.Add(this.btnVerNotificacao);
            this.Controls.Add(this.dgvNotificacoes);
            this.Controls.Add(this.btnAvaliarChamado);
            this.Controls.Add(this.lstNotificacoes);
            this.Controls.Add(this.dgvMeusChamados);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnEnviarChamado);
            this.Controls.Add(this.txtDescricao);
            this.Controls.Add(this.lblDescricao);
            this.Controls.Add(this.cmbPrioridade);
            this.Controls.Add(this.lblPrioridade);
            this.Controls.Add(this.cmbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pnlHeaderBar3);
            this.Name = "FormUsuario";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormUsuario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeusChamados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotificacoes)).EndInit();
            this.pnlHeaderBar3.ResumeLayout(false);
            this.pnlHeaderBar3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTituloForm;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.Label lblPrioridade;
        private System.Windows.Forms.ComboBox cmbPrioridade;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Button btnEnviarChamado;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridView dgvMeusChamados;
        private System.Windows.Forms.ListBox lstNotificacoes;
        private System.Windows.Forms.Button btnAvaliarChamado;
        private System.Windows.Forms.DataGridView dgvNotificacoes;
        private System.Windows.Forms.Button btnVerNotificacao;
        private System.Windows.Forms.Button btnMarcarComoLida;
        private System.Windows.Forms.Button btnAnexarArquivo;
        private System.Windows.Forms.Label lblAnexoSelecionado;
        private System.Windows.Forms.Button btnReabrirChamado;
        private System.Windows.Forms.Panel pnlHeaderBar3;
    }
}