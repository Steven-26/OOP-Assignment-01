
#region Question 1

// Consider the following code:

// public struct DeliveryAddress
// {
//     public string City;
//     public string Street;
// }

// public class Customer
// {
//     public string Name;
// }

// a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

// Answer:
// DeliveryAddress is a value type
// A separate copy is created
// Modifying the copy does not affect the original variable

// b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

// Answer:
// Customer is a reference type
// Both variables reference the same object in memory
// Modifying the object through one variable affects the other

#endregion

#region Question 2

// Consider the following class:

// public class Shipment
// {
//     public string Description;
//     public double Weight;
//     public decimal DeliveryFee;
// }

// a) Identify at least three problems with this design from an encapsulation perspective.

// Answer:
// 1. All fields are public and can be accessed directly.
// 2. Invalid values can be assigned, such as negative weight or delivery fee.
// 3. There is no control over how the data is modified.

// b) How can private fields and public properties improve this design?

// Answer:
// Private fields prevent direct access to the data.
// Public properties provide controlled access to the fields.
// Validation can be added to prevent invalid values.

#endregion

#region Practical

DeliveryCenter center = new DeliveryCenter();

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Enter Shipment {i + 1} Data");

    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine() ?? "";

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? "";

    Console.Write("Weight: ");
    double.TryParse(Console.ReadLine(), out double weight);

    Console.Write("Delivery Fee: ");
    decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);

    Console.Write("City: ");
    string city = Console.ReadLine() ?? "";

    Console.Write("Street: ");
    string street = Console.ReadLine() ?? "";

    Console.Write("Building Number: ");
    int.TryParse(Console.ReadLine(), out int buildingNumber);

    DeliveryAddress address = new DeliveryAddress(
        city, street, buildingNumber);

    Shipment shipment = new Shipment(
        trackingCode, description, weight, deliveryFee, address);

    if (center.AddShipment(shipment))
        Console.WriteLine("Shipment added successfully.");

    Console.WriteLine();
}

Console.WriteLine("--- All Shipments ---");

for (int i = 0; i < 3; i++)
{
    center[i]?.PrintShipment();
    Console.WriteLine();
}

Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine() ?? "";

Shipment? foundShipment = center[searchCode];

if (foundShipment != null)
{
    Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
    foundShipment.PrintShipment();
}
else
{
    Console.WriteLine("Shipment not found.");
}

Console.WriteLine("\n--- Struct Copy Test ---");

DeliveryAddress originalAddress =
    new DeliveryAddress("Cairo", "Tahrir Street", 15);

DeliveryAddress copiedAddress = originalAddress;

copiedAddress.Street = "Makram Ebeid Street";
copiedAddress.BuildingNumber = 20;

Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");

#endregion
