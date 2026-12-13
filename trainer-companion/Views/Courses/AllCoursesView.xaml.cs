using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace trainer_companion.Views.Courses
{
    /// <summary>
    /// Interaction logic for AllCoursesView.xaml
    /// </summary>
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
