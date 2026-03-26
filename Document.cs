namespace TP4_POO_heritage;
class Document
{
    protected static int compteur = 0;
    protected int id;
    protected string titre;
    protected bool disponible;
    public void SetTitre(string Titre)
    {
        titre = Titre;
    }
    public string GetTitre()
    {
        return titre;
    }
    public void SetDisponible(bool Disponible)
    {
        disponible = Disponible;
    }
    public bool GetDisponible()
    {
        return disponible;
    }
    public Document (string titre, bool disponible)
    {
        this.titre =titre;
        this.disponible = disponible;
        compteur++;
        this.id = compteur;
    }
    public virtual void Afficher()
    {
        Console.WriteLine($"id:  {id} | Document: {GetTitre()} | disponible: {GetDisponible()}");
    }
    public virtual string ToString()
    {
        return $"id: {id}, titre: {titre}, disponible: {disponible}";
    }
}