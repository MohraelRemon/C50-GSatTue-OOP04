using System;

namespace oop1
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return "No Shipment";

            string typeName = shipment switch
            {
                StandardShipment => "Standard",
                ExpressShipment => "Express",
                PriorityInternationalShipment => "Priority International",
                InternationalShipment => "International",
                CompletedShipment => "Completed",
                _ => shipment.GetType().Name
            };

            return $"{shipment.TrackingCode} | {typeName} | {shipment.Weight:0.##} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            return string.Equals(shipment.GetTrackingStatus(), "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}
