using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private InstitutionOverviewViewModel? _institutionOverviewViewModel;
        private AddNewInstitutionViewModel? _addNewInstitutionViewModel;
        private InstitutionCoursesViewModel _institutionCoursesViewModel;
        private bool _isCoursesTabSelected;
        private bool _isOverviewTabSelected;
        private int _institutionId;
        private bool _isAddingInstitution;
        public ICommand ViewAllInstitutionsCommand { get; private set; }
        public ICommand AddInstitutionCommand { get; private set; }
        public Action ViewAllInstitutionsClicked { get; set; }

        public InstitutionCoursesViewModel InstitutionCoursesViewModel
        {
            get { return _institutionCoursesViewModel; }
            set
            {
                _institutionCoursesViewModel = value;
                OnPropertyChanged();
            }
        }

        public AddNewInstitutionViewModel AddNewInstitutionViewModel
        {
            get { return _addNewInstitutionViewModel!; }
            set
            {
                _addNewInstitutionViewModel = value;
                OnPropertyChanged();
            }
        }

        public bool IsAddingInstitution
        {
            get { return _isAddingInstitution; }
            set
            {
                _isAddingInstitution = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// This is referenced on the WPF side.
        /// </summary>
        public bool IsOverviewTabSelected
        {
            get { return _isOverviewTabSelected; }
            set
            {
                _isOverviewTabSelected = value;

                if (value)
                {
                    OnOverviewTabSelected();
                }
            }
        }

        /// <summary>
        /// This is referenced on the WPF side.
        /// </summary>
        public bool IsCoursesTabSelected
        {
            get { return _isCoursesTabSelected; }
            set
            {
                _isCoursesTabSelected = value;
                if (value)
                {
                    OnCoursesTabSelected();
                }
            }
        }

        public InstitutionOverviewViewModel InstitutionOverviewViewModel
		{
			get { return _institutionOverviewViewModel!; }
			set
            {
                _institutionOverviewViewModel = value;
                OnPropertyChanged();
            }
		}

		public InstitutionManagementViewModel(int institutionId)
		{
            _institutionId = institutionId;

            InstitutionCoursesViewModel = new(institutionId);
            _ = InstitutionCoursesViewModel.InitializeAsync();

			InstitutionOverviewViewModel = new InstitutionOverviewViewModel(institutionId);
            _ = InstitutionOverviewViewModel.InitializeAsync();

            AddNewInstitutionViewModel = new(institutionId);
            AddNewInstitutionViewModel.NewCourseAdded += OnNewInstitutionAdded;
            AddNewInstitutionViewModel.CancelAddCourse += OnCancelAddInstitution;

            ViewAllInstitutionsCommand = new BtnClickNoArgsRelayCommand(OnViewAllInstitutionsClicked);
            AddInstitutionCommand = new BtnClickNoArgsRelayCommand(OnAddInstitutionClicked);
        }

        public async Task InitializeChildrenAsync()
        {
            await InstitutionOverviewViewModel.InitializeAsync();
        }

        private void OnViewAllInstitutionsClicked()
        {
            ViewAllInstitutionsClicked?.Invoke();
        }

        public async void OnCoursesTabSelected()
        {
            await InstitutionCoursesViewModel.UpdateAsync();
        }

        public async void OnOverviewTabSelected()
        {
            await InstitutionOverviewViewModel.UpdateAsync();
        }

        private void OnAddInstitutionClicked()
        {
            AddNewInstitutionViewModel = new(_institutionId);
            AddNewInstitutionViewModel.NewCourseAdded += OnNewInstitutionAdded;
            AddNewInstitutionViewModel.CancelAddCourse += OnCancelAddInstitution;
            IsAddingInstitution = true;
        }

        private async void OnNewInstitutionAdded()
        {
            try
            {
                await InstitutionCoursesViewModel.UpdateAsync();
                await InstitutionOverviewViewModel.UpdateAsync();
                IsAddingInstitution = false;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error updating courses or institution overview data after addment for institution with id {_institutionId}:\n{ex}");
            }
        }

        private void OnCancelAddInstitution()
        {
            IsAddingInstitution = false;
        }
    }
}
