namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creating a DateTime variable representing my birthdate
            DateTime birthDate = new DateTime(2004, 10, 27);

            // Creating another variable of the current date and time
            DateTime currentDate = DateTime.Now;

            // Calculating the age using TimeSpan
            TimeSpan ageSpan = currentDate - birthDate;

            // Converting age from days to years
            int ageInYears = (int)(ageSpan.TotalDays / 365.25);

            // Printing birthdate, current date, and age
            Console.WriteLine($"Your Birthdate: {birthDate.ToShortDateString()}");
            Console.WriteLine($"Current Date and Time: {currentDate}");
            Console.WriteLine($"Your Age: {ageInYears} years");

            // Adding 10 days to my birthdate
            DateTime newDate = birthDate.AddDays(10);
            Console.WriteLine($"Your Birthdate + 10 days: {newDate.ToShortDateString()}");

        }
    }
}
