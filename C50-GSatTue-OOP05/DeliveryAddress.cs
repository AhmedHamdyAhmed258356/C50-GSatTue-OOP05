using System;

namespace C50_GSatTue_OOP05
{
    public class DeliveryAddress
    {
        private string _city;
        private string _street;
        private int _buildingNumber;

        public string City
        {
            get { return _city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _city = value;
            }
        }

        public string Street
        {
            get { return _street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _street = value;
            }
        }

        public int BuildingNumber
        {
            get { return _buildingNumber; }
            set
            {
                if (value > 0)
                    _buildingNumber = value;
            }
        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            _city = string.IsNullOrWhiteSpace(city) ? "Unknown" : city;
            _street = string.IsNullOrWhiteSpace(street) ? "Unknown" : street;
            _buildingNumber = buildingNumber > 0 ? buildingNumber : 1;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
