using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TagLib;


namespace mp_Three
{
    public partial class Form1 : Form
    {
        List<string> rutas = new List<string>();


        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "MP3|*.mp3";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                listViewCanciones.Items.Clear();
                rutas.Clear();

                foreach (string ruta in ofd.FileNames)
                {
                    using (var archivo = TagLib.File.Create(ruta))
                    {
                        string titulo = archivo.Tag.Title ?? Path.GetFileNameWithoutExtension(ruta);
                        string artista = archivo.Tag.FirstPerformer ?? "Desconocido";
                        string album = archivo.Tag.Album ?? "Sin álbum";

                        ListViewItem item = new ListViewItem(titulo);
                        item.SubItems.Add(artista);
                        item.SubItems.Add(album);
                        item.Tag = ruta;

                        listViewCanciones.Items.Add(item);
                        rutas.Add(ruta);
                    }
                }
            }
        }


        private void listViewCanciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewCanciones.SelectedItems.Count == 0)
                return;

            string ruta = listViewCanciones.SelectedItems[0].Tag.ToString();

            axWindowsMediaPlayer1.URL = ruta;
            axWindowsMediaPlayer1.Ctlcontrols.play();

            MostrarDetalles(ruta);
            MostrarCaratula(ruta);
        }


        void MostrarDetalles(string ruta)
        {
            using (var archivo = TagLib.File.Create(ruta))
            {
                lblCancion.Text = archivo.Tag.Title ?? "Desconocido";
                lblArtista.Text = archivo.Tag.FirstPerformer ?? "Desconocido";
                lblAlbum.Text = archivo.Tag.Album ?? "Sin álbum";

                txtLetra.Text = !string.IsNullOrEmpty(archivo.Tag.Lyrics)
                    ? archivo.Tag.Lyrics
                    : "Letra no disponible 😢";
            }
        }

        void MostrarCaratula(string ruta)
        {
            using (var archivo = TagLib.File.Create(ruta))
            {
                if (archivo.Tag.Pictures != null && archivo.Tag.Pictures.Length > 0)
                {
                    var pic = archivo.Tag.Pictures[0];
                    using (var ms = new MemoryStream(pic.Data.Data))
                    {
                        pictureBoxAlbum.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBoxAlbum.Image = Properties.Resources.nocover;
                }
            }
        }




    }
}
