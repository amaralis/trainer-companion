using System.Windows;
using System.Windows.Controls;

namespace trainer_companion.Views.Courses
{
    public partial class AllCoursesView : ContentControl
    {
        public AllCoursesView()
        {
            InitializeComponent();
        }

        private void OnDataGridLoaded(object sender, RoutedEventArgs e)
        {
            if (CoursesDataGrid.SelectedItem != null)
            {
                CoursesDataGrid.ScrollIntoView(CoursesDataGrid.SelectedItem);
            }
        }
    }
}
