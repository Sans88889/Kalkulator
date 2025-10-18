using System;

class Ellipse : Shape
{
    protected double a; // półoś większa
    protected double b; // półoś mniejsza
    protected double area;
    protected double circumference;

    public override void ReadData()
    {
        a = ReadPositiveDouble("Podaj długość półosi a (większa od 0): ");
        b = ReadPositiveDouble("Podaj długość półosi b (większa od 0): ");
    }

    public override void ProcessData()
    {
        area = Math.PI * a * b;

        // Przybliżenie obwodu elipsy Ramanujana (pierwsze przybliżenie)
        double h = Math.Pow((a - b), 2) / Math.Pow((a + b), 2);
        circumference = Math.PI * (a + b) * (1 + (3 * h) / (10 + Math.Sqrt(4 - 3 * h)));
    }

    public override void ShowResults()
    {
        Console.WriteLine($"Elipsa: półosie a = {a:F2}, b = {b:F2}");
        Console.WriteLine($"Pole: {area:F2}");
        Console.WriteLine($"Obwód (przybliżony): {circumference:F2}");
    }
}
