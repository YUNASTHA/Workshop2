namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating a List with 3 fruits
            List<string> fruits = new List<string> { "Strawberry", "Mango", "Banana" };

            Console.WriteLine("Original List of Fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            // Adding a new fruit to the list
            fruits.Add("Litchi");

            // Removing one fruit from the list
            fruits.Remove("Mango");

            Console.WriteLine("\nUpdated List of Fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            // Creating a Dictionary for fruit ID and names
            Dictionary<int, string> fruitDictionary = new Dictionary<int, string>()
            {
                {1, "Pineapple"},
                {2, "Cherry"},
                {3, "Orange"}
            };

            // Adding a new fruit to the dictionary
            fruitDictionary.Add(4, "Blueberry");

            Console.WriteLine("\nFruit Dictionary:");
            foreach (KeyValuePair<int, string> pair in fruitDictionary)
            {
                Console.WriteLine($"ID: {pair.Key}, Fruit: {pair.Value}");
            }
        }
    }
}
