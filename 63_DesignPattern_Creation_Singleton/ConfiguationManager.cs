using System;
using System.Reflection.Metadata;

namespace _63_DesignPattern_Creation_Singleton
{
    public class ConfigurationManager
    {
        // The single instance of the class.
        private static ConfigurationManager? _instance;

        // A lock object to ensure thread safety during instance creation.
        private static readonly object _lock = new object();

        // Private constructor to prevent direct instantiation.
        private ConfigurationManager()
        {
            // Simulate loading configuration settings from a file
            Console.WriteLine("ConfigurationManager: Loading settings...");
            Settings = new Dictionary<string, string>
        {
            { "ApiUrl", "https://api.example.com" },
            { "ApiKey", "123-abc-789" }
        };
        }

        // Public property to hold the loaded settings.
        public Dictionary<string, string> Settings { get; private set; }

        // The public static method to get the single instance.
        public static ConfigurationManager GetInstance()
        {
            // Double-check locking for thread safety.
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ConfigurationManager();
                    }
                }
            }
            return _instance;
        }
    }
}
