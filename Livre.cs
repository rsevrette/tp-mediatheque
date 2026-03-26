namespace TP4_POO_heritage;

class Livre : Document
{
    private string auteur;
    private int nombrePages;

    public string GetAuteur()
    {
        return auteur;
    }
    public void SetAuteur(string auteur)
    {
        this.auteur = auteur;
    }
    public int GetNombrePages()
    {
        return nombrePages;
    }
    public void SetNombrePages(int nombrePages)
    {
        if (nombrePages > 0)
            this.nombrePages = nombrePages;
        else
            Console.WriteLine("Le nombre de pages doit être strictement positif.");
    }

    public Livre(string titre, bool disponible, string auteur, int nombrePages) : base(titre, disponible)
    {
        this.auteur = auteur;
        SetNombrePages(nombrePages); // validation via le setter
    }

    public override void Afficher()
    {
        Console.WriteLine($"id: {id} | Livre: {GetTitre()} | Auteur: {GetAuteur()} | Pages: {GetNombrePages()} | Disponible: {GetDisponible()}");
    }

    public override string ToString()
    {
        return $"id: {id}, titre: {titre}, auteur: {auteur}, nombrePages: {nombrePages}, disponible: {disponible}";
    }
}