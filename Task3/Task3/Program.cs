namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // variables of the different data types
            byte byteVar = 10;
            short shortVar = 2000;
            int intVar = 50000;
            long longVar = 1000000000L;
            float floatVar = 3.5F;
            double doubleVar = 9.876;
            decimal decimalVar = 123.456M;
            char charVar = 'A';
            bool boolVar = true;


            int number = 42;
            string stringNumber = number.ToString();  // Converting int into the string

            string stringValue = "3.14";
            double convertedDouble = Convert.ToDouble(stringValue);  // Converting string into the double

            // Printing all the variables
            Console.WriteLine("=== Data Types and Values ===");
            Console.WriteLine($"byteVar (byte): {byteVar}");
            Console.WriteLine($"shortVar (short): {shortVar}");
            Console.WriteLine($"intVar (int): {intVar}");
            Console.WriteLine($"longVar (long): {longVar}");
            Console.WriteLine($"floatVar (float): {floatVar}");
            Console.WriteLine($"doubleVar (double): {doubleVar}");
            Console.WriteLine($"decimalVar (decimal): {decimalVar}");
            Console.WriteLine($"charVar (char): {charVar}");
            Console.WriteLine($"boolVar (bool): {boolVar}");
            Console.WriteLine();
            Console.WriteLine("=== Type Conversion ===");
            Console.WriteLine($"Integer to String: {stringNumber}");
            Console.WriteLine($"String to Double: {convertedDouble}");
        
    }
    }
}
