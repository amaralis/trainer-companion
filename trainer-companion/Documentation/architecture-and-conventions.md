# Trainer Companion: Architecture and Conventions

> Working architecture notes based on design discussions through December 2026. This is a record of **intent and known decisions**, not an audit of the current codebase. Names and contracts should be checked against the implementation before treating examples as authoritative.

## 1. Purpose and design priorities

Trainer Companion is a C# desktop application intended for managing the user's training work and serving as an actively maintained portfolio project. Its features are being shaped by real workflows in the Portuguese training context, rather than by speculative requirements.

Priorities:

- Keep the code explicit, understandable and maintainable, even after time away from the project.
- Prefer a small, working implementation over premature abstractions.
- Make navigation and editing behavior predictable across entities.
- Prefer fresh, focused database reads to long-lived shared mutable state and cache invalidation.
- Add dependencies deliberately; avoid packages for minor convenience when existing framework capabilities suffice.
- Allow for growth without implementing features whose requirements are not yet known.

## 2. Technology stack

- **C# / WPF** for the desktop application and user interface.
- **MVVM**: views present controls; ViewModels own presentation state, interaction logic, commands and error feedback; repositories own database access.
- **SQLite + Entity Framework Core** for current persistence, LINQ queries, many-to-many relationships and migrations.
- **Fluent theme** for WPF styling; UI strings localized through a `.resx` resource (`Strings.resx`).
- **Git** for change history and checkpoints.

A remote database has been discussed as a future possibility. It is **not established as implemented**. Data durability can also be addressed with backups, without necessarily replacing SQLite.

## 3. Navigation: two levels, distinct responsibilities

### Global navigation

The application has a navigator that chooses the active **workspace**, maintains workspace navigation history and coordinates asynchronous initialization using existing contracts. Workspaces are the destinations selected through the side panel or deep links from other UI components.

The global navigator should not track individual tabs or internal list-versus-management panes.

### Navigation within a workspace

Each entity workspace follows a consistent pattern:

1. **All-items pane**: shown when the user enters from the workspace side panel without selecting a particular entity.
2. **Management pane**: shown when an entity ID is supplied, for example from a card or row elsewhere in the application.
3. A clearly named **“View all …”** action returns to the list pane without invoking the global navigator's Back operation.
4. The management pane contains tabs for the entity's related views and functions.

Reason: the application should not have two competing meanings for Back. The global navigator owns which workspace is active; the workspace owns what is displayed inside itself.

Established examples:

- **Courses**: `AllCoursesViewModel` or `CourseManagementViewModel`; management includes Overview and Trainees, with other course-specific tabs anticipated.
- **Trainees**: `AllTraineesViewModel` or `TraineeManagementViewModel`; management has Overview, enrolled Courses and Notes.
- **Institutions**: being refactored to the same list/management pattern. Intended management tabs include Overview and Courses, with possible other related tabs when requirements justify them. Do not assume every proposed tab has been implemented.

An institution is higher in the relationship hierarchy, but it is **not** exempt from the shared user-interaction pattern.

## 4. ViewModel ownership and lifecycle

A ViewModel belongs to the **UI feature that creates, displays and owns its lifecycle**, not necessarily to the entity it queries or lists.

Examples:

- `CourseTraineesViewModel` belongs under the **Courses** feature: it represents trainees enrolled in one course.
- `TraineeCoursesViewModel` belongs under the **Trainees** feature: it represents courses for one trainee.
- A ViewModel may call a repository for a different entity, without moving to that entity's namespace.

Principle: **organize ViewModels by their owning UI context; organize repositories by the data operations they own.** This prevents the course/trainee namespace confusion encountered during earlier refactors.

Prefer passing stable **integer IDs** across navigation and into management ViewModel constructors, rather than passing tracked entity objects. Entity instances can become stale, differ by EF Core context, or create confusing object-identity bugs.

If a management ViewModel cannot exist meaningfully without an ID, its constructor should require a non-nullable ID. A nullable navigation selection can be checked and unpacked at its boundary (`if (CurrentId is int id)`).

When replacing a child ViewModel:

