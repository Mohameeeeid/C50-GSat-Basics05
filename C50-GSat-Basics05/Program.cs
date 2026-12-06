
using System;

namespace SmartDeliveryManagementSystem
{
    // ==========================================
    // OOP 02 - Smart Delivery Management System
    // Part 01: Theoretical Questions
    // ==========================================


    // Question 1 (a):
    // What is the difference between a class and a struct?

    // A class is a reference type, while a struct is a value type.
    // When a class variable is copied, both variables reference
    // the same object.
    // When a struct variable is copied, a separate copy is created.
    // Classes support inheritance, while structs do not support
    // inheritance from other classes or structs.


    // Question 1 (b):
    // Why are classes more suitable than structs
    // for large applications?

    // Classes support inheritance and polymorphism.
    // They allow code reuse and make large applications
    // easier to maintain and extend.
    // Copying class references also avoids copying
    // all the data of large objects.


    // Question 2 (a):
    // Which class is the parent class?

    // Shipment is the parent class.


    // Question 2 (b):
    // Which class is the child class?

    // ExpressShipment is the child class.


    // Question 2 (c):
    // What members are inherited by ExpressShipment?

    // ExpressShipment inherits the public TrackingCode
    // property from the Shipment class.


    // Question 2 (d):
    // Why is inheritance better than duplicating
    // the same code in multiple classes?

    // Inheritance reduces code duplication and allows code reuse.
    // It makes the application easier to maintain because
    // common code is written in the parent class only once.


    // ==========================================
    // Part 02: Practical
    // ==========================================


