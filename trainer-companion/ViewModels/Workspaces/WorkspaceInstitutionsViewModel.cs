using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        public AllInstitutionsViewModel AllInstitutionsViewModel { get; set; }
        public InstitutionDetailsViewModel? InstitutionDetailsViewModel { get; set; }
        private Institution? SelectedInstitution { get; set; } = null;
        public ICommand ShowCreateInstitutionPaneCommand { get; }
        private ObservableObjectBase? _currentPane; // This will probably be initialized to a loading spinner or something.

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
            ShowCreateInstitutionPaneCommand = new BtnClickRelayCommand(ShowCreateInstitutionPane);

            // Subscribe to the InstitutionsListChanged event of the CreateInstitutionViewModel.
            // Subscribe to the SelectedInstitutionChanged event of the AllInstitutionsViewModel.
            // Verify no chance of memory leak here, as the WorkspaceInstitutionsViewModel is long-lived and the child viewmodels are also long-lived.
            CreateInstitutionViewModel.InstitutionsListChanged += OnInstitutionCreated;
            AllInstitutionsViewModel.SelectedInstitutionChanged += OnSelectedInstitutionChanged;
        }

        private async void OnInstitutionCreated(object? sender, EventArgs e)
        {
            await AllInstitutionsViewModel.InitializeAsync(); // Refresh the list of institutions when a new institution is created.
        }

        private void OnSelectedInstitutionChanged(object? sender, EventArgs e)
        {
            if (AllInstitutionsViewModel.SelectedInstitution != null)
            {
                SelectedInstitution = AllInstitutionsViewModel.SelectedInstitution;
                InstitutionDetailsViewModel = new InstitutionDetailsViewModel(SelectedInstitution.Name, SelectedInstitution.Email, SelectedInstitution.Address);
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

            SelectFirstOrCreate();
        }

        /// <summary>
        /// Selects the first institution on the list in order to show its details, or shows the view for <see cref="CreateInstitutionViewModel"/>.
        /// </summary>
        private void SelectFirstOrCreate()
        {
            if (AllInstitutionsViewModel.Institutions.Count > 0)
            {
                SelectedInstitution = AllInstitutionsViewModel.Institutions[0];
                InstitutionDetailsViewModel = new InstitutionDetailsViewModel(SelectedInstitution.Name, SelectedInstitution.Email, SelectedInstitution.Address);
                CurrentPane = InstitutionDetailsViewModel;
            }
            else
            {
                CurrentPane = CreateInstitutionViewModel;
            }
        }

        public void ShowCreateInstitutionPane()
        {
            CurrentPane = CreateInstitutionViewModel;
        }
    }
}
