namespace lab_14
{
    /// <summary>
    /// Вузол бінарного дерева.
    /// </summary>
    public class Node<T>
    {
        public T Value;
        public Node<T>? Left;
        public Node<T>? Right;

        public Node(T value)
        {
            Value = value;
        }
    }
}
