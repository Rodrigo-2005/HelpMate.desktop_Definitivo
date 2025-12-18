using System;
using System.Drawing;
using System.Windows.Forms;

namespace HelpMate.desktop
{
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 500,
                Height = 220,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, AutoSize = true };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 440, Height = 80, Multiline = true, ScrollBars = ScrollBars.Vertical };
            Button confirmation = new Button() { Text = "OK", Left = 300, Width = 80, Top = 140, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Cancelar", Left = 390, Width = 80, Top = 140, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            var dr = prompt.ShowDialog();
            if (dr == DialogResult.OK)
            {
                return inputBox.Text.Trim();
            }
            return null;
        }
    }
}
