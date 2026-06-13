public class Moto : Vehicule, IAssurable, IRevisable
{
    private int _cylindree;

    public int Cylindree
    {
        get
        {
            return _cylindree;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("La cylindrée ne doit pas être négative ni 0");
            }
            _cylindree = value;
        }
    }

    public string CategorieAssurance
    {
        get
        {
            return "2RM";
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

    public decimal CalculerPrimeAssurance()
    {
        return this.TarifJournee * 40;
    }

    public override void AfficherFiche()
    {
        Console.WriteLine($"Marque : {this.Marque} | Modele : {this.Modele}");
        Console.WriteLine($"Cylindrée : {this.Cylindree}");
        Console.WriteLine($"Tarif à la Journée : {this.TarifJournee}");
        Console.WriteLine($"Disponibilité : {this.Disponible}");
    }

    public override void DescriptionCourte()
    {
        Console.WriteLine($"{this.Marque} {this.Cylindree} {this.Modele}");
    }
    public Moto(int cylindree, string marque, string modele, decimal tarif) : base(marque, modele, tarif)
    {
        _cylindree = cylindree;
        Marque = marque;
        Modele = modele;
        TarifJournee = tarif;
    }
}