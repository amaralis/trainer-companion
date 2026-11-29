using System.Diagnostics;

namespace trainer_companion.Configuration
{
    /// <summary>
    /// Provides application configuration settings.
    /// </summary>
    /// <remarks>Loads settings from appsettings.json and provides the current AppSettings instance.</remarks>
	public static class Config
	{
        public static AppSettings Current
        {
            get;
            private set;
        } = new();

        /// <summary>
        /// Loads application settings from appsettings.json.
        /// </summary>
        /// <remarks>When appsettings.json is unavailable or cannot be loaded, a new AppSettings instance is created and configuration loading
        /// failures are written to the trace output.</remarks>
        public static void Load()
        {
            try
            {
                if (System.IO.File.Exists("appsettings.json"))
                {
                    string json = System.IO.File.ReadAllText("appsettings.json");
                    Current = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error loading configuration: {ex}");
            }
        }
    }
}
