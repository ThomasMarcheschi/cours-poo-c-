public class Camionnette : Vehicule, IRevisable
{
    private int _volumeCoffre;

    public int VolumeCoffre
    {
        get
        {
            return _volumeCoffre;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Le volume du coffre ne doit pas être négatif ni 0");
            }
            _volumeCoffre = value;
        }
    }
    private int _kmDepuisDerniereRevision;
    public int KmDepuisDerniereRevision
    {
        get
        {
            return _kmDepuisDerniereRevision;
        }
    }

    public void EffectuerRevision()
    {
        _kmDepuisDerniereRevision = 0;
    }

    public void AjouterKilometres(int km)
    {
        if (km < 0)
        {
            throw new ArgumentException("Le nombre de kilomètres ne peut pas être négatif");
        }
        _kmDepuisDerniereRevision += km;
    }

    public override void AfficherFiche()
    {
        Console.WriteLine($"Marque : {this.Marque} | Modele : {this.Modele}");
        Console.WriteLine($"Volume du coffre : {this.VolumeCoffre}");
        Console.WriteLine($"Tarif à la Journée : {this.TarifJournee}");
        Console.WriteLine($"Disponibilité : {this.Disponible}");
    }
    public Camionnette(int volumeCoffre, string marque, string modele, decimal tarif) : base(marque, modele, tarif)
    {
        _volumeCoffre = volumeCoffre;
        Marque = marque;
        Modele = modele;
        TarifJournee = tarif;
    }
}