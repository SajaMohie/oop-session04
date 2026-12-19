namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region

            /*
              Q1. Abstraction

                a)What is Abstraction in OOP?
                    Abstraction is an OOP concept that hides unnecessary implementation 
                     details and shows only the essential features of an object.

                b)Why is abstraction considered one of the four pillars of OOP?
                    Because it reduces complexity, hides implementation details, 
                     and makes code easier to maintain and extend.
             */

            #endregion

            #region
            /*
             Q2. Abstract Classes vs. Interfaces

                a) What is the difference between an Abstract Class and an Interface?
                    An Abstract Class can contain fields, constructors, properties, 
                    and methods with or without implementation. A class can inherit from only one class.

                    An Interface defines a contract that a class must implement. 
                    A class can implement multiple interfaces.

                b) When would you choose an Interface instead of an Abstract Class?
                    When different and unrelated classes need to share 
                    the same behavior or contract without sharing a common base class.

                c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
                    A class cannot inherit from multiple abstract classes in C#.
                    A class can implement multiple interfaces.
             */
            #endregion

            #region

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);


            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                default);


            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                default,
                30);


            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                default,
                "Germany",
                100);


            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            Driver driver = new Driver(
                1,
                "Ahmed Ali",
                "012345678900");

            center.Driver = driver;


            // Print All Shipment Details
            center.PrintAllShipments();


            // Print Tracking Status
            center.PrintTrackingStatuses();
            Console.WriteLine("\n-------------------------------------------\n");

            // Print Insurance
            Console.WriteLine("Insurance");

            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            Console.WriteLine("\n-------------------------------------------\n");


            // Interface Polymorphism - ITrackable[]
            Console.WriteLine("Printing Using ITrackable[]...");

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international

            };

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
            Console.WriteLine("\n-------------------------------------------\n");
            Console.WriteLine("Printing Using IInsurable[]...");

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"{shipment.GetType().Name} Insurance : {shipment.CalculateInsurance():F2} EGP");
            }

            Console.WriteLine("\n-------------------------------------------\n");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            #endregion


        }


    }
}
