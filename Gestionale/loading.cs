using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace Gestionale
{
    public partial class loading : Form
    {
        public loading()
        {
            InitializeComponent();
        }


        public bool impostato = false;
        private void Form3_Load(object sender, EventArgs e)
        {
            //Controlla se il programma è stato già impostato
            try
            {
                if (Codici.LeggiOpzione("", "profilosalvato") != "" && Codici.LeggiOpzione(Codici.LeggiOpzione("", "percorso") + @"\impostazioni.ini", "nome") != "")
                {
                    bunifuPages1.Visible = false;
                    Application.DoEvents();
                    if (File.Exists(Codici.LeggiOpzione("", "percorso") + @"\workphoto"))
                    {
                        Codici.CaricaImmagine(Codici.LeggiOpzione("", "percorso") + @"\workphoto", pictureBox1);
                    }
                    impostato = true;
                }
            }
            catch { }

            pictureBox1.BackColor = bunifuUserControl1.BackgroundColor;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;

            bunifuTransition1.HideSync(pictureBox1, false, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuTransition1.Hide(bunifuUserControl1, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuTransition1.Hide(bunifuLabel1, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);

            pictureBox1.Image = null;
            if (impostato == true) Close();

            bunifuTransition1.HideSync(bunifuLabel2, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuTransition1.ShowSync(panel1, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);

            TopMost = false;
            bunifuTransition1.Show(paneltitolo, false, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuFormDock1.TitleBarOptions.TitleBarControl = paneltitolo;
        }

        private void cambiapagina(int pagina, Control controllo)
        {
            bunifuTransition1.HideSync(bunifuPages1, false, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuPages1.SetPage(pagina);
            bunifuTransition1.ShowSync(bunifuPages1, false, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuFormDock2.TitleBarOptions.TitleBarControl = controllo;
        }

        private void BunifuImageButton1_Click(object sender, EventArgs e)
        {
            cambiapagina(1, tabPage2);
            if (Codici.LeggiOpzione("", "percorso").Replace(" ", "") != "")
            {
                percorsotextbox.Enabled = true;
                percorsotextbox.ReadOnly = false;
                percorsotextbox.Text = Codici.LeggiOpzione("", "percorso");
                percorso = percorsotextbox.Text;
            }
        }

        //Cartella decisa
        string percorso;

        private void Retebtn_Click(object sender, EventArgs e)
        {
            filebtn.FadeWhenInactive = true;
            retebtn.FadeWhenInactive = false;

            percorsotextbox.Enabled = true;
            percorsotextbox.Text = "";
            percorsotextbox.ReadOnly = false;
            label4.Text = "Scrivi qui il percorso di rete.";
        }

        private void Filebtn_Click(object sender, EventArgs e)
        {
            retebtn.FadeWhenInactive = true;
            filebtn.FadeWhenInactive = false;

            if (sceglicartella.ShowDialog() == DialogResult.OK)
            {
                percorso = sceglicartella.SelectedPath;
                percorsotextbox.Enabled = true;
                percorsotextbox.Text = percorso;
                percorsotextbox.ReadOnly = true;
                label4.Text = "Questo è il percorso da te scelto.";
                savepercorsobtn.FadeWhenInactive = false;
                savepercorsobtn.Enabled = true;
            }
            else
            {
                retebtn.FadeWhenInactive = false;
                percorso = "";
                percorsotextbox.Text = percorso;
                label4.Text = "Qui apparirà il percorso da te scelto.";
                savepercorsobtn.FadeWhenInactive = true;
                savepercorsobtn.Enabled = false;
            }
        }

        private void Percorsotextbox_TextChange(object sender, EventArgs e)
        {
            if (percorsotextbox.Text.Replace(" ", "") != "")
            {
                savepercorsobtn.FadeWhenInactive = false;
                savepercorsobtn.Enabled = true;
                label4.Text = "Puoi selezionare questo percorso.";
            }
            else
            {
                savepercorsobtn.FadeWhenInactive = true;
                savepercorsobtn.Enabled = false;
                label4.Text = "Questo percorso non va bene...";
            }

            percorso = percorsotextbox.Text;
        }

        private void Savepercorsobtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Crea una cartella
                if (Directory.Exists(percorsotextbox.Text) == false) Directory.CreateDirectory(percorsotextbox.Text);

                //Salva in un file
                Codici.SalvaOpzione("", "percorso", percorsotextbox.Text, false);
                cambiapagina(2, tabPage3);
            }
            catch
            {
                Avviso.Messaggio("Si è verificato un errore durante la generazione della cartella di configurazione, verifica di aver inserito il percorso specificato correttamente.", "Errore generazione cartella", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }  
        }

        private void Nomeutentetextbox_TextChange(object sender, EventArgs e)
        {
            if (nomeutentetextbox.Text.Replace(" ", "") != "")
            {
                nomeutentenext.FadeWhenInactive = false; nomeutentenext.Enabled = true;
            }
            else
            {
                nomeutentenext.FadeWhenInactive = true; nomeutentenext.Enabled = false;
            }
        }

        private void Nomeutentenext_Click(object sender, EventArgs e)
        {
            Codici.SalvaOpzione("", "nome", nomeutentetextbox.Text, false);
            cambiapagina(3, tabPage4);
        }

        private void Maschiobtn_Click(object sender, EventArgs e)
        {
            femminabtn.FadeWhenInactive = true;
            maschiobtn.FadeWhenInactive = false;
            sessobtn.FadeWhenInactive = false; sessobtn.Enabled = true;

            Codici.SalvaOpzione("", "sesso", "maschio", false);
        }

        private void Femminabtn_Click(object sender, EventArgs e)
        {
            maschiobtn.FadeWhenInactive = true;
            femminabtn.FadeWhenInactive = false;
            sessobtn.FadeWhenInactive = false; sessobtn.Enabled = true;

            Codici.SalvaOpzione("", "sesso", "femmina", false);
        }

        private void Sessobtn_Click(object sender, EventArgs e)
        {
            //Carica i colori
            grandeur.Image = Codici.DaimmagineaRGB("grandeur", false);
            bang.Image = Codici.DaimmagineaRGB("bang", false);
            sunkist.Image = Codici.DaimmagineaRGB("sunkist", false);
            coal.Image = Codici.DaimmagineaRGB("coal", false);
            shalala.Image = Codici.DaimmagineaRGB("shalala", false);
            purpleline.Image = Codici.DaimmagineaRGB("purpleline", false);
            love.Image = Codici.DaimmagineaRGB("love", false);
            shadegray.Image = Codici.DaimmagineaRGB("shadegray", false);

            cambiapagina(4, tabPage5);
        }

        private void ImmaginiGradient(object sender, EventArgs e)
        {
            Bunifu.UI.WinForms.BunifuImageButton panel = ((Bunifu.UI.WinForms.BunifuImageButton)sender);
            
            Codici.SalvaOpzione("", "colore", panel.Name, false);
            pannelloesempiogradient.Image = panel.Image;

            panel2.BringToFront();
            bunifuTransition1.Show(cambiacolorebtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuTransition1.Show(panel2, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            nextcoloribtn.FadeWhenInactive = false; nextcoloribtn.Enabled = true;
        }

        private void Cambiacolorebtn_Click(object sender, EventArgs e)
        {
            bunifuTransition1.Hide(cambiacolorebtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            bunifuTransition1.HideSync(panel2, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            nextcoloribtn.FadeWhenInactive = true; nextcoloribtn.Enabled = false;
        }

        private void Nextcoloribtn_Click(object sender, EventArgs e)
        {
            bunifuCards1.Visible = false;
            cambiapagina(5, tabPage6);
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

        private void Nextpasswordbtn_Click(object sender, EventArgs e)
        {
            if (passwordtextbox.Text.Replace(" ", "") != "") Codici.SalvaOpzione("", "password", passwordtextbox.Text, false);
            else Codici.SalvaOpzione("", "password", "", false);
            cambiapagina(6, tabPage7);
        }

        private void Profili(object sender, EventArgs e)
        {
            Bunifu.UI.WinForms.BunifuImageButton button = ((Bunifu.UI.WinForms.BunifuImageButton)sender);

            try { button.Image.Save(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", ImageFormat.Png); }
            catch
            {
                Avviso.Messaggio("Non sono riuscito a salvare la foto profilo selezionata! Riprova...", "Oh no ...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            profilefotoselected.Image = button.Image;
            panel4.BringToFront();
            bunifuTransition1.Show(selectanotherfotobtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            panel4.Visible = true;
            nextprofilefotobtn.FadeWhenInactive = false; nextprofilefotobtn.Enabled = true;
        }

        private void Profilefotoselect_Click(object sender, EventArgs e)
        {
            if (sceglifoto.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    profilefotoselected.Image = Image.FromFile(sceglifoto.FileName);
                    profilefotoselected.Image.Save(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", ImageFormat.Png);

                    panel4.BringToFront();
                    bunifuTransition1.Show(selectanotherfotobtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
                    panel4.Visible = true;
                    nextprofilefotobtn.FadeWhenInactive = false; nextprofilefotobtn.Enabled = true;
                }
                catch
                {
                    Avviso.Messaggio("Non sono riuscito a salvare la foto profilo selezionata! Riprova...", "Oh no ...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void Selectanotherfotobtn_Click(object sender, EventArgs e)
        {
            bunifuTransition1.Hide(selectanotherfotobtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            panel4.Visible = false;

            profilefotoselected.Image = null;
            nextprofilefotobtn.FadeWhenInactive = true; nextprofilefotobtn.Enabled = false;
        }

        private void Nextprofilefotobtn_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            createdprofile.Image = profilefotoselected.Image;
            cambiapagina(7, tabPage8);
            profilefotoselected.Image = null;
            Codici.SalvaOpzione("", "profilosalvato", "true", false);
        }

        private void Profilecreatednext_Click(object sender, EventArgs e)
        {
            if (Codici.LeggiOpzione(percorso + @"\impostazioni.ini", "nome") != "")
            {
                cambiapagina(10, tabPage11);
            }
            else
            {
                cambiapagina(8, tabPage9);
            }
        }

        private void Lavoronextbtn_Click(object sender, EventArgs e)
        {
            if (lavorotextbox.Text.Replace(" ", "") == "")
            {
                Avviso.Messaggio("Prima di proseguire, inserisci il nome della tua organizzazione nel campo di testo.", "Ehi aspetta!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Codici.SalvaOpzione(percorso + @"\impostazioni.ini", "nome", lavorotextbox.Text, false);
            cambiapagina(9, tabPage10);
        }

        private void Iconselectlavoro_Click(object sender, EventArgs e)
        {
            if (sceglifoto.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    lavoroselectedicon.Image = Image.FromFile(sceglifoto.FileName);
                    lavoroselectedicon.Image.Save(percorso + @"\workphoto", ImageFormat.Png);

                    panel5.BringToFront();
                    bunifuTransition1.Show(selezionalatraiconabtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
                    bunifuTransition1.ShowSync(panel5, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
                    nextlavoroiconbtn.FadeWhenInactive = false; nextlavoroiconbtn.Enabled = true;
                }
                catch
                {
                    Avviso.Messaggio("Non sono riuscito a salvare la foto profilo selezionata! Riprova...", "Oh no ...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void Selezionalatraiconabtn_Click(object sender, EventArgs e)
        {
            bunifuTransition1.Hide(selezionalatraiconabtn, true, Bunifu.UI.WinForms.BunifuAnimatorNS.Animation.Transparent);
            panel5.Visible = false;
            panel5.SendToBack();

            lavoroselectedicon.Image = null;
            if (File.Exists(percorso + @"\workphoto"))
            {
                File.Delete(percorso + @"\workphoto");
            }
        }

        private void Nextlavoroiconbtn_Click(object sender, EventArgs e)
        {
            cambiapagina(10, tabPage11);
        }

        private void BunifuImageButton2_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Minimizebtn_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
    }
}
