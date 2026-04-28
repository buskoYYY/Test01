using System;

namespace Test01.Inventory
{
    public readonly struct ItemId : IEquatable<ItemId>
    {
        public static readonly ItemId Empty = new ItemId(string.Empty);

        private ItemId(string value)
        {
            Value = value;
        }

        public string Value { get; }

        public bool IsValid => !string.IsNullOrEmpty(Value);

        public static bool TryParse(string raw, out ItemId id)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                id = Empty;
                return false;
            }

            id = new ItemId(raw.Trim());
            return true;
        }

        public static ItemId ParseOrEmpty(string raw)
        {
            return TryParse(raw, out var id) ? id : Empty;
        }

        public bool Equals(ItemId other)
        {
            return string.Equals(Value, other.Value, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is ItemId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        }

        public override string ToString()
        {
            return Value ?? string.Empty;
        }

        public static bool operator ==(ItemId left, ItemId right) => left.Equals(right);
        public static bool operator !=(ItemId left, ItemId right) => !left.Equals(right);
    }
}
