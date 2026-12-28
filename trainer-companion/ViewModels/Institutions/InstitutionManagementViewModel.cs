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
        private AddNewCourseViewModel? _addNewCourseViewModel;
        private InstitutionCoursesViewModel _institutionCoursesViewModel;
        private bool _isCoursesTabSelected;
        private bool _isOverviewTabSelected;
        private int _institutionId;
        private bool _isAddingCourse;
        public ICommand ViewAllInstitutionsCommand { get; private set; }
        public ICommand AddCourseCommand { get; private set; }
        public Action? ViewAllInstitutionsClicked { get; set; }

        public InstitutionCoursesViewModel InstitutionCoursesViewModel
        {
            get { return _institutionCoursesViewModel; }
            set
            {
                _institutionCoursesViewModel = value;
                OnPropertyChanged();
            }
        }

        public AddNewCourseViewModel AddNewCourseViewModel
        {
            get { return _addNewCourseViewModel!; }
            set
            {
                _addNewCourseViewModel = value;
                OnPropertyChanged();
            }
        }

        public bool IsAddingCourse
        {
            get { return _isAddingCourse; }
            set
            {
                _isAddingCourse = value;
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

            _institutionCoursesViewModel = new(institutionId);
            _ = InstitutionCoursesViewModel.InitializeAsync();

			_institutionOverviewViewModel = new InstitutionOverviewViewModel(institutionId);
            _ = InstitutionOverviewViewModel.InitializeAsync();

            AddNewCourseViewModel = new(institutionId);
            AddNewCourseViewModel.NewCourseAdded += OnNewCourseAdded;
            AddNewCourseViewModel.CancelAddCourse += OnCancelAddCourse;

            ViewAllInstitutionsCommand = new BtnClickNoArgsRelayCommand(OnViewAllInstitutionsClicked);
            AddCourseCommand = new BtnClickNoArgsRelayCommand(OnAddCourseClicked);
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

        private void OnAddCourseClicked()
        {
            AddNewCourseViewModel = new(_institutionId);
            AddNewCourseViewModel.NewCourseAdded += OnNewCourseAdded;
            AddNewCourseViewModel.CancelAddCourse += OnCancelAddCourse;
            IsAddingCourse = true;
        }

        private async void OnNewCourseAdded()
        {
            try
            {
                await InstitutionCoursesViewModel.UpdateAsync();
                await InstitutionOverviewViewModel.UpdateAsync();
                IsAddingCourse = false;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error updating courses or institution overview data after addment for institution with id {_institutionId}:\n{ex}");
            }
        }

        private void OnCancelAddCourse()
        {
            IsAddingCourse = false;
        }
    }
}
