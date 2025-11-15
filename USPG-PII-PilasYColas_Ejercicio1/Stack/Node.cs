namespace USPG_PII_PilasYColas_Ejercicio1.Stack
{
    internal class Node<T>
    {
        public T Data { get; set; }
        public Node<T>? Next { get; set; }

        public Node(T data)
        {
            Data = data;
        }
    }
}