using System;
using System.Collections.Generic;
using System.Text;

namespace oop1
{
    public abstract partial class Shipment
    {
        private string _trackingStatus = "Pending";

        public string TrackingStatus
        {
            get => _trackingStatus;
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingStatus = value;
                }
            }
        }

        public virtual string GetTrackingStatus() => TrackingStatus;

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