    // DeliveryAddress remains a struct
    // from Assignment 01.

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street,
                               int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }


    // ==========================================
    // Question 1: Shipment Class
    // ==========================================

    public class Shipment
    {
        // Private Fields

        private string trackingCode;
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;


        // TrackingCode Property (Read Only)

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
        }


        // Description Property

        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }


        // Weight Property

        public decimal Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }


        // DeliveryFee Property

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }


        // Destination Property

        public DeliveryAddress Destination { get; set; }


        // EstimatedCost Calculated Property

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }


        // Constructor Overloading

        // First Constructor

        public Shipment(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            else
            {
                this.trackingCode = "Unknown";
            }

            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;

            Destination = new DeliveryAddress(
                "Unknown", "Unknown", 0);
        }


        // Second Constructor

        public Shipment(string trackingCode,
                        string description,
                        decimal weight,
                        decimal deliveryFee,
                        DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        // UpdateDeliveryFee Method

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }


        // PrintShipment Method

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");

            Console.WriteLine(
                $"Destination: {Destination.GetFullAddress()}");

            Console.WriteLine(
                $"Estimated Cost: {EstimatedCost} EGP");
        }
    }


    // ==========================================
    // Question 2: Create Three Shipment Types
    // ==========================================


    // Question 2 (a): StandardShipment

    public class StandardShipment : Shipment
    {
        // Constructor Chaining

        public StandardShipment(string trackingCode,
                                string description,
                                decimal weight,
                                decimal deliveryFee,
                                DeliveryAddress destination)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
        }


        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");

            base.PrintShipment();
        }
    }


    // ==========================================
    // Question 2 (b): ExpressShipment
    // ==========================================

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;


        // ExtraFee Property

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }

            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }


        // Constructor Chaining

        public ExpressShipment(string trackingCode,
                               string description,
                               decimal weight,
                               decimal deliveryFee,
                               DeliveryAddress destination,
                               decimal extraFee)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }


        // Override EstimatedCost

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }


        // Override PrintShipment

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");

            base.PrintShipment();

            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }


    // ==========================================
    // Question 2 (c): InternationalShipment
    // ==========================================

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;


        // DestinationCountry Property

        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }


        // CustomsFee Property

        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }

            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }


        // Constructor Chaining

        public InternationalShipment(string trackingCode,
                                     string description,
                                     decimal weight,
                                     decimal deliveryFee,
                                     DeliveryAddress destination,
                                     string destinationCountry,
                                     decimal customsFee)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }


        // Override EstimatedCost

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + CustomsFee;
            }
        }


        // Override PrintShipment

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");

            base.PrintShipment();

            Console.WriteLine(
                $"Destination Country: {DestinationCountry}");

            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }


    // ==========================================
    // Question 3: DeliveryCenter Class
    // ==========================================

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment?[] shipments;


        // Default Constructor

        public DeliveryCenter() : this("Unknown")
        {
        }


        // Constructor With Center Name

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;

            shipments = new Shipment?[20];
        }


        // Integer Indexer

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }


        // String Indexer

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i]?.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }


        // AddShipment Method

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null ||
                string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;

                    return true;
                }
            }

            return false;
        }


        // RemoveShipment Method

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i]?.TrackingCode == trackingCode)
                {
                    shipments[i] = null;

                    return true;
                }
            }

            return false;
        }


        // PrintAllShipments Method

        public void PrintAllShipments()
        {
            Console.WriteLine("\n================================");

            Console.WriteLine($"Delivery Center: {CenterName}");

            Console.WriteLine("================================");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i]?.PrintShipment();

                    Console.WriteLine(
                        "--------------------------------");
                }
            }
        }
    }


    // ==========================================
    // Question 4: Demonstrate Class Relationships
    // ==========================================

    // Inheritance:
    //
    // Shipment (Parent Class)
    //     |
    //     |--- StandardShipment
    //     |--- ExpressShipment
    //     |--- InternationalShipment
    //
    // All three child classes inherit the common
    // properties and methods from Shipment.
    //
    // DeliveryCenter has a collection of Shipment objects.
    //
    // Shipment has a DeliveryAddress value.


    // ==========================================
    // Question 5: Main Console Application
    // ==========================================

    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 5 (1): Create DeliveryCenter

            DeliveryCenter center = new DeliveryCenter();


            // Question 5 (2): Read Center Name

            center.CenterName = ReadText(
                "Enter Delivery Center Name: ");


            // Question 5 (3, 4, 5, 6):
            // Create three shipment types
            // and read their data from the user.

            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                {
                    Console.WriteLine(
                        "\nEnter Standard Shipment Data");
                }
                else if (i == 1)
                {
                    Console.WriteLine(
                        "\nEnter Express Shipment Data");
                }
                else
                {
                    Console.WriteLine(
                        "\nEnter International Shipment Data");
                }


                // Read Common Shipment Data

                string trackingCode = ReadText("Tracking Code: ");

                string description = ReadText("Description: ");

                decimal weight = ReadNumber("Weight: ", false);

                decimal deliveryFee = ReadNumber(
                    "Delivery Fee: ", false);

                string city = ReadText("City: ");

                string street = ReadText("Street: ");

                int buildingNumber;

                do
                {
                    Console.Write("Building Number: ");
                }
                while (!int.TryParse(
                    Console.ReadLine(), out buildingNumber));


                DeliveryAddress destination = new DeliveryAddress(
                    city, street, buildingNumber);


                Shipment shipment;


                // Create StandardShipment

                if (i == 0)
                {
                    shipment = new StandardShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        destination);
                }


                // Create ExpressShipment

                else if (i == 1)
                {
                    decimal extraFee = ReadNumber(
                        "Extra Fee: ", true);

                    shipment = new ExpressShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        destination,
                        extraFee);
                }


                // Create InternationalShipment

                else
                {
                    string destinationCountry = ReadText(
                        "Destination Country: ");

                    decimal customsFee = ReadNumber(
                        "Customs Fee: ", true);

                    shipment = new InternationalShipment(
                        trackingCode,
                        description,
                        weight,
                        deliveryFee,
                        destination,
                        destinationCountry,
                        customsFee);
                }


                // Question 5 (7): Add Shipments

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine(
                        "\nShipment Added Successfully.");
                }
                else
                {
                    Console.WriteLine(
                        "\nShipment Could Not Be Added.");
                }
            }


            // Question 5 (8): Print All Shipments

            center.PrintAllShipments();


            // Question 5 (9): Search Using String Indexer

            Console.WriteLine("\n--- Search Shipment ---");

            Console.Write("Enter Tracking Code to Search: ");

            string searchCode = Console.ReadLine() ?? "";

            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");

                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // Question 5 (10): Remove Shipment

            Console.WriteLine("\n--- Remove Shipment ---");

            Console.Write("Enter Tracking Code to Remove: ");

            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine(
                    "\nShipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // Question 5 (11): Print Remaining Shipments

            Console.WriteLine("\n--- Remaining Shipments ---");

            center.PrintAllShipments();


            // ==========================================
            // Struct Copy Test from Assignment 01
            // ==========================================

            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress =
                new DeliveryAddress(
                    "Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                $"Original Address: {originalAddress.GetFullAddress()}");

            Console.WriteLine(
                $"Copied Address: {copiedAddress.GetFullAddress()}");
        }


        // Helper Method to Read Valid Text

        static string ReadText(string message)
        {
            string value;

            do
            {
                Console.Write(message);

                value = Console.ReadLine() ?? "";
            }
            while (string.IsNullOrWhiteSpace(value));

            return value;
        }


        // Helper Method to Read Valid Numbers

        static decimal ReadNumber(string message, bool allowZero)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                {
                    if (value > 0 || (allowZero && value == 0))
                    {
                        return value;
                    }
                }

                Console.WriteLine("Invalid Value. Try Again.");
            }
        }
    }
}
