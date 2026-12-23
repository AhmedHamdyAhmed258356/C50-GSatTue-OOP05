#region Part 01 - Theoretical Questions

// Q1 Object Copying
//   (a) When one object variable is assigned to another object variable, only the reference is
//       copied. Both variables then point to the same object in memory, so a change made through
//       one variable is seen through the other.
//   (b) No. Assignment does not create a new object, it creates a second reference to the object
//       that already exists. The heap holds one object and the two variables share it.
//   (c) Copying a reference means a second variable points to the same object. Copying an object
//       means a new object is created with the same values, so the original and the copy can be
//       changed independently.

// Q2 Shallow Copy vs Deep Copy
//   (a) A Shallow Copy creates a new object and copies the value of every field into it. If a
//       field is a reference type, only the reference is copied, so the copy and the original
//       point to the same inner object.
//   (b) A Deep Copy creates a new object and also creates new copies of every reference-type
//       member inside it, so nothing is shared with the original.
//   (c) In a Shallow Copy the reference-type members are shared. The copied shipment points to
//       the same DeliveryAddress object, so changing the address through the copy changes the
//       original too.
//   (d) In a Deep Copy the reference-type members are new objects. Changing the address through
//       the copy leaves the original address unchanged.
//   (e) Deep Copy is safer when the inner object must not change behind the original, for
//       example when a shipment is kept as a history record while the active shipment keeps
//       moving to a new address, or when the copy is sent to another part of the system.

// Q3 Static Members
//   (a) A static field belongs to the class itself, not to an object: there is one copy shared by
//       every object of that class. An instance field belongs to each object, so every object has
//       its own copy. TotalShipmentsCreated is static because the count is shared by all shipments.
//   (b) A static method is called on the class and not on an object, so it has no "this" and it
//       cannot access instance members directly. It can only use static members, or instance
//       members of an object that is passed to it as a parameter.
//   (c) A static constructor initializes static members. It has no access modifier, no parameters
//       and no overloads, and it is executed once, automatically, before the first access to any
//       member of the class (before the first object is created or the first static member is used).
//   (d) A static class is a class that cannot be instantiated and can contain only static members.
//       No object can be created from it, and it cannot be inherited.

// Q4 Extension Methods
//   (a) An Extension Method is a static method that is called as if it were an instance method of
//       another type, so it adds behaviour to a type without changing that type or inheriting from it.
//   (b) The first parameter must use the "this" keyword, followed by the type it extends, for
//       example GetSummary(this Shipment shipment).
//   (c) An extension method must be declared in a static class, and the class must be in a
//       namespace that is visible where the method is used.
//   (d) No. An extension method is outside the class it extends, so it can only use the public
//       members of that class. It cannot access private or protected members.

// Q5 Partial Classes and Partial Methods
//   (a) A Partial Class is one class whose code is split across more than one file, using the
//       "partial" keyword. The compiler joins the files into a single class.
//   (b) A developer splits a class to keep a large class readable, to separate responsibilities
//       (Shipment.cs for the main members, Shipment.Tracking.cs for the tracking members), to let
//       more than one developer work on the same class, or to keep generated code apart from
//       hand-written code.
//   (c) A Partial Method is a method declared inside a partial class in one part and implemented
//       in another part. The declaration has the "partial" keyword, returns void, has no access
//       modifier and can have parameters.
//   (d) If a declared partial method has no implementation, the compiler removes the declaration
//       and every call to it. The program still compiles and runs normally, and nothing is executed.

#endregion

using System;

