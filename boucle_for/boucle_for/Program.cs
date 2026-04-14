using System;

namespace boucle_for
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
            Random aleatoire = new Random(); // Création de l'objet aleatoire (forme simplifiée de Random ... = new Random())

            const int MIN = 1;
            const int MAX = 10; // Avec MIN <= MAX

            // Nombre aléatoire
            // NOMBRE_MAGIQUE au majuscule car considéré comme une configuration importante du programme
            // et non déclaré en tant que const car une constante ne peut pas contenir de valeurs aléatoires
            int NOMBRE_MAGIQUE = aleatoire.Next(MIN, MAX + 1);

            // int NOMBRE_ESSAIS = 4; // Logiquement positif non nul

            int nombre = NOMBRE_MAGIQUE - 1;

            // L'initialisation de NOMBRE_ESSAIS se fait au dessus de la boucle for pour eviter les erreurs
            for (int NOMBRE_ESSAIS = 4 ; NOMBRE_ESSAIS > 0; NOMBRE_ESSAIS--)
            // while (NOMBRE_ESSAIS > 0) // Tant qu'on a encore des vies
            {
                Console.WriteLine();
                Console.WriteLine("Vie(s) restante(s) : " + NOMBRE_ESSAIS);
                nombre = DemanderNombre(MIN, MAX);

                if (NOMBRE_MAGIQUE < nombre)
                {
                    Console.WriteLine("le nombre magique est plus petit");
                }
                else if (NOMBRE_MAGIQUE > nombre)
                {
                    Console.WriteLine("le nombre magique est plus grand");
                }
                else
                {
                    // J'ai trouvé le nombre magique
                    Console.WriteLine("Bravo, vous avez trouvé le nombre magique!!");
                    break; // Pour sortir directement du bloc de code dans lequel il se trouve (dans le cas actuel il s'agit de la boucle) sans retester les conditions
                }
                // NOMBRE_ESSAIS--; // La décrémentation est déjà gérée par la boucle for
            }
            if (NOMBRE_MAGIQUE != nombre)
            {
                Console.WriteLine("Vous avez perdu, le nombre magique était : " + NOMBRE_MAGIQUE);
            }
        }
    }
}