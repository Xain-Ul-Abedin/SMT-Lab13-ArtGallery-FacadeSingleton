using System;

namespace ArtGalleryLab13_FacadeSingleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  ONLINE ART GALLERY - FACADE & SINGLETON PATTERNS (LAB 13)");
            Console.WriteLine("=====================================================================\n");

            // [1] SINGLETON VERIFICATION
            Console.WriteLine("[1] Singleton Pattern - GalleryConfiguration Identity Check");
            GalleryConfiguration config1 = GalleryConfiguration.Instance;
            GalleryConfiguration config2 = GalleryConfiguration.Instance;
            Console.WriteLine($"  Gallery Name       : {config1.GalleryName}");
            Console.WriteLine($"  Currency / TaxRate : {config1.Currency} / {config1.TaxRate * 100:F0}%");
            Console.WriteLine($"  Same Instance?     : {ReferenceEquals(config1, config2)}");
            Console.WriteLine($"  HashCode Match     : {config1.GetHashCode()} == {config2.GetHashCode()}\n");

            // [2] FACADE VERIFICATION
            Console.WriteLine("[2] Facade Pattern - Simplified Single-Call Order Checkout");
            GalleryOrderFacade orderFacade = new GalleryOrderFacade();
            orderFacade.PlaceArtworkOrder(
                artworkId: 501,
                title: "Midnight Calligraphic Reverie",
                basePrice: 850.00m,
                customerName: "Zain-Ul-Abedin",
                address: "Model Town, Lahore"
            );

            Console.WriteLine($"\n  Total Singleton Log Entries: {config2.LogCount}");
        }
    }
}
