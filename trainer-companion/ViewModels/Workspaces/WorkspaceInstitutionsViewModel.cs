using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Institutions;
using trainer_companion.ViewModels.Courses;
using trainer_companion.ViewModels.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    /// <summary>
    /// A class that orchestrates child views, instantiating them, listening to their events, and calling methods on them.
    /// <remarks>
    /// Child views have no knowledge about each other. They are self-contained and only communicate with the WorkspaceInstitutionsViewModel through events.
    /// </remarks>
    /// </summary>
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        public AllInstitutionsViewModel AllInstitutionsViewModel { get; set; }
        public InstitutionDetailsViewModel? InstitutionDetailsViewModel { get; set; }
        public EditCourseViewModel? EditCourseViewModel { get; set; }
        public ICommand ShowCreateInstitutionPaneCommand { get; }
        private ObservableObjectBase? _currentPane; // This will probably be initialized to a loading spinner or something.
        /// <summary>
        /// Institution IDs whose courses have already been loaded.
        /// </summary>
        private HashSet<int> _coursesLoadedForInstitutionIds = new HashSet<int>();

        public ObservableObjectBase? CurrentPane
        {
            get { return _currentPane; }
            set
            {
                _currentPane = value;
                OnPropertyChanged();
            }
        }

        public CreateInstitutionViewModel CreateInstitutionViewModel { get; } // Viewmodel for creating a new institution.

        public WorkspaceInstitutionsViewModel()
        {
            CreateInstitutionViewModel = new CreateInstitutionViewModel();
            AllInstitutionsViewModel = new AllInstitutionsViewModel();
            CurrentPane = null; // CurrentPane will be set in InitializeChildrenAsync() after fetching institutions.
            ShowCreateInstitutionPaneCommand = new BtnClickNoArgsRelayCommand(ShowCreateInstitutionPane);

            // Subscribe to the InstitutionAdded event of the CreateInstitutionViewModel.
            // Subscribe to the SelectedInstitutionChanged event of the AllInstitutionsViewModel.
            // Verify no chance of memory leak here, as the WorkspaceInstitutionsViewModel is long-lived and the child viewmodels are also long-lived.
            CreateInstitutionViewModel.InstitutionAdded += OnInstitutionCreated;
            CreateInstitutionViewModel.InstitutionCreationCancelled += OnInstitutionCreationCancelled;
            AllInstitutionsViewModel.SelectedInstitutionChanged += OnSelectedInstitutionChanged;
        }

        private void OnEditCourseRequested(object? sender, Course course)
        {
            EditCourseViewModel = new EditCourseViewModel(course);
            CurrentPane = EditCourseViewModel;
        }

        private void OnInstitutionCreationCancelled(object? sender, EventArgs e)
        {
            CurrentPane = InstitutionDetailsViewModel;
        }

        private async void OnInstitutionCreated(object? sender, Institution i)
        {
            await AllInstitutionsViewModel.InitializeAsync(); // Refresh the list of institutions when a new institution is created.
            AllInstitutionsViewModel.SelectInstitutionById(i.Id);
        }

        /// <summary>
        /// The instutions list is not populate with courses when the institution is first fetched from the database. This method fetches the courses for the selected institution and updates the InstitutionDetailsViewModel.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="i"></param>
        /// <returns></returns>
        private async void OnSelectedInstitutionChanged(object? sender, Institution i)
        {
            if (AllInstitutionsViewModel.SelectedInstitution != null)
            {
                if(!_coursesLoadedForInstitutionIds.Contains(i.Id))
                {
                    InstitutionRepository ir = new InstitutionRepository();
                    List<Course> courses = (await ir.GetCoursesByInstitutionIdAsync(i.Id)).ToList();
                    foreach (Course c in courses)
                    {
                        i.Courses.Add(c);
                    }
                }
                _coursesLoadedForInstitutionIds.Add(i.Id);
                InstitutionDetailsViewModel = new InstitutionDetailsViewModel(i);
                InstitutionDetailsViewModel.EditCourseRequested += OnEditCourseRequested;
                CurrentPane = InstitutionDetailsViewModel;
            }
        }

        /// <summary>
        /// Called by <see cref="Navigation.Navigator"/> on anything implementing <see cref="IAsyncChildrenInitializable"/>
        /// </summary>
        /// <returns></returns>
        public async Task InitializeChildrenAsync()
        {
            await AllInstitutionsViewModel.InitializeAsync();
        }

        public void ShowCreateInstitutionPane()
        {
            CurrentPane = CreateInstitutionViewModel;
        }
    }
}
