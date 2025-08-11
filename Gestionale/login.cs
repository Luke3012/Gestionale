using System;
using System.IO;
using System.Windows.Forms;

namespace Gestionale
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        public string percorso;
        public string password;
        private void Login_Load(object sender, EventArgs e)
        {
            Hide();
            using (loading frm = new loading())
            {
                frm.ShowDialog();
                if (frm.impostato == false) Close();
            }
            BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
            Show();
            WindowState = System.Windows.Forms.FormWindowState.Normal;
            loadingpanel.BringToFront();

            Application.DoEvents();
            CaricaInformazioni();
            loadingpanel.Visible = false;

            if (Codici.LeggiOpzione("", "autoaccedi") == "true") Loginbtn_Click(null, null);
        }

        private void CaricaInformazioni()
        {
            percorso = Codici.LeggiOpzione("", "percorso");
            password = Codici.LeggiOpzione("", "password");
            if (password == "")
            {
                loginbtn.Top = passwordtextbox.Top;
                passwordtextbox.Visible = false;
            }
            else
            {
                loginbtn.Top = 304;
                passwordtextbox.Visible = true;
            }
            usernamelbl.Text = Codici.LeggiOpzione("", "nome");
            negoziolbl.Text = Codici.LeggiOpzione(percorso + @"\impostazioni.ini", "nome");
            fraselbl.Text = "Accedi alla piattaforma di " + negoziolbl.Text;
            Codici.CaricaImmagine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", profilepic);
            if (File.Exists(percorso + @"\workphoto")) Codici.CaricaImmagine(percorso + @"\workphoto", negoziopic);

            //Carica impostazioni
            loadsettings();
        }
        private void Loginbtn_Click(object sender, EventArgs e)
        {
            if (passwordtextbox.Text != password)
            {
                return;
            }

            passwordtextbox.Text = "";
            Hide();
            using (gestisci frm = new gestisci())
            {
                frm.ShowDialog();
                BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
            }

            CaricaInformazioni();
            Show();
        }

        private void Settingsbtn_Click(object sender, EventArgs e)
        {
            if (settingspanel.Visible == false)
            {
                spostapanel.TitleBarOptions.TitleBarControl = settingspanel;
                settingspanel.Visible = true;
                settingspanel.BringToFront();
            }
            else
            {
                Closesettings_Click(null, null);
            }
        }

        private void Exitbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Autoaccediswitch_OnValuechange(object sender, EventArgs e)
        {
            if (autoaccediswitch.Value == true) { Codici.SalvaOpzione("", "autoaccedi", "true", false); }
            else { Codici.SalvaOpzione("", "autoaccedi", "", true);}
        }

        private void Closesettings_Click(object sender, EventArgs e)
        {
            spostapanel.TitleBarOptions.TitleBarControl = paneldefault;
            settingspanel.Visible = false;
        }

        private void loadsettings()
        {
            if (Codici.LeggiOpzione("", "autoaccedi") == "true") autoaccediswitch.Value = true;
            else autoaccediswitch.Value = false;
        }

        private void Restorebtn_Click(object sender, EventArgs e)
        {
            if (Avviso.Messaggio("Sei sicuro/a di voler resettare le impostazioni del login?", "Sicuro?", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                restoresettings();
                loadsettings();
                Avviso.Messaggio("Impostazioni resettate con successo.", "Fatto.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void restoresettings()
        {
            Codici.SalvaOpzione("", "autoaccedi", "", true);
        }
    }
}
