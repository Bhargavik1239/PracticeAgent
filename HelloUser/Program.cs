Console.Write("What is your name? ");
string? name = Console.ReadLine();
if (string.IsNullOrWhiteSpace(name))
{
    Console.WriteLine("Hello, stranger!");
}
else
{
    Console.WriteLine($"Hello, {name}!");
}
