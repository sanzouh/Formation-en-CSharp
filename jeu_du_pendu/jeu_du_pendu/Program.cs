using System;
using asciiArt;

namespace jeu_du_pendu
{
    class Program
    {
        // Chaque méthode/fonction a son propre rôle et ne peuvent en aucun outrepasser leur fonction d'origine pour assurer l'indépendance de chaque fonction (modulaire) : La base d'un programme structuré

        static void AfficherMot(string mot, List<char> lettres) // lettre : liste des lettres que l'utilisateur a trouvé
        {
            // E _ E _ _ _ _ _
            var underscore = "_";
            for (int i = 0; i < mot.Length; i++)
            {
                char lettre = mot[i]; // Passage par variable pour plus de visibilité et eviter les bug par la même occasion
                if (lettres.Contains(lettre))
                {
                    Console.Write(lettre + " ");
                }
                else
                {
                    Console.Write(underscore + " ");
                }
            }
            Console.WriteLine();
            Console.WriteLine();
        }

        static bool ToutesLettresDevinees(string mot, List<char> lettres)
        {
            // True : toutes les lettres ont été trouvées -> gagné
            // False : on n'a pas encore tout trouvé
            foreach(char lettre in lettres)
            {
                mot = mot.Replace(lettre.ToString(), "");
            }
            if (mot == "")
            {
                return true;
            }
            return false;
        }

        static char DemanderUneLettre(string message = "Veuillez rentrer une lettre : ") // Paramètre optionnel
        {
            // Rentrez une lettre
            Console.Write(message);
            string reponse = Console.ReadLine();// Console.Read : retourne un seul caractère (le premier) mais l'utilisateur peut en rentrer plusieurs
            if (reponse.Trim().Length == 1)
            {
                // return -> majuscules (ToUpper)
                reponse = reponse.ToUpper();
                return reponse[0]; // reponse[0] est un char
            }
            else
            {
                // ERREUR : Vous devez rentrer une seule lettre
                Console.WriteLine("ERREUR: Vous devez rentrer une lettre");
                Console.WriteLine();
                return DemanderUneLettre();
            }
        }

        static void DevinerMot(string mot)
        {
            // _ _ _ _ _ _ _ _
            // E _ _ _ E _ _ E
            List<char> lettresDevinees = new();
            List<char> lettresErronees = new();
            const int NOMBRE_DE_VIES = 6;
            int viesRestantes = NOMBRE_DE_VIES;

            while (viesRestantes > 0)
            {
                // Affiche le dessin du pendu
                Console.WriteLine(Ascii.PENDU[NOMBRE_DE_VIES - viesRestantes]); // car viesRestantes décrémente donc ça nous permet d'avoir un index positif adapté au tableau PENDU
                Console.WriteLine();

                // Affiche le mot en tirets
                AfficherMot(mot, lettresDevinees);
                Console.WriteLine();

                // DemanderUneLettre
                char lettre = DemanderUneLettre();

                // Permet de nettoyer l'écran
                Console.Clear();
                
                if (mot.Contains(lettre))
                {
                    Console.WriteLine("Cette lettre est dans le mot");
                    lettresDevinees.Add(lettre);
                    
                    if (ToutesLettresDevinees(mot, lettresDevinees))
                    {
                        // Gagné
                        // break;
                        Console.WriteLine(Ascii.PENDU[NOMBRE_DE_VIES - viesRestantes]);
                        AfficherMot(mot, lettresDevinees);
                        Console.WriteLine();
                        Console.WriteLine("Vous avez gagné !");
                        return;
                    }
                }
                else
                {
                    if (!lettresErronees.Contains(lettre))
                    {
                        viesRestantes--;
                        lettresErronees.Add(lettre);
                    }
                    Console.WriteLine("Nombre de vies restantes : " + viesRestantes);
                    Console.WriteLine();
                }

                if (lettresErronees.Count > 0) // (viesRestantes != NOMBRE_DE_VIES)
                {
                    // Sépare les éléments de la collection mis en 2ème argument par le séparateur mis en 1er argument
                    Console.WriteLine("Le mot ne contient pas la/les lettre(s) : " + String.Join(", ", lettresErronees));
                }

                if (viesRestantes == 0)
                {
                    Console.WriteLine(Ascii.PENDU[NOMBRE_DE_VIES - viesRestantes]);
                    Console.Write("Vous avez perdu, le mot était : " + mot);
                }
                Console.WriteLine();
                /*
                else
                {
                    AfficherMot(mot, lettresDevinees);
                    Console.WriteLine();

                    Console.WriteLine("Vous avez gagné");
                }
                */

                // AfficherMot(mot, lettresDevinees); // Le projet ne contiendra que des MAJUSCULES 'e' != 'E'
            }
        }

        static string[] ChargerLesMots(string nomFichier) // Fonction pour charger les mots depuis un fichier externe
        {
            // On a copié le fichier dans la sortie (on a juste a donner le nom); dans le cas contraire, il faudrait préciser le chemin complet pour acceder au fichier (path)
            try
            {
                return File.ReadAllLines(nomFichier);
            }
            catch (Exception ex) // Pour connaître la nature de l'exception pour pouvoir customiser le message d'erreur 
            {
                Console.WriteLine("ERREUR de lecture du fichier " + nomFichier + " (" + ex.Message + ")"); // Le message d'erreur de l'exception
            }
            return null; // Retourne un résultat nul
        }

        static bool ChoixDeRejouer()
        {
            // Voulez-vous rejouer ? (o/n)
            char choix = DemanderUneLettre("Voulez-vous rejouer ? (o/n) : ");
            if(choix == 'O')
            {
                return true;
            }
            else if(choix == 'N')
            {
                return false;
            }
            else
            {
                Console.WriteLine("ERREUR : Vous avez rentré la mauvaise lettre");
                return ChoixDeRejouer();
            }
        }

        static void Main(string[] args)
        {
            Random r = new();
            string[] mots = ChargerLesMots("mots.txt");
            if (mots != null)
            {
                while (true)
                {
                    int i = r.Next(mots.Length);

                    string mot = mots[i].Trim().ToUpper(); // Pour enlever les espaces et mettre en majuscule pour la sûreté du programme

                    DevinerMot(mot);

                    ChoixDeRejouer();

                    if (!ChoixDeRejouer())
                    {
                        break;
                    }
                    Console.Clear();
                }
                Console.WriteLine("Merci et à bientôt.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("La liste de mots est vide");
            }
        }
    }
}