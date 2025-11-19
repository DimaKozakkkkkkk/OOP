using System.Collections;

namespace lab_14
{
    /// <summary>
    /// Узагальнене бінарне дерево.
    /// Для варіанта №14 потрібен саме ПОСТОРДЕР-обхід.
    /// </summary>
    public class BinaryTree<T> : IEnumerable<T>
    {
        private readonly IComparer<T> comparer;
        public Node<T>? Root { get; private set; }

        public BinaryTree(IComparer<T>? comparer = null)
        {
            this.comparer = comparer ?? Comparer<T>.Default;
        }

        /// <summary>
        /// Додавання елемента в бінарне дерево.
        /// </summary>
        public void Add(T value)
        {
            if (Root == null)
            {
                Root = new Node<T>(value);
                return;
            }

            Node<T> current = Root;

            while (true)
            {
                int cmp = comparer.Compare(value, current.Value);

                if (cmp <= 0)
                {
                    if (current.Left == null)
                    {
                        current.Left = new Node<T>(value);
                        return;
                    }
                    current = current.Left;
                }
                else
                {
                    if (current.Right == null)
                    {
                        current.Right = new Node<T>(value);
                        return;
                    }
                    current = current.Right;
                }
            }
        }

        /// <summary>
        /// Перевірка наявності елемента.
        /// </summary>
        public bool Contains(T value)
        {
            Node<T>? current = Root;

            while (current != null)
            {
                int cmp = comparer.Compare(value, current.Value);
                if (cmp == 0) return true;
                current = cmp < 0 ? current.Left : current.Right;
            }

            return false;
        }

        /// <summary>
        /// Постордер-обхід дерева (ліва → права → корінь).
        /// </summary>
        public IEnumerable<T> PostOrder()
        {
            if (Root != null)
                foreach (var x in PostOrder(Root))
                    yield return x;
        }

        private IEnumerable<T> PostOrder(Node<T> node)
        {
            if (node.Left != null)
                foreach (var x in PostOrder(node.Left))
                    yield return x;

            if (node.Right != null)
                foreach (var x in PostOrder(node.Right))
                    yield return x;

            yield return node.Value;
        }

        public IEnumerator<T> GetEnumerator() => PostOrder().GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
