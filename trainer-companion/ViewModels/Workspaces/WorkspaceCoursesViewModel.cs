using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.Repositories.Courses;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceCoursesViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private Course? _currCourse;
        public AllCoursesViewModel AllCoursesViewModel { get; private set; }

        public Course CurrCourse
        {
            get { return _currCourse!; }
            set { _currCourse = value; }
        }

        public WorkspaceCoursesViewModel(Navigator n, Course? currCourse)
        {
            _navigator = n;
            CurrCourse = currCourse!;
            AllCoursesViewModel = new AllCoursesViewModel();
        }

        public async Task InitializeChildrenAsync()
        {
            await AllCoursesViewModel.InitializeAsync();
        }
    }
}
