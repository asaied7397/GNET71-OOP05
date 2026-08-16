namespace GNET71_OOP05
{
    internal class DeliveryAddress
    {
        public string City { get; set; }

        public string Street { get; set; }

        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }

        public DeliveryAddress DeepCopy()
        {
            return new DeliveryAddress(City, Street, BuildingNumber);
        }
    }
}