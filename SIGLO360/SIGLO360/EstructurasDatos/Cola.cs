using System;
using System.Collections.Generic;

namespace SIGLO360.EstructurasDatos
{
    // cola (primero en llegar, primero en salir) hecha con nodos enlazados.
    // Se usa para atender los pedidos pendientes en orden de llegada.
    public class Cola<T>
    {
        private class NodoCola
        {
            public T Valor;
            public NodoCola Siguiente;
        }

        private NodoCola frente;   // de aqui se saca
        private NodoCola final;    // aqui se agrega

        public int Cantidad { get; private set; }

        public bool EstaVacia
        {
            get { return Cantidad == 0; }
        }

        public void Encolar(T valor)
        {
            NodoCola nuevo = new NodoCola();
            nuevo.Valor = valor;

            if (final == null)
                frente = nuevo;
            else
                final.Siguiente = nuevo;

            final = nuevo;
            Cantidad++;
        }

        public T Desencolar()
        {
            if (frente == null)
                throw new InvalidOperationException("La cola está vacía.");

            T valor = frente.Valor;
            frente = frente.Siguiente;
            if (frente == null)
                final = null;

            Cantidad--;
            return valor;
        }

        public T VerFrente()
        {
            if (frente == null)
                throw new InvalidOperationException("La cola está vacía.");
            return frente.Valor;
        }

        // Copia los elementos en una lista (del frente al final) sin modificar la cola
        public List<T> ALista()
        {
            List<T> lista = new List<T>();
            NodoCola nodo = frente;
            while (nodo != null)
            {
                lista.Add(nodo.Valor);
                nodo = nodo.Siguiente;
            }
            return lista;
        }
    }
}
