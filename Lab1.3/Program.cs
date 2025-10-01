try
{
    Console.WriteLine("Введите натуральное число n>9:");
    byte n = byte.Parse(Console.ReadLine());
    Console.WriteLine($"Число единиц:{n % 10}");
    Console.WriteLine($"Число десятков:{n / 10}");
}
catch(Exception e)
{
    Console.WriteLine("Введите корректное значение!");
}