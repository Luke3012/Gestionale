using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.UI.WinForms.BunifuAnimatorNS;

namespace Gestionale
{
    public partial class gestisci : Form
    {
        string percorso;
        string nome;
        string negozio;

        public gestisci()
        {
            InitializeComponent();
        }

        private void Gestisci_Load(object sender, EventArgs e)
        {
            // Carica alcune cose
            percorso = Codici.LeggiOpzione("", "percorso");
            Codici.percorso = percorso;

            InformazioniHome();
        }

        private bool cambiapagina(int pagina, int top)
        {
            pagina -= 1;
            if (pannelloazioni.Visible && pagina > -1) animazione.Hide(pannelloazioni, false);
            if (pagine.SelectedIndex == pagina) return false;
            if (controllaseoperazione())
            {
                if (Avviso.Messaggio("Sei sicuro/a di voler annullare l'ultima operazione?", "Desideri annullare l'operazione?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, "Sì, annulla.", "No, aspetta!") != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (top > -1) selezionatopanel.Top = top;
            if (pagina > -1) pagine.SetPage(pagina);

            return true;
        }

        public bool controllaseoperazione()
        {
            if (shadowpaneladdpromemoria.Visible || shadowpanelpromemoriaopen.Visible) return true;

            return false;
        }

        private void Homebtn_Click(object sender, EventArgs e)
        {
            cambiapagina(1, homebtn.Top);
        }

        private void Clientibtn_Click(object sender, EventArgs e)
        {
            if (cambiapagina(4, clientibtn.Top) == true)
            {
                paneladdcliente.Visible = false;
                ListClienti();
            }
        }

        private void Prodottibtn_Click(object sender, EventArgs e)
        {
            cambiapagina(2, prodottibtn.Top);
        }

        private void Promemoriabtn_Click(object sender, EventArgs e)
        {
            if (cambiapagina(3, promemoriabtn.Top) == true)
            {
                shadowpaneladdpromemoria.Visible = false;
                shadowpanelpromemoriaopen.Visible = false;
                ListPromemoria();
            }
        }

        private void Aggiungibtn_Click(object sender, EventArgs e)
        {
            if (pannelloazioni.Visible == false)
            {
                pannelloazioni.BringToFront();
                animazione.Show(pannelloazioni, false);
            }
            else
            {
                animazione.Hide(pannelloazioni, false);
            }
        }

        private void Pannelloazioni_MouseLeave(object sender, EventArgs e) { if (pannelloazioni.Visible) animazione.Hide(pannelloazioni, false); }

        private void Closebtn_Click(object sender, EventArgs e)
        {
            DialogResult result = Logout.logout();
            if (result == DialogResult.OK)
            {
                Application.Exit();
            }
            else if (result == DialogResult.Cancel)
            {
                Close();
            }
        }

        private void Minimizebtn_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        #region Home
        private void Settingsbtn_Click(object sender, EventArgs e)
        {
            using (settings frm = new settings())
            {
                frm.ShowDialog();
                InformazioniHome();
            }
        }

        private void InformazioniHome()
        {
            nome = Codici.LeggiOpzione("", "nome");
            negozio = Codici.LeggiOpzione(percorso + @"\impostazioni.ini", "nome");
            BackgroundImage = Codici.DaimmagineaRGB(Codici.LeggiOpzione("", "colore"), true);
            Codici.CaricaImmagine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\profilephoto", profilepic);
            labelpic.Text = "Ciao " + nome + ".";
        }
        #endregion

        #region Promemoria
        private void Promemoriarapidobtn_Click(object sender, EventArgs e)
        {
            if (cambiapagina(-1, -1) == true)
            {
                Promemoriabtn_Click(null, null);
                Addpromemoria_Click(null, null);
            }
        }

        private void ListPromemoria()
        {
            textpromemorialist.Text = "Promemoria di " + negozio + ".";
            panellistpromemoria.Controls.Clear();

            //Aggiungi alcuni promemoria casuali
            int left = 10;
            int adesso = left;
            if (Directory.Exists(percorso + @"\promemoria") == false) Directory.CreateDirectory(percorso + @"\promemoria");
            foreach (string subdir in Directory.GetDirectories(percorso + @"\promemoria"))
            {
                string[] splitter = subdir.Split('\\');
                string id = splitter[splitter.Length - 1];
                Panel bell = AggiungiPannelloPromemoria(225, 200, id);
                panellistpromemoria.Controls.Add(bell);
                bell.Location = new Point(adesso, 3);
                adesso = left + bell.Left + bell.Width;
            }

            totalpromemoria.Text = panellistpromemoria.Controls.Count.ToString();

            //Se non sono stati aggiunti
            if (panellistpromemoria.Controls.Count == 0)
            {
                panellistpromemoria.Controls.Add(panelnopromemoria);
                panelnopromemoria.Location = new Point((panellistpromemoria.Width / 2) - (panelnopromemoria.Width / 2), (panellistpromemoria.Height / 2) - (panelnopromemoria.Height / 2));
                panelnopromemoria.Visible = true;
            }
        }

        private Panel AggiungiPannelloPromemoria(int height, int width, string id)
        {
            string perc = percorso + @"\promemoria\" + id;
            string icona = perc + @"\icon";
            string nome = Codici.LeggiOpzione(perc + @"\memo.ini", "nome");
            string data = Codici.LeggiOpzione(perc + @"\memo.ini", "data");
            Color colore = Color.FromArgb(Convert.ToInt32(Codici.LeggiOpzione(perc + @"\memo.ini", "colore")));

            Panel uou = new Panel();
            Color textcolor = Codici.InvertiColore(colore);
            Label hei = new Label();
            PictureBox hao = new PictureBox();
            Label heo = new Label();
            Bunifu.Framework.UI.BunifuThinButton2 ola = new Bunifu.Framework.UI.BunifuThinButton2();

            uou.BackColor = colore;
            uou.Height = height;
            uou.Width = width;

            //Proprietà bottone
            ola.ButtonText = "Visualizza";
            //ola.Font = new Font(ola.Font, FontStyle.Bold);
            uou.Controls.Add(ola);
            ola.Width = ola.Width - 20;
            ola.Location = new Point((uou.Width / 2) - (ola.Width / 2), uou.Height - ola.Height);
            ola.IdleFillColor = Color.Transparent; ola.IdleForecolor = textcolor; ola.IdleLineColor = textcolor;
            ola.ActiveFillColor = Color.DarkGray; ola.ActiveForecolor = colore; ola.ActiveLineColor = textcolor;
            ola.ForeColor = textcolor;
            //ola.IdleBorderThickness = 2;
            ola.Height = 35;
            ola.Tag = id;
            ola.Click += new EventHandler(ListedClick);

            //Proprietà nome
            heo.Text = nome;
            heo.ForeColor = textcolor;
            heo.TextAlign = ContentAlignment.TopCenter;
            heo.Font = new Font("Microsoft YaHei UI", 10, FontStyle.Bold);
            uou.Controls.Add(heo);
            heo.Dock = DockStyle.Top;
            heo.Height = height - 155;

            //Proprietà icona
            hao.SizeMode = PictureBoxSizeMode.Zoom;
            if (icona != "") { Codici.CaricaImmagine(icona, hao); }
            else { hao.Image = Properties.Resources.icons8_promemoria_96; }
            uou.Controls.Add(hao);
            hao.Dock = DockStyle.Top;
            hao.Height = 98;

            //Proprietà data
            hei.Text = data;
            hei.TextAlign = ContentAlignment.MiddleCenter;
            hei.ForeColor = textcolor;
            hei.Font = new Font("Microsoft YaHei UI", 9);
            uou.Controls.Add(hei);
            hei.Dock = DockStyle.Top;
            hei.Height = 21;

            return uou;
        }

        string curid = "";
        public void ListedClick(object sender, EventArgs e)
        {
            Bunifu.Framework.UI.BunifuThinButton2 item = (Bunifu.Framework.UI.BunifuThinButton2)sender;
            curid = item.Tag.ToString();

            try
            {
                if (File.ReadAllText(percorso + @"\promemoria\" + curid + @"\content").Replace(" ", "") != "")
                {
                    if (Promemoria.Mostra(percorso + @"\promemoria\" + curid + @"\content", item.Parent.BackColor) != DialogResult.Yes) return;
                }
            }
            catch { }


            PromemoriaLoad();
        }

        private void Addpromemoria_Click(object sender, EventArgs e)
        {
            //Resettiamo qui alcune cose
            curid = "";
            curpromemoria = new List<string>();
            titlepromemoriaadd.Text = "Nuovo Promemoria";
            promemoriatitletextbox.Text = "";
            promemoriadatepicker.Value = DateTime.Today;
            promemoriacontrol.BackgroundColor = Color.FromArgb(99, 69, 155); promemoriacontrol.BorderColor = promemoriacontrol.BackgroundColor;
            promemoriaicon.BackColor = promemoriacontrol.BackgroundColor;
            promemoriaicon.Image = Properties.Resources.icons8_promemoria_96;

            shadowpaneladdpromemoria.BringToFront();
            animazione.ShowSync(shadowpaneladdpromemoria, false, Animation.HorizSlide);
        }

        private void Annullapromemoria_Click(object sender, EventArgs e)
        {
            if (curid != "" && Avviso.Messaggio("Sei sicuro/a di voler scartare le modifiche?", "Desideri annullare l'operazione?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, "Sì, annulla.", "No, aspetta!") == DialogResult.Yes)
            {
                //Scarta le modifiche
                animazione.Hide(shadowpaneladdpromemoria, false, Animation.HorizSlide);
                PromemoriaLoad();
            }
            else if (curid == "")
            {
                animazione.Hide(shadowpaneladdpromemoria, false, Animation.HorizSlide);
            }
        }

        private void Salvapromemoria_Click(object sender, EventArgs e)
        {
            if (promemoriatitletextbox.Text.Replace(" ", "") == "")
            {
                Avviso.Messaggio("Inserisci un titolo valido ...", "Attenzione!");
                return;
            }

            //Genera nuovo id se necessario
            if (curid == "") curid = Codici.GeneraID();

            //Salva configurazione
            string perc = percorso + @"\promemoria\" + curid;
            Codici.SalvaOpzione(perc + @"\memo.ini", "nome", promemoriatitletextbox.Text, false);
            Codici.SalvaOpzione(perc + @"\memo.ini", "data", promemoriadatepicker.Value.Date.ToShortDateString(), false);
            Codici.SalvaOpzione(perc + @"\memo.ini", "colore", promemoriacontrol.BackgroundColor.ToArgb().ToString(), false);
            promemoriaicon.Image.Save(perc + @"\icon", System.Drawing.Imaging.ImageFormat.Png);

            //Passa all'altro pannello
            animazione.Hide(shadowpaneladdpromemoria, false, Animation.HorizSlide);
            PromemoriaLoad();
        }

        private void Cambiacolorepromemoria_Click(object sender, EventArgs e)
        {
            sceglicolore.Color = promemoriacontrol.BackgroundColor;

            if (sceglicolore.ShowDialog() == DialogResult.OK)
            {
                promemoriacontrol.BackgroundColor = sceglicolore.Color;
                promemoriacontrol.BorderColor = sceglicolore.Color;
                promemoriaicon.BackColor = sceglicolore.Color;
            }
        }

        private void Cambiaiconapromemoria_Click(object sender, EventArgs e)
        {
            Image img = SelezionaIcona.Mostra();
            if (img != null) promemoriaicon.Image = img;
        }

        private void Addmemobtn_Click(object sender, EventArgs e)
        {
            //Controlla se esiste già o se vuoto
            promemoriaerrorlbl.Text = "";
            if (promemoriamemotextbox.Text.Replace(" ", "") == "") promemoriaerrorlbl.Text = "Non puoi aggiungere testo vuoto!";

            if (promemoriaerrorlbl.Text != "")
            {
                promemoriaerrorlbl.Visible = true;
                return;
            }

            //Aggiungi alla Lista
            curpromemoria.Add(promemoriamemotextbox.Text);
            promemoriamemotextbox.Text = "";

            reloadpromemoriacontents();
            panelpromemoriaedit2.ScrollControlIntoView(panelpromemoriaedit2.Controls[panelpromemoriaedit2.Controls.Count - 1]);
        }

        private void PromemoriaLoad()
        {
            promemoriamemotextbox.Text = "";
            promemoriaerrorlbl.Visible = false;
            latestmemoclicked = -1; CheckMemoBtns();

            string perc = percorso + @"\promemoria\" + curid;
            promemoriacurname.Text = Codici.LeggiOpzione(perc + @"\memo.ini", "nome");
            Codici.CaricaImmagine(perc + @"\icon", promemoriapics);
            promemoriacurdata.Text = Codici.LeggiOpzione(perc + @"\memo.ini", "data");
            promemoriausercontrols.BackgroundColor = Color.FromArgb(Convert.ToInt32(Codici.LeggiOpzione(perc + @"\memo.ini", "colore")));
            promemoriausercontrols.BorderColor = promemoriausercontrols.BackgroundColor; promemoriapics.BackColor = promemoriausercontrols.BackgroundColor;
            curpromemoria = Codici.ReadList(percorso + @"\promemoria\" + curid + @"\content");
            reloadpromemoriacontents();

            shadowpanelpromemoriaopen.BringToFront();
            animazione.ShowSync(shadowpanelpromemoriaopen, false, Animation.VertSlide);

        }

        private void Promemoriaeditbtn_Click(object sender, EventArgs e)
        {
            //Salva prima
            Addmemobtn_Click(null, null);
            Codici.WriteList(percorso + @"\promemoria\" + curid + @"\content", curpromemoria);

            //Passa all'altro pannello
            animazione.Hide(shadowpanelpromemoriaopen, false, Animation.VertSlide);
            titlepromemoriaadd.Text = "Modifica '" + promemoriacurname.Text + "'.";
            promemoriatitletextbox.Text = promemoriacurname.Text;
            promemoriadatepicker.Text = promemoriacurdata.Text;

            shadowpaneladdpromemoria.BringToFront();
            animazione.ShowSync(shadowpaneladdpromemoria, false, Animation.HorizSlide);
        }

        private void Promemoriadeletebtn_Click(object sender, EventArgs e)
        {
            if (Avviso.Messaggio("Sei sicuro/a di voler eliminare il promemoria seguente?", "Elimino?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, "Sì, elimina.", "Non eliminare.") == DialogResult.Yes)
            {
                try
                {
                    Directory.Delete(percorso + @"\promemoria\" + curid, true);
                    ListPromemoria();
                    animazione.Hide(shadowpanelpromemoriaopen, false, Animation.VertSlide);
                }
                catch { Avviso.Messaggio("Si sono verificati uno o più errori durante l'eliminazione del Promemoria.", "Oh no..."); }
            }
        }

        private void Promemoriadonebtn_Click(object sender, EventArgs e)
        {
            if (promemoriamemotextbox.Text.Replace(" ", "") != "")
            {
                if (Avviso.Messaggio("Sei sicuro/a di voler continuare? Ci sono delle operazioni in sospeso...", "Chiudo il promemoria?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }

            Codici.WriteList(percorso + @"\promemoria\" + curid + @"\content", curpromemoria);
            ListPromemoria();
            animazione.Hide(shadowpanelpromemoriaopen, false, Animation.VertSlide);
        }

        private List<string> curpromemoria;
        private void reloadpromemoriacontents()
        {
            panelpromemoriaedit2.Controls.Clear();

            precmemo = null;
            int top = 10;
            int adesso = top;
            int i = 0;

            foreach (string content in curpromemoria)
            {
                Panel bell = AggiungiMemo(panelpromemoriaedit2.Width - 30, content, i);
                panelpromemoriaedit2.Controls.Add(bell);
                bell.Location = new Point(10, adesso);
                adesso = top + bell.Top + bell.Height;

                i += 1;
            }
        }

        private Panel AggiungiMemo(int width, string content, int num)
        {
            Panel uou = new Panel();
            Label hei = new Label();
            Bunifu.UI.WinForms.BunifuCheckBox lul = new Bunifu.UI.WinForms.BunifuCheckBox();

            uou.Cursor = Cursors.Hand;
            uou.BackColor = Color.GhostWhite;
            uou.Height = 100;
            uou.Width = width;
            uou.Tag = num;
            uou.Click += new EventHandler(MemoClick);

            //Proprietà checkbox
            lul.Width = 25;
            if (content.Contains("<<done>>") == false) lul.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Unchecked;
            uou.Controls.Add(lul);
            lul.CheckedChanged += new System.EventHandler<Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs>(CheckMemoClick);

            //Proprietà contenuto
            hei.Tag = uou.Tag;
            hei.Width = width - lul.Width - 2;
            hei.MinimumSize = new Size(hei.Width, 0);
            hei.MaximumSize = new Size(hei.Width, 200);

            if (content.Contains("<<done>>"))
            {
                hei.Font = new Font("Calibri", 10, FontStyle.Strikeout);
            }
            else
            {
                hei.Font = new Font("Calibri", 10, FontStyle.Regular);
            }

            hei.AutoSize = true;
            hei.Text = content.Replace("<<done>>", "");
            hei.TextAlign = ContentAlignment.MiddleLeft;

            hei.Cursor = Cursors.Hand;
            uou.Controls.Add(hei);
            uou.Height = hei.Height + 10;
            lul.Location = new Point(0, (uou.Height / 2) - (lul.Height / 2));
            hei.Location = new Point(lul.Width + 2, (uou.Height / 2) - (hei.Height / 2));

            hei.Click += new EventHandler(MemoClick);

            return uou;
        }

        Control precmemo = null;
        int latestmemoclicked;
        private void MemoClick(object sender, EventArgs e)
        {
            Control item = (Control)sender;
            if (precmemo != null && precmemo.Parent.BackColor == Color.Silver) { precmemo.Parent.BackColor = Color.GhostWhite; }
            else if (precmemo != null && precmemo.BackColor == Color.Silver) { precmemo.BackColor = Color.GhostWhite; }

            if (item.Parent.BackColor == Color.GhostWhite) { item.Parent.BackColor = Color.Silver; }
            else if (item.BackColor == Color.GhostWhite) { item.BackColor = Color.Silver; }

            latestmemoclicked = Int32.Parse(item.Tag.ToString());
            precmemo = item;

            CheckMemoBtns();
        }
        private void CheckMemoClick(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            Bunifu.UI.WinForms.BunifuCheckBox item = (Bunifu.UI.WinForms.BunifuCheckBox)sender;
            if (precmemo != null && precmemo.Parent.BackColor == Color.Silver) precmemo.Parent.BackColor = Color.GhostWhite;
            else if (precmemo != null && precmemo.BackColor == Color.Silver) { precmemo.BackColor = Color.GhostWhite; }

            latestmemoclicked = Int32.Parse(item.Parent.Tag.ToString());

            if (item.CheckState == Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked) { curpromemoria[latestmemoclicked] = curpromemoria[latestmemoclicked] + "<<done>>"; }
            else { curpromemoria[latestmemoclicked] = curpromemoria[latestmemoclicked].Replace("<<done>>", ""); }

            //Riaggiungi il contenuto senza ricaricare tutto
            Control ueo = panelpromemoriaedit2.Controls[latestmemoclicked];
            int scrollposition = panelpromemoriaedit2.VerticalScroll.Value;
            panelpromemoriaedit2.VerticalScroll.Value = 0;
            int top = ueo.Top;
            int left = ueo.Left;
            panelpromemoriaedit2.Controls.RemoveAt(latestmemoclicked);
            ueo = AggiungiMemo(panelpromemoriaedit2.Width - 30, curpromemoria[latestmemoclicked], latestmemoclicked);
            panelpromemoriaedit2.Controls.Add(ueo);
            panelpromemoriaedit2.Controls.SetChildIndex(ueo, latestmemoclicked);
            ueo.Top = top;
            ueo.Left = left;

            panelpromemoriaedit2.VerticalScroll.Value = scrollposition;
            latestmemoclicked = -1;
            precmemo = null;

            CheckMemoBtns();
        }

        private void CheckMemoBtns()
        {
            deletememo.Enabled = false; memosu.Enabled = false; memogiu.Enabled = false;
            deletememo.FadeWhenInactive = true; memosu.FadeWhenInactive = true; memogiu.FadeWhenInactive = true;

            if (latestmemoclicked > -1)
            {
                deletememo.Enabled = true; deletememo.FadeWhenInactive = false;

                if (latestmemoclicked > 0) { memosu.Enabled = true; memosu.FadeWhenInactive = false; }
                if (latestmemoclicked < curpromemoria.Count - 1) { memogiu.Enabled = true; memogiu.FadeWhenInactive = false; }
            }
        }

        private void Deletememo_Click(object sender, EventArgs e)
        {
            try { curpromemoria.RemoveAt(latestmemoclicked); }
            catch { }

            reloadpromemoriacontents();
            if (latestmemoclicked > panelpromemoriaedit2.Controls.Count - 1)
            {
                latestmemoclicked = panelpromemoriaedit2.Controls.Count - 1;
                if (latestmemoclicked > -1) panelpromemoriaedit2.ScrollControlIntoView(panelpromemoriaedit2.Controls[latestmemoclicked]);
            }

            latestmemoclicked = -1;
            precmemo = null;
            CheckMemoBtns();
        }

        private void Memogiusu_Click(object sender, EventArgs e)
        {
            Bunifu.UI.WinForms.BunifuImageButton item = (Bunifu.UI.WinForms.BunifuImageButton)sender;
            int newlatestmemo = latestmemoclicked - 1;
            if (item.Name == "memogiu") newlatestmemo = latestmemoclicked + 1;


            string tmp = curpromemoria[latestmemoclicked];
            curpromemoria[latestmemoclicked] = curpromemoria[newlatestmemo];
            curpromemoria[newlatestmemo] = tmp;
            latestmemoclicked = newlatestmemo;

            int scrollposition = panelpromemoriaedit2.VerticalScroll.Value;
            panelpromemoriaedit2.VerticalScroll.Value = 0;

            reloadpromemoriacontents();

            panelpromemoriaedit2.ScrollControlIntoView(panelpromemoriaedit2.Controls[latestmemoclicked]);
            panelpromemoriaedit2.VerticalScroll.Value = scrollposition;
            panelpromemoriaedit2.Controls[latestmemoclicked].BackColor = Color.Silver;
            precmemo = panelpromemoriaedit2.Controls[latestmemoclicked];

            CheckMemoBtns();
        }

        #endregion

        #region Clienti
        private void ListClienti()
        {
            panel1.Controls.Clear();

            //Aggiungi alcuni promemoria casuali
            int left = 10;
            int adesso = left;
            if (Directory.Exists(percorso + @"\clienti") == false) Directory.CreateDirectory(percorso + @"\clienti");

            foreach (string subdir in Directory.GetDirectories(percorso + @"\clienti"))
            {
                string[] splitter = subdir.Split('\\');
                string nome = splitter[splitter.Length - 1];
                Panel bell = AggiungiPannelloPromemoria(225, 200, nome);
                panelclienti.Controls.Add(bell);
                bell.Location = new Point(adesso, 3);
                adesso = left + bell.Left + bell.Width;
            }

            totalpromemoria.Text = panellistpromemoria.Controls.Count.ToString();

            //Se non sono stati aggiunti
            if (panellistpromemoria.Controls.Count == 0)
            {
                panel1.Controls.Add(panelnessuncliente);
                panelnessuncliente.Location = new Point((panel1.Width / 2) - (panelnessuncliente.Width / 2), (panel1.Height / 2) - (panelnessuncliente.Height / 2));
                panelnessuncliente.Visible = true;
            }
        }

        private void Addclientebtn_Click(object sender, EventArgs e)
        {
            panelclienti.Enabled = false;
            paneladdcliente.BringToFront();
            animazione.ShowSync(paneladdcliente);
        }

        private void Annullaclientebtn_Click(object sender, EventArgs e)
        {
            panelclienti.Enabled = true;
            animazione.Hide(paneladdcliente);
        }

        private void Manbtn_Click(object sender, EventArgs e)
        {
            nuovoutentesessolbl.Text = "E' un uomo";
            nuovoutentepicturebox.Image = Properties.Resources.icons8_user_male_skin_type_7_96;
        }

        private void Womanbtn_Click(object sender, EventArgs e)
        {
            nuovoutentesessolbl.Text = "E' una donna";
            nuovoutentepicturebox.Image = Properties.Resources.icons8_person_female_skin_type_7_96;
        }

        private void Aggiungiclientebtn_Click(object sender, EventArgs e)
        {
            if (nuovoclientetextbox.Text.Replace(" ", "") == "")
            {
                Avviso.Messaggio("Inserisci un nome valido ...", "Attenzione!");
                return;
            }

            string perc = percorso + @"\clienti\" + nuovoclientetextbox.Text;

            //Genera nuova cartella cliente
            if (Directory.Exists(perc) == false)
            {
                //Salva configurazione
                Codici.SalvaOpzione(perc + @"\infoutente.ini", "nome", nuovoclientetextbox.Text, false);
                if (nuovoutentesessolbl.Text.Contains("uomo")) { Codici.SalvaOpzione(perc + @"\infoutente.ini", "sesso", "maschio", false); }
                else if (nuovoutentesessolbl.Text.Contains("donna")) { Codici.SalvaOpzione(perc + @"\infoutente.ini", "sesso", "donna", false); }
                nuovoutentepicturebox.Image.Save(perc + @"\icon", System.Drawing.Imaging.ImageFormat.Png);
            }
            else
            {
                if (Avviso.Messaggio("Quest'utente già esiste nel database! Vuoi che te lo mostri?", "Attenzione!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    animazione.HideSync(paneladdcliente);
                    panelclienti.Enabled = true;
                    //da fare...
                }
                return;
            }

            //Fatto
            animazione.Hide(paneladdcliente);
            panelclienti.Enabled = true;
        }

        #endregion
    }
}