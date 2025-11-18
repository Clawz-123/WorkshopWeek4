using System.Numerics;

namespace WorkshopWeek4
{
    internal class Program
    {
        static void Main(String[] args)
        {
            ////Task1: Class, Object & Fields 
            //Student student1 = new Student("Pukar", "Bohara", 21);
            //Student student2 = new Student("Karuna", "Giri", 21);

            //Console.WriteLine($"{Student.CollageName} student's - {student1.firstname} {student1.lastname} & his age is {student1.age}");
            //Console.WriteLine($"{Student.CollageName} student's - {student2.firstname} {student2.lastname} & her age is {student2.age}");






            ////Task2: Methods & Return Types 
            //Calculator obj = new Calculator();


            //// Using methods with return types
            //int sum = obj.Add(2, 3);
            //int mul = obj.Multiply(5);


            //// Using method without return type
            //obj.PrintWelcome();
            //Console.WriteLine($"sum result: {sum}, mul result: {mul}");


            //// Task3: Parameter Types 
            //// Demonstrating ref, out, and params parameters
            //ParameterDemo demo = new ParameterDemo();

            //// Using ref parameter
            //int myNumber = 5;
            //Console.WriteLine("Before Increase: " + myNumber);
            //demo.Increase(ref myNumber);
            //Console.WriteLine("After Increase: " + myNumber);
            //Console.WriteLine();

            //// Using out parameter
            //demo.GetFullName(out string fullName);
            //Console.WriteLine("Full Name: " + fullName);
            //Console.WriteLine();

            //// Using params parameter
            //int total = demo.SumAll(1, 2, 3, 4, 5);
            //Console.WriteLine("Sum of numbers: " + total);


            // Task 4: Constructors

            //// Create an object using default constructor
            //Player player1 = new Player();
            //Console.WriteLine();

            //// Create an object using parameterized constructor
            //Player player2 = new Player("Clawz", 10, 100);

            //// Print the values of the fields using both objects
            //Console.WriteLine("Player 1 (Default Constructor):");
            //Console.WriteLine("Player Name: " + player1.playerName);
            //Console.WriteLine("Level: " + player1.level);
            //Console.WriteLine("Health: " + player1.health);
            //Console.WriteLine();

            //Console.WriteLine("Player 2 (Parameterized Constructor):");
            //Console.WriteLine("Player Name: " + player2.playerName);
            //Console.WriteLine("Level: " + player2.level);
            //Console.WriteLine("Health: " + player2.health);
            //Console.WriteLine();

            // Task 5: Enums and Records
            //Console.Write("Enter the day (Example: Sunday): ");
            //string day = Console.ReadLine();


            //// Check if the day is weekend or weekday
            //if (day.ToLower() == "friday" || day.ToLower() == "saturday")
            //{
            //    Console.WriteLine("It is: Weekend");
            //}
            //else
            //{
            //    Console.WriteLine("It is: Weekday");
            //}
            //Console.WriteLine();


            //// Record Book

            //// Create an object for book and assign the values
            //Book book1 = new Book("WAR AND PEACE", "Leo Tolstoy", 680);

            //// Print the value of first object
            //Console.WriteLine("Book 1:");
            //Console.WriteLine("Title: " + book1.title);
            //Console.WriteLine("Author: " + book1.author);
            //Console.WriteLine("Price: $" + book1.price);
            //Console.WriteLine();

            //// Create another object and by using with expression, change the title and price
            //Book book2 = book1 with { title = "Harry Potter", price = 2199 };

            //Console.WriteLine("Book 2 ");
            //Console.WriteLine("Title: " + book2.title);
            //Console.WriteLine("Author: " + book2.author);
            //Console.WriteLine("Price: $" + book2.price);
            //Console.WriteLine();

            //// Deconstruct the second object into three variables and print them
            //var (title, author, price) = book2;
            //Console.WriteLine("Deconstructed Book 2:");
            //Console.WriteLine("Title: " + title);
            //Console.WriteLine("Author: " + author);
            //Console.WriteLine("Price: $" + price);

            // Task 6: Debugging
            // User input
            Console.Write("Enter marks: ");
            string marksInput = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter total: ");
            string totalInput = Console.ReadLine() ?? string.Empty;

            // Convert input to integers
            int marks, total;
            if (!int.TryParse(marksInput, out marks))
                marks = 0;
            if (!int.TryParse(totalInput, out total))
                total = 0;

            // Calculate percentage
            double percentage = (double)marks / total * 100;
            Console.WriteLine($"Percentage: {percentage}");
        }
    }

}

