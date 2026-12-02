namespace trainer_companion.dto
{
    /// <summary>
    /// Represents a combobox item with a value and display text that can be bound to enums. Check enum-comboboxes.md for usage examples.
    /// </summary>
    /// <typeparam name="T">The type of the item value.</typeparam>
    class ComboboxItem<T>
    {
        public T Value { get; set; }
        public string DisplayText { get; set; }
        public ComboboxItem(T value, string text)
        {
            Value = value;
            DisplayText = text;
        }
        public override string ToString()
        {
            return DisplayText;
        }
    }
}
