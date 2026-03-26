namespace TP4_POO_heritage;

class DVD : Document
{
    private string realisateur;
    private int duree;

    public string GetRealisateur()
    {
        return realisateur;
    }
    public void SetRealisateur(string realisateur)
    {
        this.realisateur = realisateur;
    }
    public int GetDuree()
    {
        return duree;
    }
    public void SetDuree(int duree)
    {
        if (duree > 0)
            this.duree = duree;
        else
            Console.WriteLine("La durée doit être strictement positive.");
    }

    public DVD(string titre, bool disponible, string realisateur, int duree) : base(titre, disponible)
    {
        this.realisateur = realisateur;
        SetDuree(duree); // validation via le setter
    }

    public override void Afficher()
    {
        Console.WriteLine($"id: {id} | DVD: {GetTitre()} | Réalisateur: {GetRealisateur()} | Durée: {GetDuree()} min | Disponible: {GetDisponible()}");
    }

    public override string ToString()
    {
        return $"id: {id}, titre: {titre}, realisateur: {realisateur}, duree: {duree}, disponible: {disponible}";
    }
}