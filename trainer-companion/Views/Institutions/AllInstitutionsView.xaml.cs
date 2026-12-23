using System.Windows;
using System.Windows.Controls;

namespace trainer_companion.Views.Institutions
{
    public partial class AllInstitutionsView : ContentControl
    {
        public AllInstitutionsView()
        {
            InitializeComponent();
        }

        private void OnDataGridLoaded(object sender, RoutedEventArgs e)
        {
            if (InstitutionsDataGrid.SelectedItem != null)
            {
                InstitutionsDataGrid.ScrollIntoView(InstitutionsDataGrid.SelectedItem);
            }
        }
    }
}
