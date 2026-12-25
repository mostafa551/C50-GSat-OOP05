namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //======Part 01 — Theoretical Questions=========

            //====Q1 Object Copying====
            // 
            //a) both variables refer to the same object in memory. (ref type)
            //   
            //
            //b) No. It copies the reference not the object value itself.
            //   
            //
            //c) Copying a reference: Two variables point to the same object so changes in one variable affect the other.
            //   Copying an object: A new independent object is created with the same data.
            //
            //====Q2 Shallow Copy vs Deep Copy========
            //
            //a) Creates a new object but copies the references of its nested reference-type members.
            //   
            //
            //b) Creates a new object and independent copies of its nested objects.
            //   
            //
            //c) The original and copied objects share the same nested objects and with any changes a nested object affects both.
            //   
            //d) The original and copied objects have separate nested objects. Changing one does not affect the other.
            //
            //
            //e) for example: When copying a Customer object containing an Address object and you want to modify the copied customer's
            //   address without affecting the original customer's address.
            //
            //
            //====Q3 Static Members========
            //
            //a) Static field: One shared variable belongs to the class itself.
            //   Instance field: Each object has its own separate variable.
            //
            //b) static method belongs to the class, not an object. no, it canot directly access instance members without an object reference.
            //
            //c) static constructor initializes static members. It executes automatically once before the class is first used or instantiated.
            //
            //d) static class contains only static members so it cannot be instantiated or inherited.
            //
            //====Q4 Extension Methods============
            //
            //a) static method allows us to add functionality to an existing type without modifying its source code.
            //
            //b) this keyword.
            //
            //c) inside a static class.
            //
            //d) No, It can only access members accessible from its declaration like public members.
            //
            //====Q5 Partial Classes and Partial Methods========
            //
            //a) A class whose definition is split across multiple declarations or files using the partial keyword And compiler combines them into a single class.
            //
            //b) To organize large classes and  separate responsibilities, allow others to work at same time.
            //
            //c) method declared in one part of a partial class and implemented in another part.
            //
            //d) The compiler removes its declaration and calls and its use become optional.
            //
            //================================================
            //================================================
            //======Part 02 — Practical Questions=============


            // 7. Static Class
            DeliveryUtilities.PrintSystemTitle();

            // 6. Static Method
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("STATIC METHOD");
            Console.WriteLine(
                $"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            //==Validations=====================

            int ReadPositiveInt(string prompt)
            {
                int value;
                bool isValid;

                do
                {
                    Console.Write(prompt);
                    isValid =
                        int.TryParse(Console.ReadLine(), out value) &&
                        value > 0;

                    if (!isValid)
                        Console.WriteLine("Enter a whole number greater than 0.");
                }
                while (!isValid);

                return value;
            }

            decimal ReadPositiveDecimal(string prompt)
            {
                decimal value;
                bool isValid;

                do
                {
                    Console.Write(prompt);
                    isValid =
                        decimal.TryParse(Console.ReadLine(), out value) &&
                        value > 0;

                    if (!isValid)
                        Console.WriteLine("Enter a number greater than 0.");
                }
                while (!isValid);

                return value;
            }

            decimal ReadNonNegativeDecimal(string prompt)
            {
                decimal value;
                bool isValid;

                do
                {
                    Console.Write(prompt);
                    isValid =
                        decimal.TryParse(Console.ReadLine(), out value) &&
                        value >= 0;

                    if (!isValid)
                        Console.WriteLine("Enter a number that is 0 or greater.");
                }
                while (!isValid);

                return value;
            }

            // ==================================
            int driverId = ReadPositiveInt("Enter Driver ID: ");

            Console.Write("Enter Driver Full Name: ");
            string driverName = Console.ReadLine() ?? "";

            Console.Write("Enter Driver Phone Number: ");
            string driverPhoneNumber = Console.ReadLine() ?? "";

            Driver driver = new Driver(driverId, driverName, driverPhoneNumber);


            // 1. Create Delivery Center and assign its independently created driver
            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;




            (string, string, decimal, decimal, DeliveryAddress)
                ReadCommonData()
            {
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                decimal weight = ReadPositiveDecimal("Weight: ");

                decimal deliveryFee =
                    ReadPositiveDecimal("Delivery Fee: ");

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                int buildingNumber =
                    ReadPositiveInt("Building Number: ");

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                return (
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );
            }


            // 2. Standard Shipment

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("STANDARD SHIPMENT");

            var standardData = ReadCommonData();

            StandardShipment standard = new StandardShipment(
                standardData.Item1,
                standardData.Item2,
                standardData.Item3,
                standardData.Item4,
                standardData.Item5
            );


            // 3. Express Shipment

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("EXPRESS SHIPMENT");

            var expressData = ReadCommonData();

            decimal extraFee =
                ReadNonNegativeDecimal("Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                expressData.Item1,
                expressData.Item2,
                expressData.Item3,
                expressData.Item4,
                expressData.Item5,
                extraFee
            );


            // 4. International Shipment

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("INTERNATIONAL SHIPMENT");

            var internationalData = ReadCommonData();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            decimal customsFee =
                ReadNonNegativeDecimal("Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    internationalData.Item1,
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );

            standard.UpdateWeight(standard.Weight + 1m);
            express.UpdateWeight(express.Weight, 0.5m);

            // 1. Object Copying
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("OBJECT COPYING");
            Shipment shipment2 = standard;
            Console.WriteLine(
                $"Assignment reference equals original: {ReferenceEquals(standard, shipment2)}");

            Shipment copiedShipment = standard.CopyShipment();
            Console.WriteLine(
                $"Copied shipment is a different object: {!ReferenceEquals(standard, copiedShipment)}");

            // 2. Shallow Copy
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("SHALLOW COPY");
            Shipment shipment3 = standard.ShallowCopy();
            Console.WriteLine(
                $"Shallow copy is a different object: {!ReferenceEquals(standard, shipment3)}");
            Console.WriteLine(
                $"Destination is the same object: {ReferenceEquals(standard.Destination, shipment3.Destination)}");

            shipment3.Destination.City = "Shallow-Copy City";
            Console.WriteLine($"Original shipment address: {standard.Destination.GetFullAddress()}");
            Console.WriteLine($"Shallow-copied shipment address: {shipment3.Destination.GetFullAddress()}");

            // 3. Deep Copy
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("DEEP COPY");
            standard.Destination.City = "Cairo";
            Shipment deepCopiedShipment = standard.DeepCopy();

            Console.WriteLine("Demonstration          Original  Copied");
            Console.WriteLine(
                $"Before change          {standard.Destination.City}       {deepCopiedShipment.Destination.City}");
            Console.WriteLine(
                $"Same address object before? {ReferenceEquals(standard.Destination, deepCopiedShipment.Destination)}");

            deepCopiedShipment.Destination.City = "Giza";
            Console.WriteLine(
                $"After change           {standard.Destination.City}       {deepCopiedShipment.Destination.City}");
            Console.WriteLine(
                $"Same address object after? {ReferenceEquals(standard.Destination, deepCopiedShipment.Destination)}");

            // 10. Partial Method
            standard.UpdateTrackingStatus("Out For Delivery");

            // 4. Static Field
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("STATIC FIELD");
            Console.WriteLine(
                $"Total shipment objects created: {Shipment.TotalShipmentsCreated}");

            // 5. Static Constructor
            CompletedShipment completed = new CompletedShipment(
                "COMP-001",
                "Completed shipment",
                1m,
                50m,
                standardData.Item5
            );

            PriorityInternationalShipment priorityInternational =
                new PriorityInternationalShipment(
                    internationalData.Item1 + "-PRIORITY",
                    internationalData.Item2,
                    internationalData.Item3,
                    internationalData.Item4,
                    internationalData.Item5,
                    country,
                    customsFee
                );


            // 5. Add Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 6. Print All Shipments
            center.PrintAllShipments();

            // Print statuses for every shipment currently stored in the center.
            center.PrintTrackingStatuses();

            // Report the insurance cost for each concrete shipment.
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("INSURANCE COSTS");
            Console.Write("Standard Shipment Insurance: ");
            DeliveryReport.PrintInsurance(standard);
            Console.Write("Express Shipment Insurance: ");
            DeliveryReport.PrintInsurance(express);
            Console.Write("International Shipment Insurance: ");
            DeliveryReport.PrintInsurance(international);

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Shipment[] mixedShipments =
            {
                standard,
                express,
                international,
                completed,
                priorityInternational
            };

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("MIXED SHIPMENT ARRAY");
            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
            }

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("TRACKING STATUS");
            foreach (ITrackable shipment in trackableShipments)
            {
                DeliveryReport.PrintShipment(shipment);
            }

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("INSURANCE");
            foreach (IInsurable shipment in insurableShipments)
            {
                string shipmentType =
                    shipment.GetType().Name.Replace("Shipment", " Shipment");
                Console.Write($"{shipmentType} Insurance: ");
                DeliveryReport.PrintInsurance(shipment);
            }

            // 8. Extension Methods
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("SHIPMENT EXTENSIONS");
            foreach (Shipment shipment in mixedShipments)
            {
                Console.WriteLine(shipment.GetSummary());
                Console.WriteLine($"Is Delivered: {shipment.IsDelivered()}");
            }

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("PRIORITY CUSTOMS REPORT");
            priorityInternational.GenerateCustomsReport();


            // 7. Search Using String Indexer
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 8. Remove Shipment
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully!");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 9. Print Remaining Shipments
            center.PrintAllShipments();

        }
    }
}
