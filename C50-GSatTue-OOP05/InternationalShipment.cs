using System;

namespace C50_GSatTue_OOP05
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            _destinationCountry = string.IsNullOrWhiteSpace(destinationCountry) ? "Unknown" : destinationCountry;
            _customsFee = customsFee >= 0 ? customsFee : 0;
            TrackingStatus = "Delivered";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public virtual string GenerateCustomsReport()
        {
            return $"Customs Report | {TrackingCode} | {DestinationCountry} | Customs Fee: {CustomsFee} EGP | Estimated Cost: {EstimatedCost} EGP";
        }

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            Console.WriteLine($"{"Tracking Code",-21}: {TrackingCode}");
            Console.WriteLine($"{"Destination Country",-21}: {DestinationCountry}");
            Console.WriteLine($"{"Estimated Cost",-21}: {EstimatedCost} EGP");
            Console.WriteLine();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
