using System.Collections.Generic;

namespace SIGLO360.EstructurasDatos
{
    ///Nodo de la lista, guarda el valor y los enlaces al anterior y al siguiente.
    public class Node<T>
    {
        public T Value { get; set; }
        public Node<T> Previous { get; set; }
        public Node<T> Next { get; set; }

        public Node(T value)
        {
            Value = value;
        }
    }

    /// LISTA DOBLEMENTE ENLAZADA con un nodo "actual" (Current).
    /// Los formularios la usan para recorrer los registros uno por uno con los botones
    /// Primero, Anterior, Siguiente y Ultimo (igual que en la guia del profesor).
    public class DoubleLinkedList<T> where T : class
    {
        private Node<T> head;     // primer nodo
        private Node<T> tail;     // ultimo nodo

        public Node<T> Current { get; private set; }
        public int CurrentIndex { get; private set; }
        public int Count { get; private set; }

        // Borra la lista y la llena con los datos del repositorio
        public void GetData(IEnumerable<T> datos)
        {
            head = null;
            tail = null;
            Current = null;
            Count = 0;
            CurrentIndex = -1;

            foreach (T dato in datos)
                Add(dato);

            First();
        }

        // Agrega al final y deja el nuevo nodo como actual  
        public void Add(T value)
        {
            Node<T> nuevo = new Node<T>(value);

            if (head == null)
            {
                head = nuevo;
                tail = nuevo;
            }
            else
            {
                tail.Next = nuevo;
                nuevo.Previous = tail;
                tail = nuevo;
            }

            Count++;
            Current = nuevo;
            CurrentIndex = Count - 1;
        }

        // Elimina el nodo actual, el actual pasa a ser el siguiente (o el anterior si era el ultimo)
        public void Delete()
        {
            if (Current == null)
                return;

            Node<T> borrar = Current;

            if (borrar.Previous != null)
                borrar.Previous.Next = borrar.Next;
            else
                head = borrar.Next;

            if (borrar.Next != null)
                borrar.Next.Previous = borrar.Previous;
            else
                tail = borrar.Previous;

            Count--;

            if (borrar.Next != null)
            {
                Current = borrar.Next;          // el indice no cambia
            }
            else
            {
                Current = borrar.Previous;
                CurrentIndex--;
            }
        }

        // Cambia el valor del nodo actual (despues de Modificar)
        public void UpdateCurrent(T value)
        {
            if (Current != null)
                Current.Value = value;
        }

        public void First()
        {
            Current = head;
            CurrentIndex = head == null ? -1 : 0;
        }

        public void Last()
        {
            Current = tail;
            CurrentIndex = Count - 1;
        }

        public void Next()
        {
            if (Current != null && Current.Next != null)
            {
                Current = Current.Next;
                CurrentIndex++;
            }
        }

        public void Back()
        {
            if (Current != null && Current.Previous != null)
            {
                Current = Current.Previous;
                CurrentIndex--;
            }
        }

        // Busca el valor y lo deja como actual (al hacer clic en una fila) Devuelve false si no esta
        public bool MoverA(T value)
        {
            Node<T> nodo = head;
            int indice = 0;
            while (nodo != null)
            {
                if (nodo.Value == value)
                {
                    Current = nodo;
                    CurrentIndex = indice;
                    return true;
                }
                nodo = nodo.Next;
                indice++;
            }
            return false;
        }
    }
}
