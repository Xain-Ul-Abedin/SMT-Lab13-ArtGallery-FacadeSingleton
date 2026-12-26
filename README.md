# SMT Lab 13: Facade & Singleton Design Patterns in C#

Online Art Gallery C# (.NET 10.0) console application demonstrating:
- **Singleton Pattern (`GalleryConfiguration.cs`)**: Thread-safe single instance managing global gallery configuration and audit logging.
- **Facade Pattern (`GalleryOrderFacade.cs`)**: Unified `PlaceArtworkOrder()` entry point coordinating Inventory, Payment, Shipping, and Notification subsystems.

## Run
```bash
dotnet run
```
