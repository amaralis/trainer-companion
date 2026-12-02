# Enum Comboboxes

To populate a ComboBox with enum values in a WPF application, you can use the `ComboboxItem<T>` class to create a list of items that represent the enum values. This allows you to bind the ComboBox to a collection of `ComboboxItem<T>` objects, where each item has a value and display text.

## Steps:

1. Define your enum, for example:
```csharp
public enum CourseType
{
    Online,
    InPerson,
    Hybrid
}
```

2. Create a list of `ComboboxItem<CourseType>` in your ViewModel:
```csharp
public IEnumerable<ComboboxItem<CourseType>> PossibleCourseTypes { get; } = new List<ComboboxItem<CourseType>>()
{
    new(CourseType.Online, Strings.InputPrompt_CourseType_Online),
    new(CourseType.InPerson, Strings.InputPrompt_CourseType_InPerson),
    new(CourseType.Hybrid, Strings.InputPrompt_CourseType_Hybrid)
};
```

3. Bind the ComboBox in your XAML to the `PossibleCourseTypes` collection:
```xml
<ComboBox
    ItemsSource="{Binding PossibleCourseTypes}"
    DisplayMemberPath="DisplayText"
    SelectedValuePath="Value"
    SelectedValue="{Binding Type, Mode=TwoWay}" />
```

4. That's it! The ComboBox will now display the enum values with their corresponding display text, and the selected value will be bound to the `Type` property in your ViewModel.

**Note**: Leaving `Mode=TwoWay` on the `SelectedValue` binding ensures that the default option you set in the ViewModel is displayed when the ComboBox is initialized.