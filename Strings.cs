string str = "Hello";
Console.WriteLine(str.Length); //5
//concatination
string first = "Modern";
string second = "Milkman";
string full = first + " " + second; // Modern Milkman
//interpolation
string name = "Kavya";
Console.WriteLine($"Welcome, {name}!");
//substring
string text = "MilkMint";
Console.WriteLine(text.Substring(0, 4)); // Milk
//substring
string sentence = "I love milk";
Console.WriteLine(sentence.Replace("milk", "mint")); // I love mint
//to upper or lower
string word = "Milk";
Console.WriteLine(word.ToUpper()); // MILK
Console.WriteLine(word.ToLower()); // milk
//comparision
string a = "hello";
string b = "HELLO";

Console.WriteLine(a == b); // false
Console.WriteLine(a.Equals(b, StringComparison.OrdinalIgnoreCase)); // true

//spliting of string
string fruits = "apple,banana,mango";
string[] list = fruits.Split(',');
foreach(string l in list)
{
    Console.Write(l + " ");
}

// joining 
string joined = string.Join(" - ", list);
Console.WriteLine(joined);
//looping 
string word1 = "Milk";
foreach (char c in word1)
{
    Console.WriteLine(c);
}