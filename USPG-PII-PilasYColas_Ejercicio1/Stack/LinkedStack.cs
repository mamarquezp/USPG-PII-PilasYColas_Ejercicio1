namespace USPG_PII_PilasYColas_Ejercicio1.Stack
{
    internal class LinkedStack<T>
    {
        private Node<T>? _top;
        public int Count { get; private set; }
        public bool IsEmpty => _top == null;

        // push: Guardar una nueva acción
        public void Push(T data)
        {
            var newNode = new Node<T>(data);
            newNode.Next = _top;
            _top = newNode;
            Count++;
        }

        // pop: Deshacer la última acción
        public T Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("La pila está vacía");
            }

            var dataToReturn = _top!.Data;
            _top = _top.Next;
            Count--;
            return dataToReturn;
        }

        // peek: Mostrar la última acción
        public T Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("La pila está vacía");
            }
            return _top!.Data;
        }
    }
}