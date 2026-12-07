using System;
using System.Collections.Generic;

namespace SIGLO360.EstructurasDatos
{

    public class ColaPrioridad<T>
    {
        private List<T> monticulo = new List<T>();
        private Comparison<T> comparar;     // negativo si a debe salir antes que b

        public ColaPrioridad(Comparison<T> comparar)
        {
            if (comparar == null)
                throw new ArgumentNullException("comparar");
            this.comparar = comparar;
        }

        public bool EstaVacia
        {
            get { return monticulo.Count == 0; }
        }

        // Agrega al final y lo "sube" mientras sea menor que su padre
        public void Encolar(T valor)
        {
            monticulo.Add(valor);
            int i = monticulo.Count - 1;
            while (i > 0)
            {
                int padre = (i - 1) / 2;
                if (comparar(monticulo[i], monticulo[padre]) >= 0)
                    break;
                Intercambiar(i, padre);
                i = padre;
            }
        }

        // Saca el menor (la raiz). El ultimo pasa a la raiz y se "hunde" hasta su lugar
        public T Desencolar()
        {
            if (monticulo.Count == 0)
                throw new InvalidOperationException("La cola de prioridad está vacía.");

            T primero = monticulo[0];
            int ultimo = monticulo.Count - 1;
            monticulo[0] = monticulo[ultimo];
            monticulo.RemoveAt(ultimo);

            int i = 0;
            while (true)
            {
                int izquierdo = 2 * i + 1;
                int derecho = 2 * i + 2;
                int menor = i;

                if (izquierdo < monticulo.Count && comparar(monticulo[izquierdo], monticulo[menor]) < 0)
                    menor = izquierdo;
                if (derecho < monticulo.Count && comparar(monticulo[derecho], monticulo[menor]) < 0)
                    menor = derecho;
                if (menor == i)
                    break;

                Intercambiar(i, menor);
                i = menor;
            }
            return primero;
        }

        private void Intercambiar(int a, int b)
        {
            T temporal = monticulo[a];
            monticulo[a] = monticulo[b];
            monticulo[b] = temporal;
        }
    }
}
