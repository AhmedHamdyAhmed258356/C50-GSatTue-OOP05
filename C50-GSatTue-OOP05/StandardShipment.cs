using System;

namespace C50_GSatTue_OOP05
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            TrackingStatus = "In Transit";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            Console.WriteLine($"{"Tracking Code",-14}: {TrackingCode}");
            Console.WriteLine($"{"Description",-14}: {Description}");
            Console.WriteLine($"{"Estimated Cost",-14}: {EstimatedCost} EGP");
            Console.WriteLine();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
