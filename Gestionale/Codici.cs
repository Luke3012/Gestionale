using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;

namespace Gestionale
{
    class Codici
    {
        public static string percorso;

        public static string LeggiOpzione(string settingfile, string chiave)
        {
            if (settingfile == "") settingfile = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\impostazioni.ini";

            try
            {
                if (File.Exists(settingfile))
                {
                    List<string> sw = new List <string> (File.ReadAllLines(settingfile));

                    for (int i = 0; i < sw.Count; i++)
                    {
                        string lettura = sw[i];
                        if (lettura.Contains(chiave + "="))
                        {
                            return lettura.Replace(chiave + "=", "");
                        }
                    }
                }
                
            }
            catch { }


            return "";
        }

        public static void SalvaOpzione(string settingfile, string chiave, string valore, Boolean darimuovere)
        {
            if (settingfile == "")
            {
                settingfile = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\impostazioni.ini";
                if (Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale") == false) Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale");
            }
            else
            {
                List<string> a = new List<string>(settingfile.Split('\\').ToList());

                if (a.Count - 1 > 0)
                {
                    string eccola = "";

                    for (int i = 0; i < a.Count - 1; i++)
                    {
                        eccola = eccola + a[i] + @"\";
                    }

                    if (Directory.Exists(eccola) == false)
                    {
                        try
                        {
                            Directory.CreateDirectory(eccola);
                        }
                        catch { }
                    }
                }
            }

            List<string> ueue = new List<string> ();

            if (File.Exists(settingfile))
            {
                ueue = new List<string> (File.ReadAllLines(settingfile));

                for(int i = 0; i < ueue.Count; i++)
                {
                    string lettura = ueue[i];
                    if (lettura.Contains(chiave + "="))
                    {
                        ueue.RemoveAt(i);
                        if (darimuovere == true) break;
                        ueue.Insert(i, chiave + "=" + valore);
                        File.WriteAllLines(settingfile, ueue);
                        return;
                    }

                }
            }

            if (darimuovere == false) ueue.Add(chiave + "=" + valore);

            File.WriteAllLines(settingfile, ueue);
        }

        public static Image DaimmagineaRGB(string nome, bool cache)
        {
            Bunifu.Framework.UI.BunifuGradientPanel pannello = new Bunifu.Framework.UI.BunifuGradientPanel();
            pannello.Quality = 30;

            if (nome == "grandeur")
            {
                pannello.GradientBottomLeft = Color.FromArgb(0, 0, 70);
                pannello.GradientBottomRight = Color.FromArgb(28, 181, 224);
                pannello.GradientTopLeft = Color.FromArgb(28, 181, 224);
                pannello.GradientTopRight = Color.FromArgb(0, 0, 70);
            }
            else if (nome == "bang")
            {
                pannello.GradientBottomLeft = Color.FromArgb(0, 121, 145);
                pannello.GradientBottomRight = Color.FromArgb(120, 255, 214);
                pannello.GradientTopLeft = Color.FromArgb(120, 255, 214);
                pannello.GradientTopRight = Color.FromArgb(0, 121, 145);
            }
            else if (nome == "sunkist")
            {
                pannello.GradientBottomLeft = Color.FromArgb(242, 153, 74);
                pannello.GradientBottomRight = Color.FromArgb(242, 201, 76);
                pannello.GradientTopLeft = Color.FromArgb(242, 201, 76);
                pannello.GradientTopRight = Color.FromArgb(242, 153, 74);
            }
            else if (nome == "coal")
            {
                pannello.GradientBottomLeft = Color.FromArgb(235, 87, 87);
                pannello.GradientBottomRight = Color.Black;
                pannello.GradientTopLeft = Color.Black;
                pannello.GradientTopRight = Color.FromArgb(235, 87, 87);
            }
            else if (nome == "shalala")
            {
                pannello.GradientBottomLeft = Color.FromArgb(214, 109, 117);
                pannello.GradientBottomRight = Color.FromArgb(226, 149, 135);
                pannello.GradientTopLeft = Color.FromArgb(226, 149, 135);
                pannello.GradientTopRight = Color.FromArgb(214, 109, 117);
            }
            else if (nome == "purpleline")
            {
                pannello.GradientBottomLeft = Color.FromArgb(32, 0, 44);
                pannello.GradientBottomRight = Color.FromArgb(203, 180, 212);
                pannello.GradientTopLeft = Color.FromArgb(203, 180, 212);
                pannello.GradientTopRight = Color.FromArgb(32, 0, 44);
            }
            else if (nome == "love")
            {
                pannello.GradientBottomLeft = Color.FromArgb(58, 97, 134);
                pannello.GradientBottomRight = Color.FromArgb(137, 37, 62);
                pannello.GradientTopLeft = Color.FromArgb(137, 37, 62);
                pannello.GradientTopRight = Color.FromArgb(58, 97, 134);
            }
            else if (nome == "shadegray")
            {
                pannello.GradientBottomLeft = Color.FromArgb(189, 195, 199);
                pannello.GradientBottomRight = Color.FromArgb(44, 62, 80);
                pannello.GradientTopLeft = Color.FromArgb(44, 62, 80);
                pannello.GradientTopRight = Color.FromArgb(189, 195, 199);
            }

            if (cache == true) pannello.BackgroundImage.Save(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\Gestionale\" + "gradientcache", ImageFormat.Png);
            Image image = pannello.BackgroundImage;
            pannello.Dispose();

            return image;
        }

        static Bitmap img;
        public static void CaricaImmagine(string percorso, System.Windows.Forms.PictureBox pict)
        {
            try
            {
                using (img = new Bitmap(percorso))
                {
                    pict.Image = new Bitmap(img);
                    img.Dispose();
                }
            }
            catch { }
        }

        public static Color InvertiColore(Color c)
        {
            //return Color.FromArgb(255 - ColourToInvert.R,
            //255 - ColourToInvert.G, 255 - ColourToInvert.B);
            return (((c.R + c.B + c.G) / 3) > 128) ? Color.Black : Color.White;
        }

        static object locker = new object();
        public static string GeneraID()
        {
            lock (locker)
            {
                Thread.Sleep(100);
                return DateTime.Now.ToString("ddHHMMmmssfyyyy");
            }
        }

        public static void rimuovilineatesto(string testo, string file)
        {
            var tempFile = Path.GetTempFileName();
            var linesToKeep = File.ReadLines(file).Where(l => l != testo);

            File.WriteAllLines(tempFile, linesToKeep);

            File.Delete(file);
            File.Move(tempFile, file);
        }

        public static List<string> ReadList(string file)
        {
            try
            {
                if (File.Exists(file))
                {
                    return new List<string>(File.ReadAllLines(file));
                }
            }
            catch { }

            return new List<string>();
        }

        public static void WriteList(string file, List<string> lista)
        {
            using (TextWriter tw = new StreamWriter(file))
            {
                foreach (String s in lista)
                    tw.WriteLine(s);
            }
        }

        public static Image CambiaColoreImmagine(Image img, Color oldColor, Color newColor)
        {
            Bitmap bmp = new Bitmap(img);


            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    System.Drawing.Color pixelColor = bmp.GetPixel(i, j);
                    if (pixelColor == oldColor)
                        bmp.SetPixel(i, j, newColor);
                }
            }

            return bmp;
        }
    }
}