- Notify the binding system (`OnPropertyChanged`) when the child property changes.
- Subscribe to the new instance's relevant events, such as selection or cancellation.
- Detach subscriptions from an old instance when necessary to avoid duplicate handlers or retained references.
- Do not assume creating a new ViewModel automatically updates the rendered view.

## 5. Asynchronous initialization and loading behavior

Constructors establish identity and dependencies. **Asynchronous database operations happen after construction**, through an awaitable initialization method.

The application uses `IAsyncChildrenInitializable` to coordinate initialization of child ViewModels. Its actual member names should be checked in code.
### *The navigator consumes that contract, but **internal pane changes can consume it too**; initialization is a lifecycle concern, not synonymous with global navigation. Call `InitializeChildrenAsync` from the caller when instantiating a new viewmodel that implements `IAsyncChildrenInitializable` without resorting to the navigator.*

A management ViewModel can initialize its child tabs explicitly. Whether all children initialize immediately or a tab loads only when selected should be driven by the tab's required workflow, not by assumptions about eager loading.

Base ViewModels derive from an `ObservableObjectBase` that includes property-change notification helpers and an **`IsLoading`** property.

Preferred loading sequence for a pane whose loading state should be visible:

1. Construct the target ViewModel.
2. Assign it as the visible pane and notify WPF.
3. Set `IsLoading = true` before data retrieval.
4. Await initialization and update bound properties as results arrive.
5. Handle database-operation failures in the ViewModel that can give meaningful local UI feedback.
6. Reset `IsLoading = false` in `finally`, even after an exception or early return.

`await` does **not** inherently create another thread. It yields UI execution only when the awaited operation is genuinely asynchronous and incomplete. SQLite's provider can complete asynchronous APIs synchronously; a slow synchronous operation can still block the WPF UI.

For latency testing, inject a **debug-only `await Task.Delay(...)` in the repository** rather than in the UI ViewModel, so the actual ViewModel loading/error state is exercised. A simulated exception can also test error feedback. Remove or disable simulation outside tests.

Avoid `async void` except where required by an event/delegate signature; its caller cannot await it and unexpected exceptions need careful handling. Prefer `async Task` throughout awaitable code.

## 6. Data access and repository boundaries

Repositories are organized around **entities/operations**, not the workspace from which they are called.

- A course created from the Institutions workspace is still added through `CourseRepository`.
- `TraineeRepository.GetByCourseIdAsync(courseId)` is appropriate when the request is for trainees associated with a course.
- `CourseRepository.GetByInstitutionIdAsync(institutionId)` is appropriate when the request is for courses associated with an institution.

Name methods using the repository as context:

- Basic CRUD: `GetByIdAsync`, `GetAllAsync`, `AddAsync`, `DeleteAsync` when unambiguous.
- Filtered queries: `GetByCourseIdAsync`, `GetByInstitutionIdAsync`.
- View-specific queries/projections: `GetOverviewAsync`, `GetListItemsAsync`.
- Related aggregates: explicit names such as `GetTraineeCountAsync` when `GetCountAsync` would be ambiguous.

If a future operation orchestrates several aggregates with complex transaction rules, consider a service then; do not create one preemptively for straightforward CRUD.

### Fresh reads instead of cross-tab synchronization

Tabs are intended to own their **own data and database-loading behavior**. Switching to a tab can trigger a focused fresh read; navigating back to a list can recreate/refetch its ViewModel.

Reason: the expected scale is modest, and occasional loading latency is an acceptable cost for avoiding stale entity copies, event webs and global cache invalidation.

This does **not** justify one database request per repeated visual item. A collection of 50 course cards should not issue 50 separate queries. Fetch the collection and its necessary focused data in **one projected query**, then render individual items without further reads. This is the difference between intentional per-tab refreshes and an accidental N+1 query design.

## 7. Entities, DTOs and projection queries

- **Entity models** represent persistent domain data and relationships.
- **DTOs** represent precisely the data a particular operation/view needs.
- **ViewModels** own presentation state, commands, loading and feedback.

DTOs are especially appropriate for lists and summaries combining related fields and aggregates. Examples discussed or implemented include `CourseOverviewData`, course list-row DTOs, and enrolled-course DTOs. Exact type names may differ in the current code.

Example pattern (illustrative property names):

