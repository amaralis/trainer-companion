# Adding a New Screen

## Overview

Trainer Companion uses a ViewModel-first MVVM architecture.

Screens are rendered through the following pipeline:

```text
ViewModel
↓
ContentControl
↓
ContentPresenter
↓
DataTemplate
↓
View
```

Views do not create their own ViewModels.

Instead, the application selects a ViewModel, and WPF automatically locates the corresponding View through DataTemplates.

---

## 1. Create the ViewModel

Example:

```csharp
public class AllStudentsViewModel
    : ObservableObjectBase,
      IAsyncInitializable
{
}
```

### WARNING:
*** All ViewModels must inherit from `ObservableObjectBase` if they require data binding and UI notifications. ***
***If the ViewModel requires data loading, implement `IAsyncInitializable` and place the logic in `InitializeAsync()`.***

The ViewModel contains:

- State
- Commands
- Data loading logic
- Validation logic

The ViewModel must not contain UI elements.

---

## 2. Create the View

Example:

```text
Views/
└── Students/
    └── AllStudentsView.xaml
```

The View is responsible only for presentation.

Do **not** assign a DataContext in the View code-behind. The ViewModel will be assigned automatically through the DataTemplate system.

---

## 3. Register a DataTemplate

Add a DataTemplate to App.xaml.

```xml
<Application.Resources>
    <ResourceDictionary>
        <DataTemplate DataType="{x:Type vmallstudents:AllStudentsViewModel}">
            <vallstudents:AllStudentsView />
        </DataTemplate>
    </ResourceDictionary>
</Application.Resources>
```

This tells WPF:

> Whenever a ContentControl receives an AllStudentsViewModel, render an AllStudentsView.

The ViewModel acts as the key.

The View acts as the visual representation.

If the `Application.Resources` dictionary starts to grow too large, consider moving each DataTemplate into its own XAML file and merging them into App.xaml.

---

## 4. Navigate to the ViewModel

Example:

```csharp
await Navigator.GoToAsync(
    new AllStudentsViewModel());
```

The navigator updates:

```csharp
Current
```

which is bound to the application's ContentControl in `MainWindow.xaml`:

```xml
<ContentControl Content="{Binding Navigator.Current}" />
```

---

## 5. DataContext Assignment Happens Automatically

When the `ContentControl` receives a ViewModel:

```text
ContentControl.Content
↓
SomeViewModel
```

WPF creates an internal `ContentPresenter`.

The ContentPresenter:

1. Receives the ViewModel
2. Searches for a matching `DataTemplate`
3. Creates the View specified by the template
4. Assigns the ViewModel as the View's `DataContext`

Conceptually:

```text
AllStudentsViewModel
↓
DataTemplate
↓
AllStudentsView
↓
DataContext = AllStudentsViewModel
```

No manual assignment is necessary.

---

## 6. Bind UI Elements

Inside the View, bind directly to ViewModel properties.

Example:

```xml
<ListBox ItemsSource="{Binding Students}" />
```

```xml
<TextBlock Text="{Binding StatusMessage}" />
```

```xml
<Button Command="{Binding SaveCommand}" />
```

These bindings work because the ViewModel has already been assigned as the View's DataContext.

---

## 7. Optional: Async Initialization

If a ViewModel requires data loading:

```csharp
public class AllStudentsViewModel
    : ObservableObjectBase,
      IAsyncInitializable
{
    public async Task InitializeAsync()
    {
        ...
    }
}
```

Navigation code can detect this interface:

```csharp
if (Current is IAsyncInitializable initializable)
{
    await initializable.InitializeAsync();
}
```

This keeps initialization logic inside the ViewModel while maintaining a generic navigation mechanism.

---

## Full Rendering Sequence

```text
User clicks navigation button
↓
Navigator.Current updated
↓
ContentControl.Content updated
↓
ContentPresenter created
↓
Matching DataTemplate located
↓
View instantiated
↓
ViewModel assigned as DataContext
↓
Bindings resolve
↓
Screen displayed
```

---

## Key Rule

Views should never know how to create ViewModels.

ViewModels should never know how to create Views.

The bridge between the two is the DataTemplate system:

```text
ViewModel
↓
DataTemplate
↓
View
```

This keeps presentation concerns separate from application logic and allows navigation to be expressed in terms of ViewModels rather than UI controls.

---

## Common Debugging Checklist

When a screen displays the ViewModel type name instead of the View:

```text
trainer_companion.ViewModels.AllStudentsViewModel
```

check:

- Is there a DataTemplate for the ViewModel?
- Is the DataTemplate merged into App.xaml?
- Is the DataType namespace correct?
- Is the View namespace correct?

Displaying the ViewModel type name usually means WPF received the ViewModel but could not find a matching DataTemplate.

---

## Mental Model

Think:

```text
"Show this ViewModel."
```

Not:

```text
"Show this View."
```

In a ViewModel-first architecture, the current ViewModel determines which View WPF renders automatically.