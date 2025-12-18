using System;
using System.Data.SqlClient;
using System.Windows.Forms;


using HelpMateApp.UI;             
using HelpMateApp.UI.Theming;     

namespace HelpMate.desktop
{
    public partial class FormAvaliacao : BaseForm
    {
        private readonly string connectionString;
        private readonly int chamadoId;
        private readonly string currentUserId;

        public FormAvaliacao(int idChamado, string connectionString, string userId)
        {
            InitializeComponent();

            this.chamadoId = idChamado;
            this.connectionString = connectionString;
            this.currentUserId = userId;

            
            Text = "Avaliar Atendimento";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;

            
            if (nudNota != null)
            {
                nudNota.Minimum = 1;
                nudNota.Maximum = 5;
                nudNota.Value = 5;
            }

            
            if (btnSalvarAvaliacao != null) btnSalvarAvaliacao.Tag = "primary";
            if (btnCancelarAvaliacao != null) btnCancelarAvaliacao.Tag = "ghost";

            
            if (btnSalvarAvaliacao != null) this.AcceptButton = btnSalvarAvaliacao;
            if (btnCancelarAvaliacao != null) this.CancelButton = btnCancelarAvaliacao;

            
            AppStyle.Apply(this);
        }

        private void btnSalvarAvaliacao_Click(object sender, EventArgs e)
        {
            int nota = nudNota != null ? (int)nudNota.Value : 5;
            string comentario = txtComentario != null ? txtComentario.Text.Trim() : string.Empty;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    
                    string sql = @"
                        INSERT INTO Avaliacoes (ID_Chamado, Nota, Comentario, Data_Avaliacao)
                        VALUES (@idChamado, @nota, @comentario, GETDATE());
                    ";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idChamado", chamadoId);
                        cmd.Parameters.AddWithValue("@nota", nota);
                        cmd.Parameters.AddWithValue("@comentario", (object)comentario ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    
                }

                MessageBox.Show("Avaliação enviada. Obrigado pelo feedback!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar avaliação: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelarAvaliacao_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void lblTituloAvaliacao_Click(object sender, EventArgs e)
        {

        }
    }
}