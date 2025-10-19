namespace shapes;
using System;

{
    class Program
    {
        static void Main()
        {
            try
            {
                Shape s = new Shape("white");
                Circle c = new Circle("red", 3.0);

                Console.WriteLine(s);
                Console.WriteLine($"Area = {s.Area():F2}, Perimeter = {s.Perimeter():F2}");

                Console.WriteLine(c);
                Console.WriteLine($"Area = {c.Area():F2}, Perimeter = {c.Perimeter():F2}");

                // דוגמה לשגיאה
                Circle bad = new Circle("blue", -2.5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}