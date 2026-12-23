using System;

namespace C50_GSatTue_OOP05
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("No shipment to print.");
                return;
            }

            shipment.PrintShipment();
            Console.WriteLine($"{shipment.ShipmentTypeName} Printed Successfully.");
            Console.WriteLine();
        }
    }
}
