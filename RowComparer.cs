namespace lab_14
{
    /// <summary>
    /// Порівняльник рядків за алфавітом.
    /// Використовується для бінарного дерева.
    /// </summary>
    public class RowComparer : IComparer<Row>
    {
        public int Compare(Row? x, Row? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;

            return string.Compare(x.Value, y.Value, StringComparison.Ordinal);
        }
    }
}
