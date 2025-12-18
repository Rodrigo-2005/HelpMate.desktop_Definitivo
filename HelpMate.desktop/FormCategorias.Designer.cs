namespace HelpMate.desktop
{
    partial class FormCategorias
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNomeCategoria = new System.Windows.Forms.Label();
            this.txtNomeCategoria = new System.Windows.Forms.TextBox();
            this.lblDescricaoCategoria = new System.Windows.Forms.Label();
            this.txtDescricaoCategoria = new System.Windows.Forms.TextBox();
            this.chkCategoriaAtiva = new System.Windows.Forms.CheckBox();
            this.btnAdicionarCategoria = new System.Windows.Forms.Button();
            this.btnRefreshCategorias = new System.Windows.Forms.Button();
            this.btnDesativarCategoria = new System.Windows.Forms.Button();
            this.btnAtualizarCategoria = new System.Windows.Forms.Button();
            this.dgvCategorias = new System.Windows.Forms.DataGridView();
            this.plnHeaderBar4 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.SystemColors.ControlText;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(218, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gerenciar Categorias";
            // 
            // lblNomeCategoria
            // 
            this.lblNomeCategoria.AutoSize = true;
            this.lblNomeCategoria.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeCategoria.Location = new System.Drawing.Point(40, 86);
            this.lblNomeCategoria.Name = "lblNomeCategoria";
            this.lblNomeCategoria.Size = new System.Drawing.Size(49, 17);
            this.lblNomeCategoria.TabIndex = 1;
            this.lblNomeCategoria.Text = "Nome:";
            // 
            // txtNomeCategoria
            // 
            this.txtNomeCategoria.Location = new System.Drawing.Point(111, 86);
            this.txtNomeCategoria.Name = "txtNomeCategoria";
            this.txtNomeCategoria.Size = new System.Drawing.Size(100, 20);
            this.txtNomeCategoria.TabIndex = 2;
            // 
            // lblDescricaoCategoria
            // 
            this.lblDescricaoCategoria.AutoSize = true;
            this.lblDescricaoCategoria.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricaoCategoria.Location = new System.Drawing.Point(40, 136);
            this.lblDescricaoCategoria.Name = "lblDescricaoCategoria";
            this.lblDescricaoCategoria.Size = new System.Drawing.Size(71, 17);
            this.lblDescricaoCategoria.TabIndex = 3;
            this.lblDescricaoCategoria.Text = "Descrição:";
            // 
            // txtDescricaoCategoria
            // 
            this.txtDescricaoCategoria.Location = new System.Drawing.Point(111, 136);
            this.txtDescricaoCategoria.Multiline = true;
            this.txtDescricaoCategoria.Name = "txtDescricaoCategoria";
            this.txtDescricaoCategoria.Size = new System.Drawing.Size(220, 130);
            this.txtDescricaoCategoria.TabIndex = 4;
            // 
            // chkCategoriaAtiva
            // 
            this.chkCategoriaAtiva.AutoSize = true;
            this.chkCategoriaAtiva.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCategoriaAtiva.Location = new System.Drawing.Point(309, 86);
            this.chkCategoriaAtiva.Name = "chkCategoriaAtiva";
            this.chkCategoriaAtiva.Size = new System.Drawing.Size(55, 21);
            this.chkCategoriaAtiva.TabIndex = 5;
            this.chkCategoriaAtiva.Text = "Ativa\r\n";
            this.chkCategoriaAtiva.UseVisualStyleBackColor = true;
            // 
            // btnAdicionarCategoria
            // 
            this.btnAdicionarCategoria.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionarCategoria.Location = new System.Drawing.Point(160, 277);
            this.btnAdicionarCategoria.Name = "btnAdicionarCategoria";
            this.btnAdicionarCategoria.Size = new System.Drawing.Size(123, 23);
            this.btnAdicionarCategoria.TabIndex = 6;
            this.btnAdicionarCategoria.Text = "Adicionar";
            this.btnAdicionarCategoria.UseVisualStyleBackColor = true;
            this.btnAdicionarCategoria.Click += new System.EventHandler(this.btnAdicionarCategoria_Click);
            // 
            // btnRefreshCategorias
            // 
            this.btnRefreshCategorias.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshCategorias.Location = new System.Drawing.Point(160, 397);
            this.btnRefreshCategorias.Name = "btnRefreshCategorias";
            this.btnRefreshCategorias.Size = new System.Drawing.Size(123, 23);
            this.btnRefreshCategorias.TabIndex = 7;
            this.btnRefreshCategorias.Text = "Atualizar Lista";
            this.btnRefreshCategorias.UseVisualStyleBackColor = true;
            this.btnRefreshCategorias.Click += new System.EventHandler(this.btnRefreshCategorias_Click);
            // 
            // btnDesativarCategoria
            // 
            this.btnDesativarCategoria.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesativarCategoria.Location = new System.Drawing.Point(160, 358);
            this.btnDesativarCategoria.Name = "btnDesativarCategoria";
            this.btnDesativarCategoria.Size = new System.Drawing.Size(123, 23);
            this.btnDesativarCategoria.TabIndex = 8;
            this.btnDesativarCategoria.Text = "Ativar/Desativar";
            this.btnDesativarCategoria.UseVisualStyleBackColor = true;
            this.btnDesativarCategoria.Click += new System.EventHandler(this.btnDesativarCategoria_Click);
            // 
            // btnAtualizarCategoria
            // 
            this.btnAtualizarCategoria.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizarCategoria.Location = new System.Drawing.Point(160, 316);
            this.btnAtualizarCategoria.Name = "btnAtualizarCategoria";
            this.btnAtualizarCategoria.Size = new System.Drawing.Size(123, 23);
            this.btnAtualizarCategoria.TabIndex = 9;
            this.btnAtualizarCategoria.Text = "Atualizar";
            this.btnAtualizarCategoria.UseVisualStyleBackColor = true;
            this.btnAtualizarCategoria.Click += new System.EventHandler(this.btnAtualizarCategoria_Click);
            // 
            // dgvCategorias
            // 
            this.dgvCategorias.AllowUserToAddRows = false;
            this.dgvCategorias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategorias.Location = new System.Drawing.Point(370, 86);
            this.dgvCategorias.MultiSelect = false;
            this.dgvCategorias.Name = "dgvCategorias";
            this.dgvCategorias.ReadOnly = true;
            this.dgvCategorias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategorias.Size = new System.Drawing.Size(486, 262);
            this.dgvCategorias.TabIndex = 10;
            this.dgvCategorias.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategorias_CellContentClick);
            this.dgvCategorias.SelectionChanged += new System.EventHandler(this.dgvCategorias_SelectionChanged);
            // 
            // plnHeaderBar4
            // 
            this.plnHeaderBar4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.plnHeaderBar4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.plnHeaderBar4.Location = new System.Drawing.Point(1, -1);
            this.plnHeaderBar4.Name = "plnHeaderBar4";
            this.plnHeaderBar4.Size = new System.Drawing.Size(932, 56);
            this.plnHeaderBar4.TabIndex = 11;
            this.plnHeaderBar4.Tag = "header";
            // 
            // FormCategorias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 498);
            this.Controls.Add(this.dgvCategorias);
            this.Controls.Add(this.btnAtualizarCategoria);
            this.Controls.Add(this.btnDesativarCategoria);
            this.Controls.Add(this.btnRefreshCategorias);
            this.Controls.Add(this.btnAdicionarCategoria);
            this.Controls.Add(this.chkCategoriaAtiva);
            this.Controls.Add(this.txtDescricaoCategoria);
            this.Controls.Add(this.lblDescricaoCategoria);
            this.Controls.Add(this.txtNomeCategoria);
            this.Controls.Add(this.lblNomeCategoria);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.plnHeaderBar4);
            this.Name = "FormCategorias";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormCategorias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNomeCategoria;
        private System.Windows.Forms.TextBox txtNomeCategoria;
        private System.Windows.Forms.Label lblDescricaoCategoria;
        private System.Windows.Forms.TextBox txtDescricaoCategoria;
        private System.Windows.Forms.CheckBox chkCategoriaAtiva;
        private System.Windows.Forms.Button btnAdicionarCategoria;
        private System.Windows.Forms.Button btnRefreshCategorias;
        private System.Windows.Forms.Button btnDesativarCategoria;
        private System.Windows.Forms.Button btnAtualizarCategoria;
        private System.Windows.Forms.DataGridView dgvCategorias;
        private System.Windows.Forms.Panel plnHeaderBar4;
    }
}