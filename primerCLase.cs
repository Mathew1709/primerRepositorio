class Program
{
    static void Main()
    {
        Console.WriteLine("Tabla de multiplicar del 1 al 10:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"\nTabla del {i}:");
            for (int j = 1; j <= 10; j++)
            {
                Console.WriteLine($"{i} x {j} = {i * j}");
            }
        }
    }
}