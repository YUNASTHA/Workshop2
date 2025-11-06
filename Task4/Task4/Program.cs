namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating a single-dimensional integer array with 5 favorite numbers
            int[] favoriteNumbers = { 8, 3, 15, 1, 10 };

            Console.WriteLine("Original Array:");
            for (int i = 0; i < favoriteNumbers.Length; i++)
            {
                Console.Write(favoriteNumbers[i] + " ");
            }

            // Arranging the array in ascending order
            Array.Sort(favoriteNumbers);
            Console.WriteLine("\n\nArray After Sorting (Ascending):");
            for (int i = 0; i < favoriteNumbers.Length; i++)
            {
                Console.Write(favoriteNumbers[i] + " ");
            }

            // Reversing the arranged array
            Array.Reverse(favoriteNumbers);
            Console.WriteLine("\n\nArray After Reversing (Descending):");
            for (int i = 0; i < favoriteNumbers.Length; i++)
            {
                Console.Write(favoriteNumbers[i] + " ");
            }

            // Finding the index of a specific number
            Console.WriteLine("\n\nEnter a number to find its position in the array:");
            int searchNumber = Convert.ToInt32(Console.ReadLine());

            int index = Array.IndexOf(favoriteNumbers, searchNumber);

            if (index >= 0)
                Console.WriteLine($"Number {searchNumber} found at index position: {index}");
            else
                Console.WriteLine($"Number {searchNumber} not found in the array.");
        }
    }
}
