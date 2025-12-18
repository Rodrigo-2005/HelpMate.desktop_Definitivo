using System;
using System.ComponentModel; 
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


using HelpMateApp.UI;             
using HelpMateApp.UI.Theming;     

namespace HelpMate.desktop
{
    public partial class LoginForm : BaseForm
    {
        
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=HelpMateDB;Trusted_Connection=True;";

        public LoginForm()
        {
            InitializeComponent();

            
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            
            Text = "HelpMate • Login";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(720, 440);

            
            if (btnLogin != null) this.AcceptButton = btnLogin;
            if (btnSair != null) this.CancelButton = btnSair;

            
            if (btnLogin != null) { btnLogin.Tag = "primary"; if (string.IsNullOrWhiteSpace(btnLogin.Text)) btnLogin.Text = "Entrar"; }
            if (btnSair != null) { btnSair.Tag = "ghost"; if (string.IsNullOrWhiteSpace(btnSair.Text)) btnSair.Text = "Sair"; }

            
            if (txtSenha != null)
            {
                txtSenha.UseSystemPasswordChar = true;
                txtSenha.Margin = new Padding(0, 0, 0, 8);
            }
            if (txtUsuario != null) txtUsuario.Margin = new Padding(0, 0, 0, 8);
            if (cmbRole != null) cmbRole.FlatStyle = FlatStyle.Flat;

            
            var pnlMain = this.Controls.OfType<Panel>()
                                       .FirstOrDefault(p => !(p.Tag is string t && t.Equals("header", StringComparison.OrdinalIgnoreCase)));
            if (pnlMain != null && (pnlMain.Tag == null || !pnlMain.Tag.ToString().Equals("surface", StringComparison.OrdinalIgnoreCase)))
                pnlMain.Tag = "surface";

            
            var pnlHeader = this.Controls.Find("pnlHeaderBar", true).FirstOrDefault() as Panel;
            if (pnlHeader != null)
            {
                pnlHeader.Tag = "header";

                
                var logo = this.Controls.Find("picLogo", true).FirstOrDefault() as Control;
                var brand = this.Controls.Find("lblBrand", true).FirstOrDefault() as Control;

                MoveIntoHeader(pnlHeader, logo);
                MoveIntoHeader(pnlHeader, brand);

                
                NormalizeHeaderColors(pnlHeader);
            }

            
            var pic = this.Controls.Find("picLogo", true).FirstOrDefault() as PictureBox;
            if (pic != null)
            {
                try
                {
                    pic.Image = Properties.Resources.Logo_HelpMate; 
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.BackColor = Color.Transparent;
                }
                catch { /* defensivo */ }
            }

           
            var lbl = this.Controls.Find("lblBrand", true).FirstOrDefault() as Label;
            if (lbl != null)
            {
                if (string.IsNullOrWhiteSpace(lbl.Text)) lbl.Text = "HelpMate";
                lbl.ForeColor = AppStyle.Theme.TextPrimary;
                lbl.BackColor = Color.Transparent;
                if (lbl.Font == null || lbl.Font.Name != AppStyle.Theme.FontFamily)
                    lbl.Font = new Font(AppStyle.Theme.FontFamily, 22f, FontStyle.Bold);
            }

            
            if (cmbRole != null)
            {
                cmbRole.Items.Clear();
                cmbRole.Items.Add("Usuario");
                cmbRole.Items.Add("Agente");
                cmbRole.Items.Add("Administrador");
                if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string idUsuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text; 
            string roleEscolhido = cmbRole.SelectedItem.ToString();

            if (string.IsNullOrEmpty(idUsuario) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Informe usuário e senha.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"
                        SELECT SenhaHash, Role, Nome
                        FROM Usuarios
                        WHERE ID_Usuario = @idUsuario;
                    ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idUsuario", idUsuario);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                byte[] senhaHashNoBD = reader["SenhaHash"] as byte[];
                                string roleNoBD = reader["Role"] != DBNull.Value ? reader["Role"].ToString() : null;
                                string nome = reader["Nome"] != DBNull.Value ? reader["Nome"].ToString() : null;

                                if (!string.Equals(roleNoBD, roleEscolhido, StringComparison.OrdinalIgnoreCase))
                                {
                                    MessageBox.Show("Role selecionado não corresponde ao cadastrado.", "Erro de Autenticação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                byte[] senhaHashComputada = System.Security.Cryptography.SHA256.Create()
                                    .ComputeHash(System.Text.Encoding.UTF8.GetBytes(senha));

                                bool senhaOK = senhaHashNoBD != null && senhaHashNoBD.Length == senhaHashComputada.Length;
                                if (senhaOK)
                                {
                                    for (int i = 0; i < senhaHashComputada.Length; i++)
                                    {
                                        if (senhaHashComputada[i] != senhaHashNoBD[i]) { senhaOK = false; break; }
                                    }
                                }

                                if (senhaOK)
                                {
                                    MessageBox.Show("Bem-vindo, " + nome + "!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    SessaoUsuario.SetSession(idUsuario, nome, roleNoBD);

                                    this.Hide();

                                    if (roleNoBD != null && roleNoBD.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var fAdmin = new FormAdmin(idUsuario);
                                        fAdmin.Show();
                                    }
                                    else if (roleNoBD != null && roleNoBD.Equals("Agente", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var fAgente = new FormAgente(idUsuario);
                                        fAgente.Show();
                                    }
                                    else
                                    {
                                        var fUsuario = new FormUsuario(idUsuario);
                                        fUsuario.Show();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Usuário ou senha inválidos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Usuário não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        
        private static void MoveIntoHeader(Panel header, Control child)
        {
            if (child == null || header == null) return;
            if (child.Parent == header) return;

            var screen = child.Parent.PointToScreen(child.Location);
            var newLoc = header.PointToClient(screen);

            child.Parent = header;   
            child.Location = newLoc; 
            child.BackColor = Color.Transparent;
        }

        
        private void NormalizeHeaderColors(Control header)
        {
            header.BackColor = AppStyle.Theme.HeaderBar;
            if (header is Panel ph)
            {
                ph.BorderStyle = BorderStyle.None;
                ph.Padding = new Padding(0);
                ph.Margin = new Padding(0);
            }

            foreach (Control ch in header.Controls)
            {
                if (ch is Label || ch is LinkLabel || ch is PictureBox)
                {
                    ch.BackColor = Color.Transparent;
                }
                else if (ch is Panel p)
                {
                    p.Tag = "header";
                    p.BackColor = AppStyle.Theme.HeaderBar;
                    p.BorderStyle = BorderStyle.None;
                    NormalizeHeaderColors(p); 
                }
                else
                {
                    ch.BackColor = Color.Transparent;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}