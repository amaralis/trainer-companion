namespace trainer_companion.dto
{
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
