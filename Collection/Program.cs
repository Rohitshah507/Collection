using System;
using System.Collections.Generic;

class Collection
{
    static void Main()
    {
        // 1️⃣ Create a List<string> containing 3 favorite fruits
        List<string> fruits = new List<string> { "Mango", "Apple", "Banana" };

        // 2️⃣ Add a new fruit to the list
        fruits.Add("Orange");

        // 3️⃣ Remove one fruit from the list
        fruits.Remove("Apple");

        // 4️⃣ Print all fruits using a foreach loop
        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Console.WriteLine();

        // 5️⃣ Create a Dictionary<int, string> where keys are fruit IDs and values are fruit names
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        {
            { 1, "Mango" },
            { 2, "Banana" },
            { 3, "Orange" }
        };

        // 6️⃣ Add a new entry to the dictionary
        fruitDictionary.Add(4, "Pineapple");

        // 7️⃣ Print all key-value pairs
        Console.WriteLine("Fruit Dictionary (ID → Name):");
        foreach (KeyValuePair<int, string> kvp in fruitDictionary)
        {
            Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
        }
    }
}
