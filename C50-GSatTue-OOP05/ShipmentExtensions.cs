using System;

namespace C50_GSatTue_OOP05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return "No shipment to summarize.";

            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            return shipment.TrackingCode + " | " + shipmentType + " | " + shipment.Weight + " KG | " + shipment.TrackingStatus;
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            return shipment.TrackingStatus == "Delivered";
        }
    }
}
