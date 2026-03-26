namespace TP4_POO_heritage;

class Program
{
    static void Main(string[] args)
    {
        Document document = new Document("1984", true);
        document.Afficher();
        Console.WriteLine(document.ToString());

        Livre livre = new Livre("1984", true, "George Orwell", 328);
        DVD dvd = new DVD("Inception", false, "Christopher Nolan", 148);

        Console.WriteLine("_____ Afficher() _____");
        livre.Afficher();
        dvd.Afficher();

        Console.WriteLine("\n_____ ToString() _____");
        Console.WriteLine(livre.ToString());
        Console.WriteLine(dvd.ToString());

        Console.WriteLine("\n_____ Polymorphisme _____");
        Document[] documents = { livre, dvd };
        foreach (Document d in documents)
        {
            d.Afficher();
        }
    }
}
