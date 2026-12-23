using System;

namespace C50_GSatTue_OOP05
{
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        private string _completionDate;

        public string CompletionDate
        {
            get { return _completionDate; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _completionDate = value;
            }
        }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string completionDate, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            _completionDate = string.IsNullOrWhiteSpace(completionDate) ? "Unknown" : completionDate;
            TrackingStatus = "Delivered";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            Console.WriteLine($"{"Tracking Code",-15}: {TrackingCode}");
            Console.WriteLine($"{"Status",-15}: Completed");
            Console.WriteLine($"{"Completion Date",-15}: {CompletionDate}");
            Console.WriteLine($"{"Estimated Cost",-15}: {EstimatedCost} EGP");
            Console.WriteLine();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
