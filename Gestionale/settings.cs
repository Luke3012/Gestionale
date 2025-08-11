using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Gestionale
{
    public partial class settings : Form
    {
        public settings()
        {
            InitializeComponent();
        }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        string percorso;
        string nome;
        string password;
        TabPage pannello;
        private void Settings_Load(object sender, EventArgs e)
        {
            BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
            Application.DoEvents();

            //Carica le informazioni
            percorso = Codici.LeggiOpzione("", "percorso");
            nome = Codici.LeggiOpzione("", "nome");
            password = Codici.LeggiOpzione("", "password");
            labelpic.Text = "Ciao " + nome + ".";
            nomeutentetextbox.Text = nome;
            passwordtextbox.Text = password;
            if (password == "") Applynewpassword_Click(null, null);
            Codici.CaricaImmagine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", createdprofile);

            //Carica i colori
            grandeur.Image = Codici.DaimmagineaRGB("grandeur", false);
            bang.Image = Codici.DaimmagineaRGB("bang", false);
            sunkist.Image = Codici.DaimmagineaRGB("sunkist", false);
            coal.Image = Codici.DaimmagineaRGB("coal", false);
            shalala.Image = Codici.DaimmagineaRGB("shalala", false);
            purpleline.Image = Codici.DaimmagineaRGB("purpleline", false);
            love.Image = Codici.DaimmagineaRGB("love", false);
            shadegray.Image = Codici.DaimmagineaRGB("shadegray", false);

            //Impostazioni login
            if (Codici.LeggiOpzione("", "autoaccedi") == "true") autoaccediswitch.Value = true;
            else autoaccediswitch.Value = false;

            //Negozio
            labelazienda.Text = Codici.LeggiOpzione(percorso + @"\impostazioni.ini", "nome");
            lavorotextbox.Text = labelazienda.Text;
            Codici.CaricaImmagine(percorso + @"\workphoto", workpic);
        }
        private bool cambiapagina(int pagina, int top, TabPage page)
        {
            pagina -= 1;
            if (pagine.SelectedIndex == pagina) return false;
            pannello = page;

            if (top > -1) selezionatopanel.Top = top;
            pagine.SetPage(pagina);

            return true;
        }

        private void Profilobtn_Click(object sender, EventArgs e)
        {
            cambiapagina(1, profilobtn.Top, profilo);
        }

        private void Generalibtn_Click(object sender, EventArgs e)
        {
            cambiapagina(2, generalibtn.Top, generali);
        }

        private void Schermataloginbtn_Click(object sender, EventArgs e)
        {
            cambiapagina(3, schermataloginbtn.Top, schermatalogin);
        }

        private void Ripristinobtn_Click(object sender, EventArgs e)
        {
            cambiapagina(4, ripristinobtn.Top, ripristino);
        }

        private void Lavorobtn_Click(object sender, EventArgs e)
        {
            cambiapagina(5, lavorobtn.Top, lavoro);
        }

        private void Selectprofileiconbtn_Click(object sender, EventArgs e)
            {
                Image img = SelezionaIcona.Mostra();
                if (img != null)
                {
                    try
                    {
                        createdprofile.Image = img;
                        createdprofile.Image.Save(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", ImageFormat.Png);
                    }
                    catch
                    {
                        Avviso.Messaggio("Si è verificato un errore durante l'applicazione della nuova icona-profilo", "Oh no...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            private void Profilefotoselect_Click(object sender, EventArgs e)
            {
                if (sceglifoto.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Copy(sceglifoto.FileName, Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", true);
                        Codici.CaricaImmagine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", createdprofile);
                    }
                    catch
                    {
                        Avviso.Messaggio("Si è verificato un errore durante l'applicazione della nuova foto-profilo", "Oh no...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        private void Applynewname_Click(object sender, EventArgs e)
            {
                if (applynewname.ButtonText == "Modifica")
                {
                    applynewname.ButtonText = "Applica";
                    nomeutentetextbox.Enabled = true;
                }
                else
                {
                    if (nomeutentetextbox.Text.Replace(" ", "") != "")
                    {
                        Codici.SalvaOpzione("", "nome", nomeutentetextbox.Text, false);
                        nome = nomeutentetextbox.Text;
                        labelpic.Text = "Ciao " + nome + ".";
                    }
                    else
                    {
                        nomeutentetextbox.Text = nome;
                    }
                    
                    applynewname.ButtonText = "Modifica";
                    nomeutentetextbox.Enabled = false;
                }
            }

        private void Showhidepassordbtn_Click(object sender, EventArgs e)
        {
            if (showhidepassordbtn.ButtonText.Contains("Mostra"))
            {
                passwordtextbox.UseSystemPasswordChar = false;
                passwordtextbox.PasswordChar = '\0';
                showhidepassordbtn.ButtonText = "Nascondi Password";
            }
            else
            {
                passwordtextbox.UseSystemPasswordChar = true;
                showhidepassordbtn.ButtonText = "Mostra Password";
            }
        }

        private void Applynewpassword_Click(object sender, EventArgs e)
        {
            if (applynewpassword.ButtonText == "Modifica")
            {
                applynewpassword.ButtonText = "Applica";
                passwordtextbox.Enabled = true;
            }
            else
            {
                if (passwordtextbox.Text.Replace(" ", "") == "" && password != "")
                {
                    if (Avviso.Messaggio("Sei sicuro di voler rimuovere la password dal tuo Account?", "Aspetta ...", MessageBoxButtons.YesNo, MessageBoxIcon.Question, "Sì, acconsento.", "No, ho sbagliato!") == DialogResult.Yes)
                    {
                        Codici.SalvaOpzione("", "password", "", false);
                        passwordtextbox.Text = "";
                    }
                    else
                    {
                        return;
                    }
                }
                else if (passwordtextbox.Text.Replace(" ", "") != "")
                {
                    Codici.SalvaOpzione("", "password", passwordtextbox.Text, false);
                }

                password = passwordtextbox.Text;
                applynewpassword.ButtonText = "Modifica";
                passwordtextbox.Enabled = false;
            }
            
        }
        
        private void ImmaginiGradient(object sender, EventArgs e)
        {
            Bunifu.UI.WinForms.BunifuImageButton panel = ((Bunifu.UI.WinForms.BunifuImageButton)sender);
            Codici.SalvaOpzione("", "colore", panel.Name, false);
            BackgroundImage = panel.Image;
        }

        private void Autoaccediswitch_OnValuechange(object sender, EventArgs e)
        {
            if (autoaccediswitch.Value == true) { Codici.SalvaOpzione("", "autoaccedi", "true", false); }
            else { Codici.SalvaOpzione("", "autoaccedi", "", true); }
        }

        private void Resetconfigbtn_Click(object sender, EventArgs e)
        {
            if (Avviso.Messaggio("Sei sicuro/a di voler cominciare da capo la configurazione del programma?", "Sicuro?", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                try
                {
                    //Ripristina le opzioni di default
                    restoresettings();

                    Codici.SalvaOpzione("", "profilosalvato", "", true);
                    Avviso.Messaggio("Tutto fatto, riavvio il programma.", "Riconfigurazione riuscita.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    Avviso.Messaggio("Si è verificato un errore durante la riconfigurazione dell'utente. Riavvio.", "Riconfigurazione non riuscita.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                Application.Restart();
            }
        }

        public void restoresettings()
        {
            Codici.SalvaOpzione("", "autoaccedi", "", true);
        }

        private void Applynewworkname_Click(object sender, EventArgs e)
        {
            if (applynewworkname.ButtonText == "Modifica")
            {
                applynewworkname.ButtonText = "Applica";
                lavorotextbox.Enabled = true;
            }
            else
            {
                if (lavorotextbox.Text.Replace(" ", "") != "")
                {
                    Codici.SalvaOpzione(percorso + @"\impostazioni.ini", "nome", lavorotextbox.Text, false);
                    labelazienda.Text = lavorotextbox.Text;
                }
                else
                {
                    lavorotextbox.Text = labelazienda.Text;
                }

                applynewworkname.ButtonText = "Modifica";
                lavorotextbox.Enabled = false;
            }
        }

        private void Selectworkicon_Click(object sender, EventArgs e)
        {
            Image img = SelezionaIcona.Mostra();
            if (img != null)
            {
                try
                {
                    workpic.Image = img;
                    workpic.Image.Save(percorso + @"\workphoto", ImageFormat.Png);
                }
                catch
                {
                    Avviso.Messaggio("Si è verificato un errore durante l'applicazione della nuova icona selezionata...", "Oh no...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Selectworkfoto_Click(object sender, EventArgs e)
        {
            if (sceglifoto.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(sceglifoto.FileName, percorso + @"\workphoto", true);
                    Codici.CaricaImmagine(percorso + @"\workphoto", workpic);
                }
                catch
                {
                    Avviso.Messaggio("Si è verificato un errore durante l'applicazione dell'icona selezionata...", "Oh no...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
