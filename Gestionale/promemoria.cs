using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Gestionale
{
    public partial class promemoria : Form
    {
        private string percorsoh;
        private List<string> curpromemoria;
        private Color coloreh;

        public promemoria(string percorso, Color colore)
        {
            curpromemoria = Codici.ReadList(percorso);
            percorsoh = percorso;
            coloreh = colore;
            InitializeComponent();
            BackgroundImage = Codici.CambiaColoreImmagine(BackgroundImage, Color.FromArgb(242, 242, 242), colore);

            int top = 10;
            int adesso = top;
            int i = 0;

            Application.DoEvents();

            foreach (string content in curpromemoria)
            {
                Panel bell = AggiungiMemo(panel1.Width - 30, content, i);
                panel1.Controls.Add(bell);
                bell.Location = new Point(10, adesso);
                adesso = top + bell.Top + bell.Height;

                i += 1;
            }

            panel1.BackColor = colore;
            editbtn.BackColor = colore; donebtn.BackColor = colore;
            editbtn.ForeColor = colore; donebtn.ForeColor = colore;
            editbtn.ActiveFillColor = colore; donebtn.ActiveFillColor = colore;
            editbtn.ActiveLineColor = colore; donebtn.ActiveLineColor = colore;
            editbtn.ActiveForecolor = Codici.InvertiColore(colore); donebtn.ActiveForecolor = editbtn.ActiveForecolor ;
            editbtn.IdleLineColor = colore; donebtn.IdleLineColor = colore;
        }

        private Panel AggiungiMemo(int width, string content, int num)
        {
            Panel uou = new Panel();
            Label hei = new Label();
            Bunifu.UI.WinForms.BunifuCheckBox lul = new Bunifu.UI.WinForms.BunifuCheckBox();

            uou.BackColor = Color.White;
            uou.Height = 100;
            uou.Width = width;

            //Proprietà checkbox
            lul.Width = 25;
            lul.Tag = num;
            if (content.Contains("<<done>>") == false) lul.CheckState = Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Unchecked;
            uou.Controls.Add(lul);
            lul.CheckedChanged += new System.EventHandler<Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs>(CheckMemoClick);

            //Proprietà contenuto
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

            hei.ForeColor = Codici.InvertiColore(uou.BackColor);
            //hei.BackColor = coloreh;
            hei.AutoSize = true;
            hei.Text = content.Replace("<<done>>", "");
            hei.TextAlign = ContentAlignment.MiddleLeft;
            uou.Controls.Add(hei);
            uou.Height = hei.Height + 10;
            lul.Location = new Point(0, (uou.Height / 2) - (lul.Height / 2));
            hei.Location = new Point(lul.Width + 2, (uou.Height / 2) - (hei.Height / 2));

            return uou;
        }

        private void CheckMemoClick(object sender, Bunifu.UI.WinForms.BunifuCheckBox.CheckedChangedEventArgs e)
        {
            Bunifu.UI.WinForms.BunifuCheckBox item = (Bunifu.UI.WinForms.BunifuCheckBox)sender;

            int latestmemoclicked = Int32.Parse(item.Tag.ToString());

            if (item.CheckState == Bunifu.UI.WinForms.BunifuCheckBox.CheckStates.Checked) { curpromemoria[latestmemoclicked] = curpromemoria[latestmemoclicked] + "<<done>>"; }
            else { curpromemoria[latestmemoclicked] = curpromemoria[latestmemoclicked].Replace("<<done>>", ""); }

            //Riaggiungi il contenuto senza ricaricare tutto
            Control ueo = panel1.Controls[latestmemoclicked];
            int scrollposition = panel1.VerticalScroll.Value;
            panel1.VerticalScroll.Value = 0;
            int top = ueo.Top;
            int left = ueo.Left;
            panel1.Controls.RemoveAt(latestmemoclicked);
            ueo = AggiungiMemo(panel1.Width - 30, curpromemoria[latestmemoclicked], latestmemoclicked);
            panel1.Controls.Add(ueo);
            panel1.Controls.SetChildIndex(ueo, latestmemoclicked);
            ueo.Top = top;
            ueo.Left = left;

            panel1.VerticalScroll.Value = scrollposition;

            //Salva le modifiche
            Codici.WriteList(percorsoh, curpromemoria);
        }

        private void Editbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
            Close();
        }

        private void Donebtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.None;
            Close();
        }
    }

    public static class Promemoria
    {
        public static DialogResult Mostra(string percorso, Color colore)
        {
            using (var form = new promemoria(percorso, colore))
            {
                return form.ShowDialog();
            }
        }
    }
}
