using System;
using System.Windows.Forms;

namespace Gestionale
{
    internal partial class Messaggio : Form
    {
        public Messaggio(string messaggio, string titolo, MessageBoxButtons buttons, MessageBoxIcon icon, string testookyes, string testono)
        {
            InitializeComponent();

            BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
            Application.DoEvents();

            if (buttons == MessageBoxButtons.YesNo) yesnopanel.Visible = true;
            if (buttons == MessageBoxButtons.OK) pannellook.Visible = true;
            if (testookyes.Replace(" ", "") != "") { okbtn.Text = testookyes; yesbtn.Text = testookyes; }
            if (testono.Replace(" ", "") != "") { nobtn.Text = testono; }

            titolomsg.Text = titolo;
            messaggiolbl.Text = messaggio;
        }

        private void Okbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Messaggio_Load(object sender, EventArgs e)
        {

        }

        private void Yesbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
            Close();
        }

        private void Nobtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            Close();
        }
    }

    public static class Avviso
    {
        public static DialogResult Messaggio(string messaggio, string titolo, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            using (var form = new Messaggio(messaggio, titolo, buttons, icon, "", ""))
            {
                return form.ShowDialog();
            }
        }

        public static DialogResult Messaggio(string messaggio, string titolo)
        {
            using (var form = new Messaggio(messaggio, titolo, MessageBoxButtons.OK, MessageBoxIcon.Information, "", ""))
            {
                return form.ShowDialog();
            }
        }

        public static DialogResult Messaggio(string messaggio, string titolo, MessageBoxButtons buttons, MessageBoxIcon icon, string testookyes, string testono)
        {
            using (var form = new Messaggio(messaggio, titolo, buttons, icon, testookyes, testono))
            {
                return form.ShowDialog();
            }
        }
    }
}