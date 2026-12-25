namespace Demo
{
    // 8. Extension Methods
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType()
                .Name
                .Replace("Shipment", "");

            string status = shipment.GetTrackingStatus()
                .Replace("Shipment ", "")
                .Replace(shipment.TrackingCode, "")
                .Replace("is ", "")
                .Replace("has been ", "")
                .Trim()
                .TrimEnd('.');

            return $"{shipment.TrackingCode} | {shipmentType} | " +
                $"{shipment.Weight:0.###} KG | {status}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            string status = shipment.GetTrackingStatus();

            return status.Contains("Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}
