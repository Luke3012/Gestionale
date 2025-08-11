using System;
using System.Windows.Forms;

namespace Gestionale
{
    public partial class logoutclose : Form
    {
        public logoutclose()
        {
            InitializeComponent();
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Label3_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Abort;
            Close();
        }

        private void Logoutclose_Load(object sender, EventArgs e)
        {
            BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
            usernamelbl.Text = usernamelbl.Text.Replace("[Nome]", Codici.LeggiOpzione("", "nome"));
        }
    }

    public static class Logout
    {
        public static DialogResult logout()
        {
            using (var form = new logoutclose())
            {
                return form.ShowDialog();
            }
        }
    }
}
