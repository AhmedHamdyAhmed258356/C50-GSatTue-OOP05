using System;

namespace C50_GSatTue_OOP05
{
    public class Driver
    {
        private string _driverId;
        private string _fullName;
        private string _phoneNumber;

        public string DriverId
        {
            get { return _driverId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _driverId = value;
            }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _fullName = value;
            }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _phoneNumber = value;
            }
        }

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            _driverId = string.IsNullOrWhiteSpace(driverId) ? "UNKNOWN" : driverId;
            _fullName = string.IsNullOrWhiteSpace(fullName) ? "Unknown" : fullName;
            _phoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? "Unknown" : phoneNumber;
        }

        public string GetDriverInfo()
        {
            return $"{DriverId} | {FullName} | {PhoneNumber}";
        }
    }
}
