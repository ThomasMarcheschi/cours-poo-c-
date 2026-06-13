using System;


namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Voiture voiture1 = new Voiture(5, "Essence", "Peugeot", "208", 50);
            // Camionnette camionnette1 = new Camionnette(10, "Renault", "Trafic", 80);
            // Moto moto1 = new Moto(600, "Yamaha", "MT-07", 40);

            // // voiture1.AfficherFiche();
            // // Console.WriteLine();
            // // camionnette1.AfficherFiche();
            // // Console.WriteLine();
            // // moto1.AfficherFiche();

            // List<Vehicule> vehicules = new List<Vehicule>();
            // vehicules.Add(voiture1);
            // vehicules.Add(moto1);
            // vehicules.Add(camionnette1);

            // foreach (var vehicule in vehicules)
            // {
            //     Console.WriteLine("----------");
            //     vehicule.AfficherFiche();
            // }

            // voiture1.DescriptionCourte();
            // moto1.DescriptionCourte();
            // camionnette1.DescriptionCourte();
            // Console.WriteLine("----------");

            // Console.WriteLine($"Coût de la location de la voiture pour 5 jours : {voiture1.CalculerCout(5)}");
            // Console.WriteLine($"Coût de la location de la moto pour 3 jours : {moto1.CalculerCout(3)}");
            // Console.WriteLine($"Coût de la location de la camionnette pour 7 jours : {camionnette1.CalculerCout(7)}");

            // Console.WriteLine("----------");

            // static void AfficherKilometrage(IRevisable revisable)
            // {
            //     Console.WriteLine($"Kilométrage depuis la dernière révision : {revisable.KmDepuisDerniereRevision} km");
            // }

            // static void AfficherPrime(IAssurable assurable)
            // {
            //     Console.WriteLine($"Prime d'assurance : {assurable.CalculerPrimeAssurance()}");
            // }

            // foreach (var vehicule in vehicules)
            // {
            //     if (vehicule is IRevisable revisable)
            //     {
            //         AfficherKilometrage(revisable);
            //     }

            //     if (vehicule is IAssurable assurable)
            //     {
            //         AfficherPrime(assurable);
            //     }
            // }

            // Console.WriteLine("----------");

            // L'agent travaille depuis un terminal. Boucle un menu : lister, ajouter une voiture, supprimer une voiture, quitter.
            // Ajouter demande marque, modèle, tarif, nombre de places, type de carburant via Console.ReadLine. Construit la Voiture et l'ajoute au catalogue.
            // Supprimer affiche le catalogue numéroté, lit un index, retire l'entrée.
            // Le catalogue est persisté dans voitures.csv à la racine du projet. Une ligne par voiture, champs séparés par des points-virgules. Au démarrage, charge le fichier s'il existe. À chaque ajout ou suppression, réécris-le.
            // Pour les décimaux, utilise CultureInfo.InvariantCulture en lecture et en écriture.
            // Si une valeur saisie est invalide, ton setter lance une exception. Attrape-la dans le menu, affiche le message, repars sur le menu sans planter.

            Vehicule vehiculeTemp = new Voiture(1, "test", "test", "test", 1); // pour accéder à la méthode d'importation
            List<Vehicule> vehiculesImportes = vehiculeTemp.ImporterVehiculesCSV("voitures.csv");


            bool quitter = false;
            while (!quitter)
            {
                Console.WriteLine("Menu :");
                Console.WriteLine("1. Lister les véhicules");
                Console.WriteLine("2. Ajouter une voiture");
                Console.WriteLine("3. Supprimer une voiture");
                Console.WriteLine("4. Quitter");
                Console.Write("Choix : ");
                string choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        foreach (var vehicule in vehiculesImportes)
                        {
                            Console.WriteLine("----------");
                            vehicule.AfficherFiche();
                        }
                        break;
                    case "2":
                        try
                        {
                            Console.Write("Marque : ");
                            string? marque = Console.ReadLine();
                            Console.Write("Modèle : ");
                            string? modele = Console.ReadLine();
                            Console.Write("Tarif à la journée : ");
                            decimal tarif = decimal.Parse(Console.ReadLine());
                            Console.Write("Nombre de places : ");
                            int nbPlaces = int.Parse(Console.ReadLine());
                            Console.Write("Type de carburant : ");
                            string? carburant = Console.ReadLine();

                            Voiture nouvelleVoiture = new Voiture(nbPlaces, carburant, marque, modele, tarif);
                            vehiculesImportes.Add(nouvelleVoiture);
                            nouvelleVoiture.ExporterVehiculesCSV(vehiculesImportes, "voitures.csv");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erreur : {ex.Message}");
                        }
                        break;
                    case "3":
                        for (int i = 0; i < vehiculesImportes.Count; i++)
                        {
                            if (vehiculesImportes[i] is Voiture)
                            {
                                Console.WriteLine($"{i}. {vehiculesImportes[i].Marque} {vehiculesImportes[i].Modele}");
                            }
                        }
                        Console.Write("Index de la voiture à supprimer : ");
                        try
                        {
                            int indexSupprimer = int.Parse(Console.ReadLine());
                            if (indexSupprimer >= 0 && indexSupprimer < vehiculesImportes.Count && vehiculesImportes[indexSupprimer] is Voiture)
                            {
                                vehiculesImportes.RemoveAt(indexSupprimer);
                                vehiculeTemp.ExporterVehiculesCSV(vehiculesImportes, "voitures.csv");
                            }
                            else
                            {
                                Console.WriteLine("Index invalide.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erreur : {ex.Message}");
                        }
                        break;
                    case "4":
                        quitter = true;
                        break;
                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
        }
    }
}