namespace C50_GSatTue_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();

            // Creating the first shipment is the first access to the Shipment class, so the static
            // constructor runs here, before any shipment object exists.
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, "Cairo", "Tahrir Street", 12);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, "Giza", "Pyramids Street", 5);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100, "Alexandria", "Corniche Street", 8);
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");
            Console.WriteLine();
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;
            Console.WriteLine("Original Shipment : " + shipment1.TrackingCode);
            Console.WriteLine("Assigned Shipment : " + shipment2.TrackingCode);
            Console.WriteLine();
            Console.WriteLine("Same Object : " + ReferenceEquals(shipment1, shipment2));
            Console.WriteLine();
            Shipment copiedShipment = standard.CopyShipment();
            Console.WriteLine("Copied Shipment : " + copiedShipment.TrackingCode);
            Console.WriteLine("Same Object : " + ReferenceEquals(standard, copiedShipment));
            Console.WriteLine();
            Console.WriteLine(new string('-', 42));
            Console.WriteLine("Shallow Copy");
            Console.WriteLine(new string('-', 42));
            Console.WriteLine();
            Shipment shallowOriginal = new StandardShipment("SH004", "Printer", 5, 70, "Cairo", "Tahrir Street", 12);
            Shipment shallowCopy = shallowOriginal.ShallowCopy();
            Console.WriteLine("Original Shipment Address : " + shallowOriginal.Destination.City);
            Console.WriteLine("Copied Shipment Address    : " + shallowCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine("Original Shipment Address : " + shallowOriginal.Destination.City);
            Console.WriteLine("Copied Shipment Address    : " + shallowCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Same Shipment Object : " + ReferenceEquals(shallowOriginal, shallowCopy));
            Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(shallowOriginal.Destination, shallowCopy.Destination));
            Console.WriteLine();
            Console.WriteLine(new string('-', 42));
            Console.WriteLine("Deep Copy");
            Console.WriteLine(new string('-', 42));
            Console.WriteLine();
            Shipment deepOriginal = new ExpressShipment("SH005", "Monitor", 4, 90, "Cairo", "Corniche Street", 7);
            Shipment deepCopy = deepOriginal.DeepCopy();
            Console.WriteLine("Original Shipment Address : " + deepOriginal.Destination.City);
            Console.WriteLine("Copied Shipment Address    : " + deepCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            deepCopy.Destination.City = "Giza";
            Console.WriteLine("Original Shipment Address : " + deepOriginal.Destination.City);
            Console.WriteLine("Copied Shipment Address    : " + deepCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(deepOriginal.Destination, deepCopy.Destination));
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine("Is " + standard.TrackingCode + " Delivered? : " + standard.IsDelivered());
            Console.WriteLine("Is " + express.TrackingCode + " Delivered? : " + express.IsDelivered());
            Console.WriteLine("Is " + international.TrackingCode + " Delivered? : " + international.IsDelivered());
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Class and Partial Method");
            DeliveryUtilities.PrintSeparator();
           Console.WriteLine();
           Console.WriteLine("Shipment.cs, Shipment.Tracking.cs and Shipment.Notifications.cs are one class : " + typeof(Shipment).Name);
            Console.WriteLine();
            Console.WriteLine("Updating the tracking status of " + standard.TrackingCode + "...");
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine("Current Tracking Status : " + standard.GetTrackingStatus());
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment 04 Functionality");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            DeliveryCenter center = new DeliveryCenter("Smart Delivery Center");
            Driver driver = new Driver("DR001", "Ahmed Mohamed", "01012345678");
            center.Driver = driver;
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            Console.WriteLine("Driver : " + driver.GetDriverInfo());
            Console.WriteLine();
            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            DeliveryReport report = new DeliveryReport();
            Console.WriteLine("Insurance");
            Console.WriteLine();
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);
            Console.WriteLine();
            ITrackable[] trackables = new ITrackable[3];
            trackables[0] = standard;
            trackables[1] = express;
            trackables[2] = international;
            for (int i = 0; i < trackables.Length; i++)
            {
                Console.Write("ITrackable[" + i + "] -> ");
                report.PrintShipment(trackables[i]);
            }
            Console.WriteLine();
            IInsurable[] insurables = new IInsurable[3];
            insurables[0] = standard;
            insurables[1] = express;
            insurables[2] = international;
            for (int i = 0; i < insurables.Length; i++)
            {
                Console.WriteLine("IInsurable[" + i + "] -> " + insurables[i].CalculateInsurance().ToString("0.00") + " EGP");
            }
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("All functionality from Assignment 04 still works.");
        }
    }
}
