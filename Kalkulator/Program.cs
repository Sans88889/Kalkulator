using System;

class Program
{
    static void Main()
    {
        Shape shape = null;

        while (true)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Oblicz parametry elipsy");
            Console.WriteLine("2. Oblicz parametry koła");
            Console.WriteLine("3. Wyjście");
            Console.Write("Wybierz opcję (1-3): ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                shape = new Ellipse();
            }
            else if (choice == "2")
            {
                shape = new Circle();
            }
            else if (choice == "3")
            {
                Console.WriteLine("Koniec programu.");
                break;
            }
            else
            {
                Console.WriteLine("Niepoprawny wybór. Spróbuj ponownie.");
                continue;
            }

            shape.ReadData();
            shape.ProcessData();

            Console.WriteLine("\nWyniki:");
            shape.ShowResults();
        }
    }
}
