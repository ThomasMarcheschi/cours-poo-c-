public abstract class Vehicule
{
    private string _marque;

    public string Marque
    {
        get
        {
            return _marque;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La valeur doit être rempli ou non null");
            }
            _marque = value;
        }
    }

    private string _modele;

    public string Modele
    {
        get
        {
            return _modele;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La valeur du modele doit être rempli ou non null");
            }
            _modele = value;
        }
    }

    private decimal _tarifJournee;

    public decimal TarifJournee
    {
        get
        {
            return _tarifJournee;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Le tarif ne peux pas être négatif ou à 0");
            }
            _tarifJournee = value;
        }
    }

    private bool _disponible;

    public bool Disponible
    {
        get
        {
            return _disponible;
        }
        set
        {
            _disponible = value;
        }
    }

    public Vehicule(string marque, string modele, decimal tarif)
    {
        _marque = marque;
        _modele = modele;
        _tarifJournee = tarif;
        _disponible = true;
    }

    public virtual void AfficherFiche()
    {
        Console.WriteLine($"Marque : {this.Marque} | Modele : {this.Modele}");
        Console.WriteLine($"Tarif à la Journée : {this.TarifJournee}");
        Console.WriteLine($"Disponibilité : {this.Disponible}");
    }

    public decimal CalculerCout(int jour)
    {
        return this.TarifJournee * jour;
    }

    public virtual void DescriptionCourte()
    {
        Console.WriteLine($"{this.Marque} {this.Modele}");
    }

    public List<Vehicule> ImporterVehiculesCSV(string cheminFichier)
    {
        List<Vehicule> vehicules = new List<Vehicule>();

        if (!File.Exists(cheminFichier))
        {
            throw new FileNotFoundException("Le fichier spécifié est introuvable.");
        }

        string[] lignes = File.ReadAllLines(cheminFichier);
        foreach (string ligne in lignes)
        {
            string[] champs = ligne.Split(';');
            if (champs.Length != 5)
            {
                Console.WriteLine($"Ligne ignorée (format incorrect) : {ligne}");
                continue;
            }
            try
            {
                string marque = champs[0];
                string modele = champs[1];
                decimal tarif = decimal.Parse(champs[2], System.Globalization.CultureInfo.InvariantCulture);
                int nbPlaces = int.Parse(champs[3]);
                string carburant = champs[4];

                Voiture voiture = new Voiture(nbPlaces, carburant, marque, modele, tarif);
                vehicules.Add(voiture);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'importation de la ligne : {ligne}. Détails : {ex.Message}");
            }
        }

        return vehicules;
    }

    public void ExporterVehiculesCSV(List<Vehicule> vehicules, string cheminFichier)
    {
        using (StreamWriter writer = new StreamWriter(cheminFichier))
        {
            foreach (var vehicule in vehicules)
            {
                if (vehicule is Voiture voiture)
                {
                    string ligne = $"{voiture.Marque};{voiture.Modele};{voiture.TarifJournee.ToString(System.Globalization.CultureInfo.InvariantCulture)};{voiture.NbPlaces};{voiture.TypeCarburant}";
                    writer.WriteLine(ligne);
                }
                else
                {
                    Console.WriteLine($"Véhicule ignoré (type non pris en charge) : {vehicule.Marque} {vehicule.Modele}");
                }
            }
        }
    }

}