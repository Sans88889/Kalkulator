using System;

abstract class Shape
{
    public abstract void ReadData();
    public abstract void ProcessData();
    public abstract void ShowResults();

    protected double ReadPositiveDouble(string prompt)
    {
        double value;
        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (!double.TryParse(input, out value) || value <= 0)
            {
                Console.WriteLine("Błędna wartość! Podaj liczbę większą od 0.");
            }
            else
            {
                break;
            }
        } while (true);
        return value;
    }
}

