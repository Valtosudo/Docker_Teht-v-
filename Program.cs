namespace Docker_Teht_v_;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hei mikä on nimesi?");
        string? name = Console.ReadLine();
        Console.WriteLine($"Hei {name}, tervetuloa Dockerin maailmaan!");
    }
}
