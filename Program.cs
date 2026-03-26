namespace TP4_POO_heritage;

class Program
{
    static void Main(string[] args)
    {
        Document document = new Document("1984", true);
        document.Afficher();
        Console.WriteLine(document.ToString());
    }
}
