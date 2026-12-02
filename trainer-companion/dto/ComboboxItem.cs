namespace trainer_companion.dto
{
    /// <summary>
    /// Represents a combobox item with a value and display text.
    /// <example>
    /// Example usage in the <see cref="CourseViewModel"/> to provide options for a ComboBox in the UI::
    /// <code>
    /// `public IEnumerable<ComboboxItem<Course.Types>> PossibleCourseTypes { get; } = new List<ComboboxItem<Course.Types>>()`
    ///    {
    ///        new(Course.Types.Online, Strings.InputPrompt_CourseType_Online),
    ///        new(Course.Types.InPerson, Strings.InputPrompt_CourseType_InPerson),
    ///        new(Course.Types.Hybrid, Strings.InputPrompt_CourseType_Hybrid)
    ///    };
    /// </code>
    /// Then, in the view:
    /// <code>
    /// <ComboBox
    ///     ItemsSource="{Binding PossibleCourseTypes}"
    ///     DisplayMemberPath="DisplayText"
    ///     SelectedValuePath="Value"
    ///     SelectedValue="{Binding Type, Mode=TwoWay}" />
    /// </code>
    /// </example>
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
