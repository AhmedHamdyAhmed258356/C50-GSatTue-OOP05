using System;

namespace C50_GSatTue_OOP05
{
    public class DeliveryCenter
    {
        private const int LineWidth = 42;

        private readonly Shipment?[] _shipments;

        public string CenterName { get; set; }

        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Unknown Center" : centerName;
            _shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    Shipment? shipment = _shipments[i];
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            bool isFirst = true;

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment != null)
                {
                    if (!isFirst)
                    {
                        Console.WriteLine(new string('-', LineWidth));
                        Console.WriteLine();
                    }

                    shipment.PrintShipment();
                    isFirst = false;
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine(new string('=', LineWidth));
            Console.WriteLine();
            Console.WriteLine("Tracking Status");
            Console.WriteLine();

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment != null)
                {
                    ITrackable trackable = (ITrackable)shipment;
                    Console.WriteLine(trackable.GetTrackingStatus());
                    Console.WriteLine();
                }
            }
        }
    }
}
