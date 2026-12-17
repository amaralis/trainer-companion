using Microsoft.EntityFrameworkCore;
using System.Windows;
using trainer_companion.Database;
using trainer_companion.Navigation;
using trainer_companion.Resources.Strings;
using trainer_companion.ViewModels;
using trainer_companion.Configuration;
using trainer_companion.ViewModels.Institutions;
using trainer_companion.ViewModels.Trainees;
using trainer_companion.ViewModels.Trainees;
using trainer_companion.Models;
using System.Diagnostics;
using trainer_companion.ViewModels.Workspaces;
using trainer_companion.ViewModels.Navigation;

namespace trainer_companion
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            /// <see cref="AppSettings"/> is instantiated by <see cref="Config"/> at application startup and is used to store the application's configuration settings, reflecting appsettings.json.
            /// Use Config.Appsettings to access the configuration settings throughout the application.
            Config.Load();

            try
            {

                await using (var db = new AppDbContext())
                {
                    // Apply all pending migrations.
                    await db.Database.MigrateAsync();
                }

                // Only show the application after the database is ready.
                var navigator = new Navigator();
                var sideNavVm = new SidePaneViewModel(navigator);
                var mvm = new MainWindowViewModel(navigator, sideNavVm);
                var window = new MainWindow { DataContext = mvm };
                window.Show();

                
                // Testing block

                using var context = new AppDbContext();

                //await navigator.GoToAsync(new CreateInstitutionViewModel());

                //var institution = await context.Institutions
                //    .SingleAsync(i => i.Id == 2);
                //Trace.WriteLine($"Navigating to CreateCourseViewModel with Institution: {institution.Name}");
                //await navigator.GoToAsync(new CreateCourseViewModel(institution));

                //var _course = await context.Trainees
                //    .SingleAsync(c => c.Id == 2);
                //Trace.WriteLine($"Navigating to EnrollNewTraineeViewModel with Course: {_course.Name}");
                //await navigator.GoToAsync(new EnrollNewTraineeViewModel(_course));

                //var trainee = await context.Trainees
                //    .SingleAsync(t => t.Id == 3);
                //Trace.WriteLine($"Navigating to CreateNoteViewModel with Trainee: {trainee.Name} - id #{trainee.Id}");
                //await navigator.GoToAsync(new CreateNoteViewModel(trainee));

                //await navigator.GoToAsync(new WorkspaceCoursesViewModel(navigator, null));
                await navigator.GoToAsync(new WorkspaceInstitutionsViewModel(navigator));

                // End testing block

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"{Strings.Errors_Database_FailedApplyMigrations_MessageBox}:\n\n{ex.Message}",
                    $"{Strings.Errors_Database_FailedApplyMigrations_Caption}",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown(-1);
            }

            
        }
    }

}
