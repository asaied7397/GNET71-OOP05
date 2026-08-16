namespace GNET71_OOP05
{
    internal abstract partial class Shipment
    {
        public string TrackingStatus { get; private set; }

        public string GetTrackingStatus()
        {
            if (TrackingStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase))
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }
            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}