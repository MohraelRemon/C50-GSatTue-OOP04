using System;
using oop1;

namespace oop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 - Theoretical Questions (OOP1 / Assignment 02)
            // Q1.A: Because DeliveryAddress is a struct (a value type), copying it into another variable creates a separate copy of its data.
            // Modifying the copy does not affect the original variable; the original keeps its own values.
            //
            // Q1.B: Because Customer is a class (a reference type), copying it into another variable copies the reference pointing to
            // the same object on the heap rather than creating a separate copy of the object. Modifying the object through one
            // variable is visible through the other variable as well.
            //
            // Q2.a: Exposed internal state (public fields) allows external code to read and overwrite internal data freely without
            // control or hiding implementation details.
            //
            // Q2.b: Controlled access and information hiding: keep backing fields private (_description, _weight, _deliveryFee),
            // expose controlled public properties with validation in one place, and allow cleaner extensibility.
            #endregion

            #region Part 01 - Theoretical Questions (OOP2)
            // ==================== Question 1 ====================
            // a) What is the difference between a class and a struct?
            // - A class is a reference type stored on the heap (with a reference on the stack), supports inheritance and polymorphism,
            //   can have parameterless constructors and finalizers, and defaults to null.
            // - A struct is a value type stored inline (typically on the stack or inside a containing object), does not support
            //   inheritance (except implementing interfaces), and is copied by value on assignment or method call.
            //
            // b) Why are classes more suitable than structs for large applications?
            // - Passing large structs by value copies all their fields, which hurts performance and memory.
            // - Classes pass only a reference, support inheritance hierarchies and polymorphism cleanly, and model complex entities better.
            //
            // ==================== Question 2 ====================
            // a) Parent class: Shipment (the base class).
            // b) Child class: ExpressShipment (the derived class).
            // c) Inherited members: TrackingCode (plus inherited System.Object members like ToString(), Equals(), etc.).
            // d) Why inheritance is better than duplicating code: promotes reusability, avoids duplicate logic, centralizes maintenance,
            //    and enables polymorphism.
            #endregion

            #region Part 01 - Theoretical Questions (OOP3)
            // Q1 Overloading, Overriding, and Binding
            // a) Overloading happens within the same class/hierarchy with different signatures (compile-time / static binding).
            //    Overriding replaces a virtual/abstract member in a derived class with the same signature (runtime / dynamic binding).
            // b) Static binding resolves calls at compile time from the declared type; dynamic binding resolves overridden calls
            //    at runtime from the actual object type.
            //
            // Q2 Sealed Classes and Methods
            // a) 'sealed' on a class prevents any other class from inheriting from it.
            // b) A sealed class blocks all inheritance; a sealed override method stops further overriding in subclasses.
            // c) No, marking an override method as sealed closes the override chain and causes a compile-time error if overridden again.
            #endregion

            #region Part 01 - Theoretical Questions (Assignment 04)
            // Q1 Abstraction
            // a) Hiding complex implementation details and exposing only essential features and behavior.
            // b) Reduces coupling, improves maintainability, and lets callers extend types (e.g., new shipment types) safely.
            //
            // Q2 Abstract Classes vs. Interfaces
            // a) Abstract classes can contain fields, constructors, and partial code; interfaces define contracts of capabilities.
            // b) Choose an interface when unrelated classes share a contract or when a class needs multiple capabilities.
            // c) No, C# does not support multiple abstract class inheritance; yes, a class can implement multiple interfaces.
            #endregion

            #region Assignment 04 - Smart Delivery Management System Checklist (a - i)
            DeliveryCenter center = new DeliveryCenter("Delivery Center");

            DeliveryAddress addr1 = new DeliveryAddress("Mansoura", "Gomhoria", 10);
            DeliveryAddress addr2 = new DeliveryAddress("Cairo", "Nasr City", 5);
            DeliveryAddress addr3 = new DeliveryAddress("Alex", "Stanley", 20);

            // a, b, c. Create shipments (values aligned with expected output)
            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 2m, 75m, addr1);
            ExpressShipment s2 = new ExpressShipment("SH002", "Phone", 1m, 55m, addr2, 30m);
            InternationalShipment s3 = new InternationalShipment("SH003", "Camera", 2m, 60m, addr3, "Germany", 150m);

            // d. Add all shipments to DeliveryCenter
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            // e. Print all shipment details
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("========================================");
            center.PrintAllShipments();

            // f. Print tracking status of every shipment
            center.PrintTrackingStatuses();

            // g. Print insurance cost of every shipment
            Console.WriteLine("\nInsurance");
            Console.WriteLine($"Standard Shipment Insurance     : {s1.CalculateInsurance():0.00} EGP");
            Console.WriteLine($"Express Shipment Insurance      : {s2.CalculateInsurance():0.00} EGP");
            Console.WriteLine($"International Shipment Insurance: {s3.CalculateInsurance():0.00} EGP");

            // h. ITrackable[] array polymorphism
            Console.WriteLine("\n--- ITrackable[] ---");
            ITrackable[] trackables = { s1, s2, s3 };
            foreach (ITrackable t in trackables)
            {
                DeliveryReport.PrintShipment(t);
            }

            // i. IInsurable[] array polymorphism
            Console.WriteLine("\n--- IInsurable[] ---");
            IInsurable[] insurables = { s1, s2, s3 };
            foreach (IInsurable ins in insurables)
            {
                DeliveryReport.PrintInsurance(ins);
            }

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
            #endregion

            #region Assignment 03 - Extensions Checklist (a - l)
            Console.WriteLine("\n================ Assignment 03 Checklist Demo ================");

            // a. Create a Driver.
            Driver driver = new Driver(101, "Karim Hassan", "01098765432");

            // b. Create a DeliveryCenter.
            DeliveryCenter oop3Center = new DeliveryCenter("Mansoura Hub");

            // c. Assign the Driver to the DeliveryCenter.
            oop3Center.Driver = driver;
            Console.WriteLine($"Assigned {oop3Center.Driver} to {oop3Center.CenterName}");

            DeliveryAddress addrStandard = new DeliveryAddress("Mansoura", "Mashaya", 12);
            DeliveryAddress addrExpress = new DeliveryAddress("Cairo", "Tahrir", 8);
            DeliveryAddress addrInternational = new DeliveryAddress("Riyadh", "King Fahd Rd", 24);

            // d. Create one StandardShipment.
            StandardShipment stdDemo = new StandardShipment("STD-201", "Books Box", 2m, 50m, addrStandard);

            // e. Create one ExpressShipment.
            ExpressShipment expDemo = new ExpressShipment("EXP-202", "Smartwatch", 1m, 70m, addrExpress, 35m);

            // f. Create one InternationalShipment.
            InternationalShipment intlDemo = new InternationalShipment("INT-203", "Camera Lens", 1.5m, 100m, addrInternational, "Saudi Arabia", 140m);

            // g. Add all shipments to the DeliveryCenter.
            oop3Center.AddShipment(stdDemo);
            oop3Center.AddShipment(expDemo);
            oop3Center.AddShipment(intlDemo);

            // h. Print all shipments using PrintAllShipments().
            Console.WriteLine("\n--- h. PrintAllShipments() ---");
            oop3Center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Console.WriteLine("--- i. DeliveryHelper.PrintShipmentDetails() ---");
            DeliveryHelper.PrintShipmentDetails(stdDemo);
            Console.WriteLine("------------------------------");
            DeliveryHelper.PrintShipmentDetails(expDemo);
            Console.WriteLine("------------------------------");
            DeliveryHelper.PrintShipmentDetails(intlDemo);
            Console.WriteLine("------------------------------");

            // j. Demonstrate both versions of UpdateWeight().
            Console.WriteLine("--- j. UpdateWeight() Overloads ---");
            stdDemo.UpdateWeight(4m);
            Console.WriteLine($"Standard updated weight (single arg): {stdDemo.Weight}");

            expDemo.UpdateWeight(3m, 0.75m);
            Console.WriteLine($"Express updated weight (with packingWeight): {expDemo.Weight}");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            Console.WriteLine("\n--- k. Mixed Shipment[] Loop ---");
            PriorityInternationalShipment priorityIntlDemo = new PriorityInternationalShipment(
                "PRI-204", "Medical Sensor", 2m, 120m, addrInternational, "UAE", 180m);

            Shipment[] mixedShipments = { stdDemo, expDemo, intlDemo, priorityIntlDemo };
            foreach (Shipment item in mixedShipments)
            {
                item.PrintShipment();
                Console.WriteLine("------------------------------");
            }

            // l. Demonstrate the sealed class and sealed method.
            Console.WriteLine("--- l. Sealed Class & Sealed Method ---");
            CompletedShipment completedDemo = new CompletedShipment(
                "CMP-205", "Signed Contract", 0.5m, 40m, addrStandard);
            completedDemo.PrintShipment();

            // Calling sealed override method in PriorityInternationalShipment:
            priorityIntlDemo.GenerateCustomsReport();
            #endregion
        }
    }
}

