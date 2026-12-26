using System;

namespace ArtGalleryLab13_FacadeSingleton
{
    // Subsystems hidden behind GalleryOrderFacade
    public class InventoryService
    {
        public bool CheckAndReserve(int artworkId, string title)
        {
            Console.WriteLine($"  [Inventory] Reserved Artwork #{artworkId}: '{title}'.");
            return true;
        }
    }

    public class PaymentService
    {
        public bool ChargePayment(string customerName, decimal amount, string currency)
        {
            Console.WriteLine($"  [Payment]   Charged {currency} {amount:F2} from {customerName}.");
            return true;
        }
    }

    public class ShippingService
    {
        public string ScheduleShipment(string address)
        {
            string trackingNo = "OAG-TRK-2026-8841";
            Console.WriteLine($"  [Shipping]  Scheduled delivery to '{address}' | Tracking: {trackingNo}");
            return trackingNo;
        }
    }

    public class NotificationService
    {
        public void SendConfirmation(string customerName, string title, string trackingNo)
        {
            Console.WriteLine($"  [Notify]    Sent order confirmation for '{title}' to {customerName} ({trackingNo}).");
        }
    }

    // Facade unifying all checkout subsystems into a single simple call
    public class GalleryOrderFacade
    {
        private readonly InventoryService _inventory = new InventoryService();
        private readonly PaymentService _payment = new PaymentService();
        private readonly ShippingService _shipping = new ShippingService();
        private readonly NotificationService _notify = new NotificationService();

        public void PlaceArtworkOrder(int artworkId, string title, decimal basePrice, string customerName, string address)
        {
            GalleryConfiguration config = GalleryConfiguration.Instance;
            Console.WriteLine($"Processing order for '{title}' via {config.GalleryName}...");

            if (!_inventory.CheckAndReserve(artworkId, title))
                return;

            decimal total = basePrice + (basePrice * config.TaxRate);
            if (!_payment.ChargePayment(customerName, total, config.Currency))
                return;

            string tracking = _shipping.ScheduleShipment(address);
            _notify.SendConfirmation(customerName, title, tracking);
            config.LogEvent($"Order completed: Artwork #{artworkId} sold to {customerName} ({config.Currency} {total:F2}).");
        }
    }
}