```csharp
return await context.Courses
    .Where(c => c.InstitutionId == institutionId)
    .Select(c => new CourseListItemData
    {
        Id = c.Id,
        Name = c.Name,
        InstitutionName = c.Institution.Name,
        TraineeCount = c.Trainees.Count
    })
    .ToListAsync();
```

EF Core can translate navigation access and `Count` into SQL joins/subqueries without loading whole related entity graphs. `.Include()` is useful for materializing related entities, but usually unnecessary when projecting to a DTO.

DTOs can be ordinary classes; `record` is an option, not a requirement. Keep separate DTOs for unrelated use cases even if they overlap. Not every query needs a DTO, particularly when the whole entity is genuinely required.

**Current institution refactor:** delete the course-card pipeline and reuse the existing course-list DataGrid DTO for the institution's Courses tab. Move from per-card reads to one collection query, and pass `InstitutionId` rather than an Institution entity into the management flow.

## 8. Entity editing and relationship actions

Each entity has one **primary workspace** where its core properties are edited:

- Edit institutions in Institutions.
- Edit courses in Courses.
- Edit trainee personal details in Trainees.

Other workspaces can display summaries and navigate to the owning workspace, rather than embedding independent editors everywhere.

**Exception:** relationship-specific actions belong in their relevant context. Enrolling a trainee in a course remains a natural Courses-workspace operation. Creating a course from an institution is an Institutions-workspace action whose database write nevertheless goes through `CourseRepository`.

Reason: consistent UX and fewer nested editing panes, duplicated validation paths, stale copies and ambiguous navigation states.

The course management pane already includes a top region with actions such as **View all courses** and **Enroll trainee**, with an expandable enrollment editor.

## 9. Trainee identity and enrollment integrity

The application models a many-to-many Course–Trainee relationship. EF Core can traverse the relationship through navigation properties and manage the join table; a conventional join table enforces unique course/trainee pairs.

Distinguish:

1. Creating a new **Trainee** record.
2. Enrolling an **existing Trainee** in a Course.

A notification email address is an explicitly chosen **unique requirement** for trainee records. Names must not be assumed globally unique, and users can enter different variants of the same real name on different occasions.

No realistic validation can perfectly prove real-world identity. Planned or discussed safeguards:

- Enforce unique notification emails in application/database logic.
- Search for likely existing trainees during enrollment, warn and present potential matches.
- Let users deliberately choose an existing person or create a new one.
- Consider merge/correction tooling only when a concrete need arises; do not build it speculatively.

Database identity uses stable IDs, not email or name strings.

## 10. WPF binding and presentation conventions

### Bindings

Explicitly specify binding modes in XAML (`Mode=TwoWay`, `Mode=OneWay`) because the information flow should remain readily apparent even when WPF has defaults.

Properties bound to the UI raise `OnPropertyChanged()` when changed programmatically. Updating data properties to clear a new-trainee form is **not** giving the ViewModel knowledge of WPF controls. Manipulating a `TextBox` directly inside a ViewModel would be.

### ViewModel-to-View rendering

The app uses **implicit `DataTemplate`s**, typically defined in `App.xaml`, to map ViewModel types to their corresponding WPF views. When a `ContentControl` (or a `UserControl` used as a content host) receives a ViewModel through its `Content` binding, WPF resolves the relevant DataTemplate.

Add a matching ViewModel/View template whenever a new view pair is introduced. A `ContentControl` has one content object; a Grid can be that one object and contain multiple children.

### Reusable display templates

Reusable note presentation can be a keyed `DataTemplate` in a ResourceDictionary, for example `Resources/Notes/SingleNoteTemplate.xaml` with `x:Key="SingleNoteTemplate"`.

The dictionary is merged through `Application.Resources > ResourceDictionary > ResourceDictionary.MergedDictionaries`, then used with:

```xml
<ListBox ItemsSource="{Binding Notes}"
         ItemTemplate="{StaticResource SingleNoteTemplate}" />
```

The **Notes tab** still has its own `TraineeNotesViewModel` and `TraineeNotesView`, owning loading and CRUD. An individual note generally does not need its own ViewModel merely to render text.

`{StaticResource ...}` looks up objects by a WPF resource key; `{x:Static res:Strings.Some_String}` accesses a CLR static property generated from the `.resx` strings resource. These are distinct lookup systems.

