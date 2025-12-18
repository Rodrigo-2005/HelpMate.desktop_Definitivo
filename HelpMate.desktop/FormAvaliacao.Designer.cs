namespace HelpMate.desktop
{
    partial class FormAvaliacao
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
            this.lblTituloAvaliacao = new System.Windows.Forms.Label();
            this.lblNota = new System.Windows.Forms.Label();
            this.nudNota = new System.Windows.Forms.NumericUpDown();
            this.lblComentario = new System.Windows.Forms.Label();
            this.txtComentario = new System.Windows.Forms.TextBox();
            this.btnSalvarAvaliacao = new System.Windows.Forms.Button();
            this.btnCancelarAvaliacao = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.nudNota)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloAvaliacao
            // 
            this.lblTituloAvaliacao.AutoSize = true;
            this.lblTituloAvaliacao.Font = new System.Drawing.Font("Segoe UI", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloAvaliacao.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTituloAvaliacao.Location = new System.Drawing.Point(28, 19);
            this.lblTituloAvaliacao.Name = "lblTituloAvaliacao";
            this.lblTituloAvaliacao.Size = new System.Drawing.Size(220, 30);
            this.lblTituloAvaliacao.TabIndex = 0;
            this.lblTituloAvaliacao.Text = "Avaliar Atendimento";
            this.lblTituloAvaliacao.Click += new System.EventHandler(this.lblTituloAvaliacao_Click);
            // 
            // lblNota
            // 
            this.lblNota.AutoSize = true;
            this.lblNota.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNota.Location = new System.Drawing.Point(100, 115);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(67, 15);
            this.lblNota.TabIndex = 1;
            this.lblNota.Text = "Nota (1-5):";
            // 
            // nudNota
            // 
            this.nudNota.Location = new System.Drawing.Point(181, 115);
            this.nudNota.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudNota.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNota.Name = "nudNota";
            this.nudNota.Size = new System.Drawing.Size(120, 20);
            this.nudNota.TabIndex = 2;
            this.nudNota.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblComentario
            // 
            this.lblComentario.AutoSize = true;
            this.lblComentario.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComentario.Location = new System.Drawing.Point(100, 151);
            this.lblComentario.Name = "lblComentario";
            this.lblComentario.Size = new System.Drawing.Size(75, 15);
            this.lblComentario.TabIndex = 3;
            this.lblComentario.Text = "Comentário:";
            // 
            // txtComentario
            // 
            this.txtComentario.Location = new System.Drawing.Point(181, 151);
            this.txtComentario.Multiline = true;
            this.txtComentario.Name = "txtComentario";
            this.txtComentario.Size = new System.Drawing.Size(220, 98);
            this.txtComentario.TabIndex = 4;
            // 
            // btnSalvarAvaliacao
            // 
            this.btnSalvarAvaliacao.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvarAvaliacao.Location = new System.Drawing.Point(219, 273);
            this.btnSalvarAvaliacao.Name = "btnSalvarAvaliacao";
            this.btnSalvarAvaliacao.Size = new System.Drawing.Size(121, 23);
            this.btnSalvarAvaliacao.TabIndex = 5;
            this.btnSalvarAvaliacao.Text = "Enviar Avaliação";
            this.btnSalvarAvaliacao.UseVisualStyleBackColor = true;
            this.btnSalvarAvaliacao.Click += new System.EventHandler(this.btnSalvarAvaliacao_Click);
            // 
            // btnCancelarAvaliacao
            // 
            this.btnCancelarAvaliacao.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelarAvaliacao.Location = new System.Drawing.Point(219, 318);
            this.btnCancelarAvaliacao.Name = "btnCancelarAvaliacao";
            this.btnCancelarAvaliacao.Size = new System.Drawing.Size(121, 23);
            this.btnCancelarAvaliacao.TabIndex = 6;
            this.btnCancelarAvaliacao.Text = "Cancelar";
            this.btnCancelarAvaliacao.UseVisualStyleBackColor = true;
            this.btnCancelarAvaliacao.Click += new System.EventHandler(this.btnCancelarAvaliacao_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.lblTituloAvaliacao);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(556, 86);
            this.panel1.TabIndex = 7;
            // 
            // FormAvaliacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(552, 450);
            this.Controls.Add(this.btnCancelarAvaliacao);
            this.Controls.Add(this.btnSalvarAvaliacao);
            this.Controls.Add(this.txtComentario);
            this.Controls.Add(this.lblComentario);
            this.Controls.Add(this.nudNota);
            this.Controls.Add(this.lblNota);
            this.Controls.Add(this.panel1);
            this.Name = "FormAvaliacao";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudNota)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTituloAvaliacao;
        private System.Windows.Forms.Label lblNota;
        private System.Windows.Forms.NumericUpDown nudNota;
        private System.Windows.Forms.Label lblComentario;
        private System.Windows.Forms.TextBox txtComentario;
        private System.Windows.Forms.Button btnSalvarAvaliacao;
        private System.Windows.Forms.Button btnCancelarAvaliacao;
        private System.Windows.Forms.Panel panel1;
    }
}