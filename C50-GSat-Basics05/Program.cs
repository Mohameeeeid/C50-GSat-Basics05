namespace C50_GSat_Basics05
{
    // ==========================================
    // Part 01: Theoretical Questions
    // ==========================================

    // Question 1 (a):
    // When a DeliveryAddress variable is copied,
    // a separate copy of its data is created because
    // a struct is a value type.
    // Modifying the copy does not affect the original.

    // Question 1 (b):
    // When a Customer variable is copied,
    // both variables reference the same object
    // because a class is a reference type.
    // Modifying the object using one variable
    // affects the object accessed by the other.

    // Question 2 (a):
    // 1. All fields are public and can be modified directly.
    // 2. Weight can accept negative or zero values.
    // 3. DeliveryFee can accept negative or zero values.
    // 4. Description can accept null or empty values.

    // Question 2 (b):
    // Private fields protect data from direct access.
    // Public properties provide controlled access
    // using getters and setters.
    // Validation prevents invalid values and keeps
    // the previous valid values.


    // ==========================================
    // Part 02: Practical
    // ==========================================

    // Question 1: DeliveryAddress Struct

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
    // Question 2: Shipment Struct
    // ==========================================

    public struct Shipment
    {
        // Private Fields

        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;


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

        public double Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0 && !double.IsInfinity(value))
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

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }


        // ==========================================
        // Question 2: Constructor Overloading
        // ==========================================

        // First Constructor

        public Shipment(string trackingCode) : this()
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            else
            {
                this.trackingCode = "Unknown";
            }

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress(
                "Unknown", "Unknown", 0);
        }


        // Second Constructor

        public Shipment(string trackingCode,
                        string description,
                        double weight,
                        decimal deliveryFee,
                        DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        // ==========================================
        // Question 3: Shipment Methods
        // ==========================================

        // UpdateDeliveryFee Method

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }


        // PrintShipment Method

        public void PrintShipment()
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
    // Question 5: DeliveryCenter Struct
    // ==========================================

    public struct DeliveryCenter
    {
        private Shipment[] shipments;


        // Constructor

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }


        // Integer Indexer

        public Shipment this[int index]
        {
            get
            {
                if (shipments != null &&
                    index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (shipments != null &&
                    index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }


        // String Indexer

        public Shipment this[string trackingCode]
        {
            get
            {
                if (shipments == null ||
                    string.IsNullOrWhiteSpace(trackingCode))
                {
                    return default;
                }

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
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
            if (shipments == null)
            {
                shipments = new Shipment[10];
            }

            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }


    // ==========================================
    // Question 6: Console Application
    // ==========================================

    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 6 (a): Create a DeliveryCenter

            DeliveryCenter center = new DeliveryCenter();


            // Question 6 (b): Read Three Shipments

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                string trackingCode;

                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";
                }
                while (string.IsNullOrWhiteSpace(trackingCode));


                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";


                double weight;

                do
                {
                    Console.Write("Weight: ");
                }
                while (!double.TryParse(Console.ReadLine(), out weight)
                       || weight <= 0
                       || double.IsNaN(weight)
                       || double.IsInfinity(weight));


                decimal deliveryFee;

                do
                {
                    Console.Write("Delivery Fee: ");
                }
                while (!decimal.TryParse(Console.ReadLine(), out deliveryFee)
                       || deliveryFee <= 0);


                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";


                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";


                int buildingNumber;

                do
                {
                    Console.Write("Building Number: ");
                }
                while (!int.TryParse(Console.ReadLine(), out buildingNumber));


                // Question 6 (c): Create and Add Shipment

                DeliveryAddress destination = new DeliveryAddress(
                    city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    destination);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("\nShipment added successfully.");
                }
                else
                {
                    Console.WriteLine("\nShipment could not be added.");
                }
            }


            // Question 6 (d): Print Using Integer Indexer

            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine("--------------------");
            }


            // Question 6 (e): Enter Tracking Code

            Console.Write("\nEnter a tracking code to search: ");

            string searchCode = Console.ReadLine() ?? "";


            // Question 6 (f): Search Using String Indexer

            Shipment foundShipment = center[searchCode];


            // Question 6 (g): Print Search Result

            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // Question 6 (h): Struct Copy Test
            // Also demonstrates the copy behavior in Question 1.

            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress originalAddress = new DeliveryAddress(
                "Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine(
                $"Original Address: {originalAddress.GetFullAddress()}");

            Console.WriteLine(
                $"Copied Address: {copiedAddress.GetFullAddress()}");
        }
    }
}
