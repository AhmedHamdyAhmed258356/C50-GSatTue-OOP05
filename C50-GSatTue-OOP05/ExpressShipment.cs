using System;

namespace C50_GSatTue_OOP05
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : this(trackingCode, description, weight, deliveryFee, 0, city, street, buildingNumber)
        {
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            ExtraFee = extraFee;
            TrackingStatus = "Out For Delivery";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentTypeName);
            Console.WriteLine();
            Console.WriteLine($"{"Tracking Code",-14}: {TrackingCode}");
            Console.WriteLine($"{"Extra Fee",-14}: {ExtraFee} EGP");
            Console.WriteLine($"{"Estimated Cost",-14}: {EstimatedCost} EGP");
            Console.WriteLine();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
