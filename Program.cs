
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
// DeliveryAddress is a value type.
// A separate copy is created.
// Modifying the copy does not affect the original variable.

// b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

// Answer:
// Customer is a reference type.
// Both variables reference the same object in memory.
// Modifying the object through one variable affects the other.

#endregion
