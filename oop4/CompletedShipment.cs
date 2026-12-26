using System;

namespace oop1
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 10m);

        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment: {TrackingCode} - {EstimatedCost:0.##} EGP");
        }
    }
}
