using System;

namespace C50_GSatTue_OOP05
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, city, street, buildingNumber)
        {
        }

        public sealed override string GenerateCustomsReport()
        {
            return $"PRIORITY | {base.GenerateCustomsReport()} | Handling: Same Day";
        }
    }
}
