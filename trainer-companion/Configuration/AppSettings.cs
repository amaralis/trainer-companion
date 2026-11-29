namespace trainer_companion.Configuration
{
    /// <summary>
    /// This class is instantiated by <see cref="Config"/> at application startup and is used to store the application's configuration settings.
    /// </summary>
    public class AppSettings
    {
        public string? Language
        {
            get;
            set;
        } = "en-US";
    }
}
