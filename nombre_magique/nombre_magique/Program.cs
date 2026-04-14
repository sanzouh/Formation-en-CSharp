using System;

namespace nombre_magique
{
    class Program
    {
        static int DemanderNombre(int nombre_min, int nombre_max)
        {
            int nombreUtilisateur = nombre_min - 1; // ou : int nombreUtilisateur = nombre_max + 1;
            while (nombreUtilisateur < nombre_min || nombreUtilisateur > nombre_max)
            {
                Console.Write("Veuillez rentrer un nombre (compris entre " + nombre_min + " et " + nombre_max + ") : ");
                string nombre_str = Console.ReadLine();
                try
                {
                    nombreUtilisateur = int.Parse(nombre_str);
                    if (nombreUtilisateur < nombre_min || nombreUtilisateur > nombre_max)
                    {
                        Console.WriteLine();
                        Console.WriteLine("ERREUR : Rentrez un nombre (compris entre " + nombre_min + " et " + nombre_max + ")");
                        Console.WriteLine();
                        // nombreUtilisateur = 0; // Pour forcer à reboucler
                    }
                }
                catch
                {
                    Console.WriteLine();
                    Console.WriteLine("ERREUR : Rentrez un nombre valide ! ");
                    Console.WriteLine();
                }
            }
            return nombreUtilisateur;
        }

        static void Main(string[] args)
        {

            const int MIN = 1;
            const int MAX = 10; // Avec MIN <= MAX
            const int NOMBRE_ESSAIS = 3; // Logiquement positif non nul

            // Nombre aléatoire
            Random aleatoire = new(); // Création de l'objet aleatoire (forme simplifiée de Random ... = new Random())
            // NOMBRE_MAGIQUE au majuscule car considéré comme une configuration importante du programme
            // et non déclaré en tant que const car une constante ne peut pas contenir de valeurs aléatoires
            int NOMBRE_MAGIQUE = aleatoire.Next(MIN, MAX + 1); 

            if (NOMBRE_ESSAIS > 0)
            {
                Console.WriteLine("INFO : Vous avez droit à " + NOMBRE_ESSAIS + " essai(s).");
            }

            int i = NOMBRE_ESSAIS;
            int nombre = NOMBRE_MAGIQUE - 1; // Initialisation pour pouvoir entrer dans la boucle (au choix)
            while (NOMBRE_MAGIQUE != nombre && i > 0)
            {
                Console.WriteLine();
                nombre = DemanderNombre(MIN, MAX);

                if (NOMBRE_MAGIQUE < nombre)
                {
                    Console.WriteLine("-> Le nombre magique est plus petit ");
                    i--;
                    if (i == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Trop de tentatives, vous avez échoué :(");
                        Console.WriteLine("Dommage, le nombre magique était : " + NOMBRE_MAGIQUE);
                        Console.WriteLine("=> Fin du jeu.");
                        return; // Pour forcer à sortir de la fonction principale Main
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Veuillez réessayer : Il vous reste " + i + " tentative(s).");
                    }
                }
                else if (NOMBRE_MAGIQUE > nombre)
                {
                    Console.WriteLine("-> Le nombre magique est plus grand");
                    i--;
                    if (i == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Trop de tentatives, vous avez échoué :(");
                        Console.WriteLine("Dommage, le nombre magique était : " + NOMBRE_MAGIQUE);
                        Console.WriteLine("=> Fin du jeu.");
                        return; // Pour forcer à sortir de la fonction principale Main
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Veuillez réessayer : Il vous reste " + i + " tentative(s).");
                    }
                }

            }
            if (NOMBRE_MAGIQUE == nombre)
            {
                Console.WriteLine("Bravo, vous avez trouvé le nombre magique!!");
                Console.WriteLine("=> Fin du jeu.");
            }
            else if (i <= 0)
            {
                Console.WriteLine();
                Console.WriteLine("Vous n'avez droit à aucun essai");
                Console.WriteLine("=> Fin du jeu");
            }

            /*
            // Nombres aléatoires (Random numbers) : 
            const int MIN = 1;
            const int MAX = 10;

            Random rand = new Random();
            int nombreAleatoire = rand.Next(MIN, MAX + 1); // MaxValue est exclusif en C# : n'est pas pris ne compte d'où MAX + 1
            Console.WriteLine("Nombre Aléatoire : " + nombreAleatoire);
            */
        }
    }
}