public class Voiture : Vehicule, IAssurable, IRevisable
{
    private int _nbPlaces;

    public int NbPlaces
    {
        get
        {
            return _nbPlaces;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Le nombre de place ne doit pas être négatif ni 0");
            }
            _nbPlaces = value;
        }
    }

    private string _typeCarburant;

    public string TypeCarburant
    {
        get
        {
            return _typeCarburant;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La valeur ne doit pas être null ni vide");
            }
            _typeCarburant = value;
        }
    }

    public string CategorieAssurance
    {
        get
        {
            return "VL";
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
        Console.WriteLine($"Nombre de places : {this.NbPlaces} | Type de carburant : {this.TypeCarburant}");
        Console.WriteLine($"Tarif à la Journée : {this.TarifJournee}");
        Console.WriteLine($"Disponibilité : {this.Disponible}");
    }
    public Voiture(int nbPlaces, string carburant, string marque, string modele, decimal tarif) : base(marque, modele, tarif)
    {
        _nbPlaces = nbPlaces;
        _typeCarburant = carburant;
        Marque = marque;
        Modele = modele;
        TarifJournee = tarif;
    }

    public decimal CalculerPrimeAssurance()
    {
        return this.TarifJournee * 30;
    }


}