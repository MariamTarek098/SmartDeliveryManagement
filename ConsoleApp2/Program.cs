using SmartDeliveryManagement.Center;
using SmartDeliveryManagement.martDelivery;
using SmartDeliveryManagement.Ship;
using SmartDeliveryManagement.smartDelivery;
using System.ComponentModel.DataAnnotations;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartDeliveryManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01

            //For Example

            // Q1 - A   
            //Structs are value types, so assigning address1 to address2 creates a copy. Changes to one do not affect the other.
            DeliveryAddress address1 = new DeliveryAddress();
            address1.City = "Cairo";

            DeliveryAddress address2 = address1;
            address2.City = "Alex";

            Console.WriteLine(address1.City); // Cairo
            Console.WriteLine(address2.City); // Alex

            Console.WriteLine();

            // Q1 - B
            //Classes are reference types, so both variables refer to the same object. Changes to one affect the other.
            Customer customer1 = new Customer();
            customer1.Name = "Mariam";

            Customer customer2 = customer1;
            customer2.Name = "Sara";

            Console.WriteLine(customer1.Name); // Sara
            Console.WriteLine(customer2.Name); // Sara

            Console.WriteLine();

            //Q 2 - A
            //All fields are public and can be modified directly.
            //There is no validation for invalid values
            //Anyone can change the data directly

            //Q 2 - B
            //Private fields hide the data, while public properties allow safe access and validation.


            //Part 02
            //1

            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Nasr City", 123);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Cairo";
            copiedAddress.Street = "Makram Ebeid";
            copiedAddress.BuildingNumber = 21;

            Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
            Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());

            //2
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

                string trackingCode;

                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(trackingCode))
                    {
                        Console.WriteLine("Tracking Code cannot be empty. Please try again.");
                    }

                } while (string.IsNullOrWhiteSpace(trackingCode));

                string description;

                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(description))
                    {
                        Console.WriteLine("Description cannot be empty. Please try again.");
                    }

                } while (string.IsNullOrWhiteSpace(description));

                double weight;
                bool isValid;

                do
                {
                    Console.Write("Weight: ");
                    isValid = double.TryParse(Console.ReadLine(), out weight);
                    if (!isValid || weight <= 0)
                    {
                        Console.WriteLine("Please enter a valid weight greater than 0.");
                    }


                } while (!isValid || weight <= 0);

                decimal deliveryFee;

                do
                {
                    Console.Write("Delivery Fee: ");

                    isValid = decimal.TryParse(Console.ReadLine(), out deliveryFee);

                    if (!isValid || deliveryFee <= 0)
                    {
                        Console.WriteLine("Please enter a valid delivery fee greater than 0.");
                    }

                } while (!isValid || deliveryFee <= 0);


                string city;

                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine();

                } while (string.IsNullOrWhiteSpace(city));

                string street;

                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine();

                } while (string.IsNullOrWhiteSpace(street));


                int buildingNumber;

                do
                {
                    Console.Write("Building Number: ");

                    isValid = int.TryParse(Console.ReadLine(), out buildingNumber);

                    if (!isValid || buildingNumber <= 0)
                    {
                        Console.WriteLine("Please enter a valid building number.");
                    }

                } while (!isValid || buildingNumber <= 0);


                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n--- All Shipments ---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            string searchTrackingCode;
            Shipment foundShipment;

            while (true)
            {
                Console.Write("Enter a tracking code to search: ");
                searchTrackingCode = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(searchTrackingCode))
                {
                    Console.WriteLine("Tracking Code cannot be empty. Please try again.\n");
                    continue;
                }

                foundShipment = center[searchTrackingCode];

                if (string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
                {
                    Console.WriteLine("Shipment not found. Please try again.\n");
                    continue;
                }

                break;
            }

            Console.WriteLine($"\nShipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");


        }


    }
}
