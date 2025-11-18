using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListaSimplementeEnlazadaVideo
{
    internal class NodoCanal
    {
        public string Nombre { get; set; }
        public string UrlStream { get; set; }

        // Enlaces doblemente enlazados
        public NodoCanal Siguiente { get; set; }
        public NodoCanal Anterior { get; set; }

        public NodoCanal(string nombre, string url)
        {
            Nombre = nombre;
            UrlStream = url;

            Siguiente = null;
            Anterior = null;
        }
    }
}
