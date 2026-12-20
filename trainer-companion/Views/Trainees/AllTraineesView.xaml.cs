using System.Windows;
using System.Windows.Controls;

namespace trainer_companion.Views.Trainees
{
    public partial class AllTraineesView : ContentControl
    {
        public AllTraineesView()
        {
            InitializeComponent();
        }

        private void OnDataGridLoaded(object sender, RoutedEventArgs e)
        {
            if (TraineesDataGrid.SelectedItem != null)
            {
                TraineesDataGrid.ScrollIntoView(TraineesDataGrid.SelectedItem);
            }
        }
    }
}
