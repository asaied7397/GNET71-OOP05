namespace GNET71_OOP05;

class Program
{
    static void Main()
    {
        #region Question01
        // a) both has the copy of reference for the same object in the heap
        // b) no, because assignment between reference types doesn't create new object
        // c) copying a reference means there are two variables has a same reference "address" to same object in heap,
        // while copying an object means create new object with a copy of the data.
        #endregion

        #region Question02 
        // a) A Shallow Copy creates a new object, but its reference-type members still point to the same referenced 
        // objects as the original.
        // b) A Deep Copy creates a completely independent object, including new copies of its reference-type members.
        // c) In a Shallow Copy, reference-type members are shared between the original object and the copied object.
        // d) In a Deep Copy, reference-type members are duplicated, so the original and copied objects do not share 
        // any references.
        // e) Deep Copy is safer when you need to modify the copied object and its nested reference objects without 
        // affecting the original object.
        #endregion

        #region Question03
        // a) A static field belongs to the class itself and is shared by all objects, while an instance field belongs
        // to each individual object.
        // b) A static method belongs to the class and can be called without creating an object; it cannot directly 
        // access instance members.
        // c) A static constructor initializes static members and runs automatically once before the class is used for
        // the first time.
        // d) A static class contains only static members and cannot be instantiated.
        #endregion

        #region Question04
        // a) An Extension Method allows adding new method- like functionality to an existing type without modifying 
        // the original type.
        // b) The this keyword must be used in the first parameter of an extension method.
        // c) An extension method must be declared inside a static class.
        // d) No.An extension method cannot directly access private members of the class it extends.
        #endregion

        #region Question05
        // a) A Partial Class is a class whose definition is split across multiple files using the partial keyword.
        // b) A developer may split a class into multiple files to improve organization, maintainability, and 
        // separation of responsibilities.
        // c) A Partial Method is a method whose declaration and implementation can be placed in different parts of 
        // the same partial class.
        #endregion

        DeliveryUtilities.PrintSystemTitle();
        Console.WriteLine("Creating Shipments...");
        DeliveryUtilities.PrintSeparator();
        DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress expressAddress = new DeliveryAddress("Cairo", "Nasr City", 20);
        DeliveryAddress internationalAddress = new DeliveryAddress("Cairo", "Airport Road", 30);
        StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3, 80, standardAddress);
        Console.WriteLine("Standard Shipment Created");
        ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60, expressAddress, 30);
        Console.WriteLine("Express Shipment Created");
        InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8, 120, internationalAddress, "Germany", 100);
        Console.WriteLine("International Shipment Created");
        Console.WriteLine();
        Console.WriteLine($"Total Shipments Created : " + $"{Shipment.GetTotalShipmentsCreated()}");
        #region Assignment vs Copy
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Object Copying");
        DeliveryUtilities.PrintSeparator();
        Shipment assignedShipment = standardShipment;
        Console.WriteLine($"Original Shipment : " + $"{standardShipment.TrackingCode}");
        Console.WriteLine($"Assigned Shipment : " + $"{assignedShipment.TrackingCode}");
        Console.WriteLine();
        Console.WriteLine($"Same Object : " + $"{ReferenceEquals(standardShipment, assignedShipment)}");
        Shipment actualCopy = standardShipment.CopyShipment();
        Console.WriteLine($"Actual Copy Same Object : " + $"{ReferenceEquals(standardShipment, actualCopy)}");
        #endregion

        #region Shallow Copy
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("Shallow Copy");
        Console.WriteLine("------------------------------------------");
        Shipment shallowOriginal = new StandardShipment("SH004", "Shallow Test", 1, 50, new DeliveryAddress("Cairo", "Test Street", 1));
        Shipment shallowCopy = shallowOriginal.ShallowCopy();
        Console.WriteLine($"Original Shipment Address : " + $"{shallowOriginal.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : " + $"{shallowCopy.Destination.City}");
        Console.WriteLine("Changing copied shipment address...");
        shallowCopy.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address : " + $"{shallowOriginal.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : " + $"{shallowCopy.Destination.City}");
        Console.WriteLine();
        Console.WriteLine($"Same DeliveryAddress Object : " + $"{ReferenceEquals(shallowOriginal.Destination, shallowCopy.Destination)}");
        #endregion

        #region Deep Copy
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("Deep Copy");
        Console.WriteLine("------------------------------------------");
        Shipment deepOriginal = new StandardShipment("SH005", "Deep Test", 1, 50, new DeliveryAddress("Cairo", "Test Street", 1));
        Shipment deepCopy = deepOriginal.DeepCopy();
        Console.WriteLine($"Original Shipment Address : " + $"{deepOriginal.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : " + $"{deepCopy.Destination.City}");
        Console.WriteLine("Changing copied shipment address...");
        deepCopy.Destination.City = "Giza";
        Console.WriteLine($"Original Shipment Address : " + $"{deepOriginal.Destination.City}");
        Console.WriteLine($"Copied Shipment Address : " + $"{deepCopy.Destination.City}");
        Console.WriteLine();
        Console.WriteLine($"Same DeliveryAddress Object : " + $"{ReferenceEquals(deepOriginal.Destination, deepCopy.Destination)}");
        #endregion

        #region Assignment 04 Functionality
        Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
        DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo Center");
        deliveryCenter.Driver = driver;
        deliveryCenter.AddShipment(standardShipment);
        deliveryCenter.AddShipment(expressShipment);
        deliveryCenter.AddShipment(internationalShipment);
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Delivery Center Shipments");
        DeliveryUtilities.PrintSeparator();
        deliveryCenter.PrintAllShipments();
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Tracking Status");
        DeliveryUtilities.PrintSeparator();
        deliveryCenter.PrintTrackingStatuses();
        #endregion

        #region Extension Methods
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Extension Methods");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine(standardShipment.GetSummary());
        Console.WriteLine(expressShipment.GetSummary());
        Console.WriteLine(internationalShipment.GetSummary());
        Console.WriteLine();
        Console.WriteLine($"SH001 Is Delivered : " + $"{standardShipment.IsDelivered()}");
        Console.WriteLine($"SH003 Is Delivered : " + $"{internationalShipment.IsDelivered()}");
        #endregion

        #region Partial Method
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Partial Method");
        DeliveryUtilities.PrintSeparator();
        standardShipment.UpdateTrackingStatus("Out For Delivery");
        internationalShipment.UpdateTrackingStatus("Delivered");
        #endregion

        #region Interface Polymorphism
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Interface Polymorphism");
        DeliveryUtilities.PrintSeparator();
        ITrackable[] trackableShipments = { standardShipment, expressShipment, internationalShipment };
        foreach (ITrackable trackable in trackableShipments)
        {
            DeliveryReport.PrintShipment(trackable);
        }
        Console.WriteLine();
        IInsurable[] insurableShipments = { standardShipment, expressShipment, internationalShipment };
        foreach (IInsurable insurable in insurableShipments)
        {
            DeliveryReport.PrintInsurance(insurable);
        }
        #endregion

        #region Static Utilities
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Static Utilities");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Delivery Center");
        Console.WriteLine($"Total Shipments Created : " + $"{Shipment.GetTotalShipmentsCreated()}");
        #endregion

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Assignment Completed");
        DeliveryUtilities.PrintSeparator();
    }
}

