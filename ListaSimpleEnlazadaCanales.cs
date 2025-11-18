namespace ListaSimplementeEnlazadaVideo
{
    internal class ListaSimpleEnlazadaCanales
    {
        private NodoCanal Cabeza;
        private NodoCanal actual;

        public ListaSimpleEnlazadaCanales()
        {
            Cabeza = null;
            actual = null;
        }

        // AGREGAR CANAL (doblemente enlazada circular)
        public void AgregarCanal(string nombre, string url)
        {
            NodoCanal nuevo = new NodoCanal(nombre, url);

            if (Cabeza == null)
            {
                // Primer nodo, se apunta a sí mismo adelante y atrás
                Cabeza = nuevo;
                Cabeza.Siguiente = Cabeza;
                Cabeza.Anterior = Cabeza;
                actual = Cabeza;
                return;
            }

            // ultimo es el nodo anterior a cabeza
            NodoCanal ultimo = Cabeza.Anterior;

            // Insertar al final
            ultimo.Siguiente = nuevo;
            nuevo.Anterior = ultimo;

            // Cerrar circularidad
            nuevo.Siguiente = Cabeza;
            Cabeza.Anterior = nuevo;
        }

        // OBTENER NODO ACTUAL
        public NodoCanal ObtenerCanalActual()
        {
            return actual;
        }

        // MOVER AL SIGUIENTE
        public NodoCanal ObtenerSiguienteCanal()
        {
            if (actual != null)
                actual = actual.Siguiente;

            return actual;
        }

        // MOVER AL ANTERIOR
        public NodoCanal ObtenerAnteriorCanal()
        {
            if (actual != null)
                actual = actual.Anterior;

            return actual;
        }

        // VOLVER A LA CABEZA
        public void Reiniciar()
        {
            actual = Cabeza;
        }
    }
}
