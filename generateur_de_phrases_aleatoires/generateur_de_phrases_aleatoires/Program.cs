using System;
using System.Collections.Generic;

namespace generateur_de_phrases_aleatoires
{
    class Program
    {
        static string ObtenirElementAleatoire(string[] t) // Pour pouvoir choisir aléatoirement un élément dans chaque tableau
        {
            Random r = new();
            int indexAleatoire = r.Next(t.Length); // Par défaut : entre 0 et le MaxValue
            string valeurAleatoire = t[indexAleatoire];
            return valeurAleatoire;
        }
        static void Main(string[] args)
        {
            string[] sujets = new string[]
            {
                "Le vent",
                "Une fille",
                "Un chapelier",
                "Un soldat",
                "Le boucher",
                "Un malade",
                "Une fugitive",
                "Un lion",
                "La souris",
                "Le vigile",
                "Le combattant",
                "Le pâpe",
                "Le pratiquant"
            };

            string[] verbes = new string[]
            {
                "avale",
                "ingurgite",
                "défonce",
                "dévisage",
                "rencontre",
                "avale",
                "se querelle avec",
                "s'accroche à",
                "démoli",
                "adore",
                "dénonce"
            };

            string[] complements = new string[]
            {
                "une cabane",
                "une pomme",
                "la piscine",
                "une girafe",
                "le soleill",
                "la lune",
                "le chateau",
                "un sorcier",
                "une trêve",
                "un arbre",
                "une souris",
                "une église",
                "Un t-shirt"
            };

            List<string> listePhrases = new();
            int nombreDoublons = 0;
            const int NB_PHRASES_GENEREES = 100;
            // alternative à i-- : while(listePhrases.Count < NB_PHRASES_GENEREES) { for (int i = O; i < NB_PHRASES_GENEREES; i++) {  }... }
            for (int i = 0; i < NB_PHRASES_GENEREES; i++)
            {
                string sujet = ObtenirElementAleatoire(sujets);
                string verbe = ObtenirElementAleatoire(verbes);
                string complement = ObtenirElementAleatoire(complements);
                string phrase = sujet + " " + verbe + " " + complement;
                phrase = phrase.Replace("à le", "au");
                if (!listePhrases.Contains(phrase))
                {
                    listePhrases.Add(phrase);
                }
                else
                {
                    nombreDoublons++;
                    i--;
                }
            }
            foreach (string phrase in listePhrases)
            {
                Console.WriteLine(phrase);
            }
            Console.WriteLine();
            Console.WriteLine("Nombre de phrases uniques : " + listePhrases.Count);
            Console.WriteLine("Nombre de doublons évités : " + nombreDoublons);
            
            // phrases générées dans une liste pour pouvoir les parcourir
            // .Contains(phrase)
            // Console.WriteLine(Doublon);
            // nb_doublons++; // Compter le nombre de doublons
            // à la fin : NB_PHRASES_GENEREES = 10;
        }
    }
}