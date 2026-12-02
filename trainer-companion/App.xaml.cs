using Microsoft.EntityFrameworkCore;
using System.Windows;
using trainer_companion.Database;
using trainer_companion.Navigation;
using trainer_companion.Resources.Strings;
using trainer_companion.ViewModels;
using trainer_companion.Configuration;
using trainer_companion.ViewModels.Institutions;
using trainer_companion.ViewModels.Courses;
using trainer_companion.ViewModels.Trainees;
using trainer_companion.Models;
using System.Diagnostics;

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
                var mvm = new MainWindowViewModel(navigator);
                var window = new MainWindow { DataContext = mvm };
                window.Show();

                
                // Testing block

                using var context = new AppDbContext();

                //var institution = await context.Institutions
                //    .SingleAsync(i => i.Id == 1);
                //Trace.WriteLine($"Navigating to CreateCourseViewModel with Institution: {institution.Name}");

                //var course = await context.Courses
                //    .SingleAsync(c => c.Id == 2);
                //Trace.WriteLine($"Navigating to EnrollNewTraineeViewModel with Course: {course.Name}");

                await navigator.GoToAsync(new CreateInstitutionViewModel());
                //await navigator.GoToAsync(new CreateCourseViewModel(institution) { Institution = institution });
                //await navigator.GoToAsync(new EnrollNewTraineeViewModel(course));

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
