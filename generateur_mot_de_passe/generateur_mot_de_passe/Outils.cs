using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Le nom du namespace est au choix, il est là juste pour eviter la confusion entre les noms des classes
namespace FormationCS
{
    // static : nous permet de ne pas utiliser la programmation orientée objet
    static internal class Outils
    {
        // public : accessible de n'importe où dans le programme
        public static int DemanderNombrePositifNonNul(string question)
        {
            // min = 1 et max = int.MaxValue(+ l'infini en qlq sorte) car : le nombre retourné doit être positif non nul -> 0 est rejeté, +l'infini est toléré
            // int.MaxValue : la valeur maximale qu'on peut stocker dans une variable de type int
            // L'appel de la fonction/méthode DemanderNombreEntre garanti que le nombre retourné est entre 1 et le max, elle gère l'appel récursif qui gère la boucle
            // Le retour est toujours valide, plus besoin de reboucler, if suffit de retourner l'appel
            return DemanderNombreEntre(question, 1, int.MaxValue, "ERREUR : Le nombre doit être supérieur à 0");

            /*
             * // Fonction récursive : 
            int retour = DemanderNombre(question);
            if (retour > 0)
            {
                return retour;
            }
            Console.WriteLine("ERREUR : Rentrez un nombre supérieur à 0");
            // Appel récursif : 
            return DemanderNombrePositifNonNul(question);
            */
        }


        // Fonction récursive : 
        public static int DemanderNombreEntre(string question, int min, int max, string messageErreurPersonnalise = null) // Paramètre optionnel : s'affiche en cas d'erreur spécifique, autre synthaxe : string messageErreurPersonnalise = null
        {
            // Utilisation d'une fonction récursive : (l'équivalent de l'utilisation de la boucle while)
            int nombre = DemanderNombre(question);
            if ((nombre >= min) && (nombre <= max))
            {
                // Valide
                return nombre;
            }
            if (messageErreurPersonnalise != null)
            {
                Console.WriteLine(messageErreurPersonnalise);
                Console.WriteLine();
                // Appel récursif (si on n'obtient pas un retour valide) : 
                return DemanderNombreEntre(question, min, max, "ERREUR : Le nombre doit être supérieur à 0");

            }
            else
            {
                Console.WriteLine("Rentrez un nombre compris entre " + min + " et " + max);
                Console.WriteLine();
                // Appel récursif (si on n'obtient pas un retour valide) : 
                return DemanderNombreEntre(question, min, max);
            }



            /*
             * // Ma version : 
            int nombre = min - 1;
            // Si le nombre n'est pas entre min et max -> ERREUR, boucler...
            while (nombre < min && nombre > max)
            {
                nombre = DemanderNombre(question);
                if (nombre < min && nombre > max)
                {
                    Console.WriteLine("Rentrez un nombre compris entre " + min + " et " + max + " inclus");
                }
                return nombre;
            }
            */


            /*
             * // Sa version : 
            while (true)
            {
                int nombre = DemanderNombre(question);
                if ((nombre >= min) && (nombre <= max))
                {
                    // Valide
                    return nombre;
                }
                Console.WriteLine("Rentrez un nombre compris entre " + min + " et " + max);
            }
            */
        }

        public static int DemanderNombre(string question)
        {
            // Boucler tant qu'on a pas reçu une réponse valide (qui ne contient que des chiffres)
            // int reponseInt = 0;
            while (true) //(reponseInt == 0)
            {
                // Poser la question
                Console.Write(question);
                // Récupérer la réponse
                string reponseString = Console.ReadLine();
                // Convertir
                // Gérer l'erreur de conversion
                try
                {
                    int reponseInt = int.Parse(reponseString);
                    return reponseInt;
                }
                catch
                {
                    Console.WriteLine("ERREUR : Rentrez un nombre valide");
                    Console.WriteLine();
                }
            }
            // return reponseInt;
        }
    }
}
