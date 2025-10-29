
//formating
string name = "Kavya";
int age = 22;
string message = string.Format("Name: {0}, Age: {1}", name, age);
Console.WriteLine(message);
//interpolation
string message1 = $"Name: {name}, Age: {age}";
Console.WriteLine(message1);
// number formating
double price = 1234.567;
Console.WriteLine($"Price: {price:C}"); // Currency format
Console.WriteLine($"Rounded: {price:F2}"); // 2 decimal places


