using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.LinkLabel;

namespace ListaSimplementeEnlazadaVideo
{
    public partial class Form1 : Form
    {
        private ListaSimpleEnlazadaCanales galeriaCanales;

        public Form1()
        {
            InitializeComponent();
            InicializarCanales();
        }

        private void InicializarCanales()
        {
            galeriaCanales = new ListaSimpleEnlazadaCanales();

            galeriaCanales.AgregarCanal("Canal 1",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\856985-hd_1920_1080_30fps.mp4");

            galeriaCanales.AgregarCanal("Canal 2",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\3144446-hd_1920_1080_25fps.mp4");

            galeriaCanales.AgregarCanal("Canal 3",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\4829605-uhd_3840_2160_30fps.mp4");

            galeriaCanales.AgregarCanal("Canal 4",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\5147455-hd_1080_1920_30fps.mp4");

            galeriaCanales.AgregarCanal("Canal 5",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\5309381-hd_1920_1080_25fps.mp4");

            galeriaCanales.AgregarCanal("Canal 6",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\5478927-uhd_3840_2160_25fps.mp4");

            galeriaCanales.AgregarCanal("Canal 7",
                @"C:\Users\linsy\OneDrive\Documents\Q3-2025\Estructura de datos\VideosMP4\6162038-hd_1080_1920_30fps.mp4");

            // Reproduce el primer canal
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        private void ReproducirCanal(NodoCanal canal)
        {
            if (canal != null)
            {
                lblNombreCanal.Text = canal.Nombre;
                axWindowsMediaPlayer1.URL = canal.UrlStream;
            }
            else
            {
                lblNombreCanal.Text = "FIN DE LA LISTA DE CANALES";
                axWindowsMediaPlayer1.URL = string.Empty;
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            NodoCanal siguiente = galeriaCanales.ObtenerSiguienteCanal();
            ReproducirCanal(siguiente);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            galeriaCanales.Reiniciar();
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            NodoCanal anterior = galeriaCanales.ObtenerAnteriorCanal();
            ReproducirCanal(anterior);
        }
    }
}
