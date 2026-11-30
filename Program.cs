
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
