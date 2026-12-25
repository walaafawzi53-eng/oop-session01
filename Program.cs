using System;

namespace SmartDeliveryManagementSystem
{
    // ============================================================
    // PART 01 - THEORETICAL QUESTIONS
    // ============================================================

    /*
     * Question 1 (a):
     * DeliveryAddress is a struct, and structs are value types.
     * Copying a DeliveryAddress creates an independent copy of its values.
     * Therefore, changing the copied variable does not change the original.
     *
     * Question 1 (b):
     * Customer is a class, and classes are reference types.
     * Copying a Customer variable copies the reference, not the object itself.
     * Both variables refer to the same object, so a change through one
     * variable can be seen through the other.
     *
     * Question 2 (a):
     * Problems with making all Shipment fields public:
     * 1. Any code can change the fields directly.
     * 2. There is no validation to prevent invalid values.
     * 3. The struct cannot properly protect its data or enforce rules.
     *
     * Question 2 (b):
     * Private fields hide the internal data from outside code.
     * Public properties provide controlled access to the fields.
     * Validation can be placed in property setters to reject invalid values.
     * This improves encapsulation and helps keep the object in a valid state.
     */

    // ============================================================
    // PART 02 - PRACTICAL
    // ============================================================

    public struct DeliveryAddress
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
    }

    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        // Read-only from outside the struct.
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        // Keeps the previous value if the new value is invalid.
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Weight must be greater than zero.
        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // Public getter and private setter.
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Public read/write property.
        public DeliveryAddress Destination { get; set; }

        // Calculated when requested; it is not stored in a field.
        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        // Constructor that uses the required default values.
        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1,
                50m,
                new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Constructor that receives all shipment data.
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero.");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery fee must be greater than zero.");

            _trackingCode = trackingCode;
            _description = description;
            _weight = weight;
            _deliveryFee = deliveryFee;
            Destination = destination;
        }

        // Updates the fee only when the new fee is greater than zero.
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Prints all shipment information, including the estimated cost.
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("--------------------------------");
        }
    }

    public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        public DeliveryCenter(int capacity)
        {
            // The assignment requires a maximum of 10 shipments.
            _shipments = new Shipment[10];
        }

        // Integer indexer: gets or replaces a shipment by its position.
        // Invalid get returns default; invalid set does nothing.
        public Shipment this[int index]
        {
            get
            {
                if (_shipments != null &&
                    index >= 0 &&
                    index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return default;
            }
            set
            {
                if (_shipments != null &&
                    index >= 0 &&
                    index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        // String indexer: returns the first shipment with this tracking code.
        // If there is no match, it returns default.
        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments != null)
                {
                    for (int i = 0; i < _shipments.Length; i++)
                    {
                        if (_shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }
                }

                return default;
            }
        }

        // Adds a shipment to the first available position.
        // Returns false when all 10 positions are occupied.
        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
                _shipments = new Shipment[10];

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(_shipments[i].TrackingCode))
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }

    internal class Program
    {
        private static void Main()
        {
            DeliveryCenter center = new DeliveryCenter(10);

            // Read data for three shipments and add each one to the center.
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Delivery Center is full.");
            }

            // Print the three shipments using the integer indexer.
            Console.WriteLine("\n===== All Shipments =====");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }

            // Search for a shipment using the string indexer.
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine("Shipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Demonstrate that copying a struct creates an independent value.
            Console.WriteLine("\n===== Struct Copy Test =====");

            DeliveryAddress originalAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;
            copiedAddress.Street = "Makram Ebeid Street";

            Console.WriteLine("Original Address: " +
                originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address: " +
                copiedAddress.GetFullAddress());
        }
    }
}
