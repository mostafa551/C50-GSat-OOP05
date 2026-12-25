namespace Demo
{
    // 9. Partial Shipment Class
    internal abstract partial class Shipment
    {
        private string trackingStatus = "";

        // 10. Partial Method
        partial void OnTrackingStatusChanged(string newStatus);

        public string TrackingStatus
        {
            get { return trackingStatus; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingStatus = value;
            }
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        public virtual string GetTrackingStatus()
        {
            if (!string.IsNullOrWhiteSpace(TrackingStatus))
                return TrackingStatus;

            if (this is ExpressShipment)
                return $"Shipment {TrackingCode} is Out for Delivery.";

            if (this is InternationalShipment)
                return $"Shipment {TrackingCode} has been Delivered.";

            if (this is CompletedShipment)
                return $"Shipment {TrackingCode} has been Delivered.";

            return $"Shipment {TrackingCode} is Ready.";
        }
    }
}