### Tabs

`TabControl` switches tab content itself: do not implement a second navigator to accomplish that. `SelectedIndex` can be bound for programmatic selection; individual `TabItem.IsSelected` bindings are another option when tab-local activation matters. Keep tab-switch logic deliberate and avoid coupling tabs through shared mutable data.

## 11. Localization and visual conventions

User-facing strings are stored in `Strings.resx`, with contextual semantic names such as `Tab_Overview` and `AllCoursesList_Header_Institution`. XAML refers to these via generated static resource properties, for example `{x:Static res:Strings.Tab_Overview}`.

A consistent naming convention is more useful than perfect terseness, but do not infer that Visual Studio or packages automatically added localization strings: earlier entries were manually created while adapting generated boilerplate.

For UI consistency, share interaction patterns across workspaces while allowing feature-specific layouts. Avoid adding styling dependencies solely for a cosmetic issue. Readability on a large monitor, including DataGrid row tracking, remains a practical concern, but should be addressed from observed usage.

## 12. How to add a view

*This method is subject to change and different views may end up in their own resource files.*

After creating a view and related view model, import the namespaces following the naming conventions in `App.xaml`: `vviewname` for the view's namespace, and `vmviewmodelname` for the view model's namespace.

Add a `DataTemplate` with the `DataType="{x:Type vmviewmodelname:ViewModelNameViewModel}"` property. Add a `<vviewname:ViewNameView />` view inside it.

## 13. How views are rendered

View rendering is achieved through resource dictionaries in `App.xaml`. WPF will look in this file for the view and viewmodel in order to know how to render a view and which view model gives it its data context. 

## 14. Exceptions, migrations and testing

- Repositories perform the database work; ViewModels catch expected failures when they can present useful local feedback.
- Avoid swallowing programming errors behind generic “database operation failed” UI messages.
- `finally` is appropriate for restoring `IsLoading` or other guaranteed cleanup state.
- Treat EF Core migrations as code changes that need review; migration diffs are based on the previous **model snapshot**, not inspection of the live SQLite schema.
- The project previously encountered an out-of-sync migration history and a stale SQLite `__EFMigrationsLock` after a crash. Do not mix `EnsureCreated()` with a migrations-managed schema.
- Favor short Git checkpoints during significant refactors; review accidental project-wide Replace All changes through diffs and smoke tests.
- Tests/smoke checks should exercise workspace navigation, list/management switching, selected-tab loading, enrollment, notes, and database persistence.

## 15. Known near-term work and open questions

**Current priority: institution workspace normalization.**

- Establish the same All Institutions / Institution Management split used elsewhere.
- Use `InstitutionId` at the management boundary instead of persisting a selected Institution entity.
- Replace the course-card pipeline with the existing courses DataGrid/DTO projection.
- Fetch all courses for one institution (including any required aggregate summaries) in one repository read.
- Put editing of course core details exclusively in the Courses workspace; navigate there from institution course entries.
- Finish consistent `IsLoading` behavior: render the destination pane before awaiting slow initialization, provide visible feedback, and test delays at the repository boundary.
- Add institution tabs incrementally according to real requirements instead of creating every possible tab immediately.

**Deliberately unresolved:** exact institution tab set, remote database strategy versus backup strategy, final trainee enrollment identity-matching rules and merge workflow, and more specialized training attendance/assessment requirements.

---

## Quick rules for Future Me

1. **Navigator chooses the workspace; workspace chooses its pane; `TabControl` chooses its tab.**
2. **Pass IDs, not stale EF entity instances, between views.**
3. **ViewModels live with the UI feature that owns them; repositories live with the data operations they own.**
4. **Each tab owns and refreshes its data; do not synchronize duplicate editable state between tabs.**
5. **One collection query, not one query per row/card.**
6. **DTOs carry view-specific data; entities model persistence; ViewModels manage interaction.**
7. **Every entity's core properties have one home for editing; relationship actions can live with the relevant context.**
8. **Instantiate, subscribe, notify, initialize; handle errors locally and clear loading state in `finally`.**
9. **Favor explicit flow, readable names, and small checkpoints over clever framework machinery.**
10. **Document deviations when a real workflow justifies an exception.**
