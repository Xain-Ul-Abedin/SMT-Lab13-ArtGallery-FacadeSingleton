using System;

namespace ArtGalleryLab13_FacadeSingleton
{
    // Thread-safe Singleton managing global Online Art Gallery configuration & audit log
    public sealed class GalleryConfiguration
    {
        private static GalleryConfiguration? _instance;
        private static readonly object _lock = new object();

        public string GalleryName { get; }
        public string Currency { get; }
        public decimal TaxRate { get; }
        public int LogCount { get; private set; }

        private GalleryConfiguration()
        {
            GalleryName = "Online Art Gallery";
            Currency = "USD";
            TaxRate = 0.05m;
            LogCount = 0;
        }

        public static GalleryConfiguration Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new GalleryConfiguration();
                    }
                }
                return _instance;
            }
        }

        public void LogEvent(string message)
        {
            LogCount++;
            Console.WriteLine($"  [LOG #{LogCount}] {message}");
        }
    }
}
