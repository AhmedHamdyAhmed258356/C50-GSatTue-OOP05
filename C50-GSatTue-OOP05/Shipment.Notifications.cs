using System;

namespace C50_GSatTue_OOP05
{
    public partial class Shipment
    {
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine("Tracking status changed to: " + newStatus);
        }
    }
}
