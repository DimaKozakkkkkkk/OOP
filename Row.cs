using System.Text;

namespace lab_14
{
    /// <summary>
    /// Клас "Рядок" згідно з варіантом №14.
    /// Містить значення, довжину, методи:
    /// - отримання підрядка з цифрами
    /// - отримання підрядка з літерами
    /// - перегрупування (літери → цифри → інші символи)
    /// </summary>
    public class Row : IComparable<Row>
    {
        public static int InstancesCreated { get; private set; }

        public string Value { get; private set; }
        public int Length => Value.Length;

        public Row(string value)
        {
            Value = value;
            InstancesCreated++;
        }

        /// <summary>
        /// Повертає лише цифри рядка.
        /// </summary>
        public string GetDigits()
        {
            StringBuilder sb = new();
            foreach (char ch in Value)
                if (char.IsDigit(ch))
                    sb.Append(ch);

            return sb.ToString();
        }

        /// <summary>
        /// Повертає лише літери рядка.
        /// </summary>
        public string GetLetters()
        {
            StringBuilder sb = new();
            foreach (char ch in Value)
                if (char.IsLetter(ch))
                    sb.Append(ch);

            return sb.ToString();
        }

        /// <summary>
        /// Перегруповує символи так:
        ///     спочатку літери, потім цифри, потім інші символи.
        /// </summary>
        public void Regroup()
        {
            StringBuilder letters = new();
            StringBuilder digits = new();
            StringBuilder others = new();

            foreach (char ch in Value)
            {
                if (char.IsLetter(ch)) letters.Append(ch);
                else if (char.IsDigit(ch)) digits.Append(ch);
                else others.Append(ch);
            }

            Value = letters.ToString() + digits + others;
        }

        public override string ToString() => Value;

        /// <summary>
        /// Реалізація IComparable — порівняння за довжиною, потім за алфавітом.
        /// </summary>
        public int CompareTo(Row? other)
        {
            if (other is null) return 1;

            int cmp = Length.CompareTo(other.Length);
            if (cmp != 0) return cmp;

            return string.Compare(Value, other.Value, StringComparison.Ordinal);
        }
    }
}
