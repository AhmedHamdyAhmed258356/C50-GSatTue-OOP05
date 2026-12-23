using System;

namespace C50_GSatTue_OOP05
{
    public partial class Shipment
    {
        private string _trackingStatus = "In Transit";

        public string TrackingStatus
        {
            get { return _trackingStatus; }
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingStatus = value;
            }
        }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            if (_trackingStatus == newStatus)
                return;

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
