using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP05
{
    public partial class Shipment
    {
        partial void OnTrackingStatusChanged(string newStatus);

        public string TrackingStatus { get; set; } = "In Transit";

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }
    }


}
