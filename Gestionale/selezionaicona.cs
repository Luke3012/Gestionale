using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gestionale
{
    public partial class selezionaicona : Form
    {
        public selezionaicona()
        {
            InitializeComponent();
        }

        private void Nobtn_Click(object sender, EventArgs e)
        {
            panel4.Visible = false;
            profilefotoselected.Image = null;
            SelezionaIcona.ueo = null;
        }

        private void Okbtn_Click(object sender, EventArgs e)
        {
            SelezionaIcona.ueo = profilefotoselected.Image;
            Close();
        }

        private void Selezionaicona_Load(object sender, EventArgs e)
        {
            paneltitolo.BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
        }

        private void IconaSelezionata(object sender, EventArgs e)
        {
            Bunifu.UI.WinForms.BunifuImageButton button = ((Bunifu.UI.WinForms.BunifuImageButton)sender);

            profilefotoselected.Image = button.Image;
            panel4.BringToFront();
            panel4.Visible = true;
        }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            SelezionaIcona.ueo = null;
            Close();
        }
    }

    public static class SelezionaIcona
    {
        public static Image ueo = null;
        public static Image Mostra()
        {
            using (var form = new selezionaicona())
            {
                form.ShowDialog();

                return ueo;
            }
        }
    }
}
