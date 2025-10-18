using System;

class Circle : Ellipse
{
    private double radius;

    public override void ReadData()
    {
        radius = ReadPositiveDouble("Podaj promień koła (większy od 0): ");
        // Koło to elipsa, gdzie a = b = radius
        a = radius;
        b = radius;
    }

    // ProcessData() korzysta z implementacji Ellipse

    public override void ShowResults()
    {
        Console.WriteLine($"Koło: promień r = {radius:F2}");
        Console.WriteLine($"Pole: {area:F2}");
        Console.WriteLine($"Obwód: {circumference:F2}");
    }
}
