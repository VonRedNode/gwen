using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gwen_salon_actual
{
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption, string defaultText = "")
        {
            Form prompt = new Form()
            {
                Width = 350,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label lbl = new Label() { Left = 10, Top = 10, Text = text, AutoSize = true };
            TextBox txt = new TextBox() { Left = 10, Top = 40, Width = 300, Text = defaultText };
            Button ok = new Button() { Text = "OK", Left = 150, Width = 80, Top = 70, DialogResult = DialogResult.OK };
            ok.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(lbl);
            prompt.Controls.Add(txt);
            prompt.Controls.Add(ok);
            prompt.AcceptButton = ok;

            return prompt.ShowDialog() == DialogResult.OK ? txt.Text : "";
        }
    }
}
