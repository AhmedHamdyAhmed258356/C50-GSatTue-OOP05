using System;

namespace C50_GSatTue_OOP05
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            string label = shipment.GetType().Name.Replace("Shipment", " Shipment");
            Console.WriteLine(label + " Insurance : " + shipment.CalculateInsurance().ToString("0.00") + " EGP");
        }
    }
}
