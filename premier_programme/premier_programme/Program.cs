using System;

namespace premier_programme
{
    class Program
    {
        // Les noms des fonctions commencent par convention par une lettre majuscule
        static string DemanderNom(int numeroDePersonnes)
        {
            // Les noms des variables commencent par convention par une lettre minuscule
            string nomDeLaPersonne = "";
            do
            {
                Console.Write("Personne numéro " + numeroDePersonnes + ", veuillez entrer votre prenom : ");
                nomDeLaPersonne = Console.ReadLine(); // C'est une fonction blocante
                nomDeLaPersonne = nomDeLaPersonne.Trim(); // Fonction qui supprime les espaces avant ou après, bref tous les espaces. => On a fait de la programmation ORIENTEE OBJET
                if (nomDeLaPersonne == "")
                {
                    Console.WriteLine("ERREUR : Veuillez rentrer un nom!");
                }

            } while (nomDeLaPersonne == "");
                // Le mot-clé return permet également de sortir prématurément d'une fonction
                return nomDeLaPersonne;
        }

        // static int age_int = 0; // Variable globale => Pas de valeur retournée au niveau de la fonction DemanderAge()

        static int DemanderAge(string nomDeLaPersonne) // Si on utilise une variable globale, type de valeur de retour int devient => void
        {   // 0, 1, 2, 3, -1, -2, -3,... => int(integer)
            int age_int = 0;

            // Boucle pour empêcher l'utilisateur de rentrer une chaîne vide dans section prenom
            while (age_int <= 0)
            {
                Console.Write(nomDeLaPersonne + ", veuillez entrer votre âge : ");
                string age_str = Console.ReadLine();
                try
                {
                    age_int = int.Parse(age_str);
                    if (age_int == 0)
                    {
                        Console.WriteLine("ERREUR : S'il vous plaît, 0 an ce n'est pas logique !! ");
                    }
                    else if (age_int < 0)
                    {
                        Console.WriteLine("ERREUR : Veuillez rentrer un âge qui ne soit pas négatif !");
                    }
                }
                catch
                {
                    Console.WriteLine("ERREUR : Veillez à rentrer un age valide.");
                }
            }
            return age_int;

        }


        static float DemanderTaille(string nomDeLaPersonne)
        {
            float taille_float = 0;
            while(taille_float == 0 || (taille_float < 0.2 || taille_float > 2.75))
            {
                Console.Write(nomDeLaPersonne + ", veuillez entrer votre taille (en mètre) : ");
                string taille_str = Console.ReadLine();
                try
                {
                    taille_float = float.Parse(taille_str);
                    if (taille_float < 0.2 || taille_float > 2.75)
                    {
                        Console.WriteLine("ERREUR : Entrez une taille raisonnable");
                    }
                }
                catch
                {
                    Console.WriteLine("ERREUR : Veuillez entrer une taille valide");
                }
            }
            return taille_float;
        }

        // float taille = 1.85f; // déclaration d'une variable de type float
        // On assigne une valeur par défaut aux paramètres optionnels
        // Les paramètres optionnels sont toujours mis à la fin pour eviter la confusion dans l'ordre des paramètres
        static void AfficherResultats(string nomDeLaPersonne, int age_int, float taille_float = 0) // Double : nbr réel avec plus de précision
        {
            /*
            if (taille_float == 0)
            {
                Console.WriteLine("ERREUR : La taille est égale à 0");
                return; // En utilisant return : il sort directement de la fonction sans executer le reste
            }
            */

            if (age_int == 1)
            {
                Console.WriteLine();
                Console.WriteLine("Bonjour, vous vous appellez " + nomDeLaPersonne + ". Vous avez " + age_int + " an." + "\n" + 
                "Bientôt, vous aurez " + (age_int + 1) + " ans.");
                Console.WriteLine($"Bonjour, vous vous appellez {nomDeLaPersonne} Vous avez {age_int} an.\nBientôt, vous aurez {(age_int + 1)} ans.");

            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Bonjour, vous vous appellez " + nomDeLaPersonne + ". Vous avez " + age_int + " ans." + "\n" +
                "Bientôt, vous aurez " + (age_int + 1) + " ans.");
                // Une autre synthaxe pour Console.WriteLine cette fois avec une chaîne formatéé précédé de $
                Console.WriteLine($"Bonjour, vous vous appellez {nomDeLaPersonne} Vous avez {age_int} ans.\nBientôt, vous aurez {(age_int + 1)} ans.");
            }
            if (age_int == 1 || age_int == 2)
            {
                Console.WriteLine("Vous êtes un bébé");
            }
            else if (age_int < 10)
            {
                Console.WriteLine("Vous êtes un enfant");
            }
            else if (age_int == 17)
            {
                Console.WriteLine("Vous serez bientôt majeur");
            }
            else if (age_int == 18)
            {
                Console.WriteLine("Vous êtes tout juste majeur");
            }
            else if (age_int >= 12 && age_int < 18)
            {
                Console.WriteLine("Vous êtes un adolescent");
            }
            else if (age_int >= 100)
            {
                Console.WriteLine("Félicitation, vous êtes centenaire");
            }
            else if (age_int >= 60)
            {
                Console.WriteLine("Vous êtes sénior");
            }
            else if (age_int >= 18)
            {
                Console.WriteLine("Vous ête majeur");
            }
            else
            {
                Console.WriteLine("Vous êtes mineur");
            }

            // On rentre dans la boucle uniquement si taille n'a plus sa valeur par défaut/initiale ( != 0) ou si elle est ( > à 0.2 ET < 2.75)
            if (taille_float != 0 || (taille_float < 2.75 && taille_float > 0.2))
            {
                Console.WriteLine("vous mesurez " + taille_float + " m");
            }

            Console.WriteLine();
            Console.WriteLine("---");
            Console.WriteLine();

        }


        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // PROGRAMME PRINCIPAL : Main

            /* Boucle for : // Equivalent à la boucle while mais c'est la synthaxe qui diffère
             * for (int i = 5; i >= 0; i--) // Décrémentation
             * {
             *      Console.WriteLine(i);
             * }
             */

            string nom1 = "";
            var nom2 = ""; // var est une alternative pour créer une variable la difference est que var reconnaît automatiquement le type sans préciser
            while(nom1 == nom2) // Boucle pour éviter l'existence de deux noms identiques
            {
                nom1 = DemanderNom(1);
                nom2 = DemanderNom(2);
                if (nom1 == nom2)
                {
                    Console.WriteLine("ERREUR : Vous avez les mêmes noms, l'un doit être légèrement modifié pour éviter la confusion");
                }
            }
            // string nom1 = "personne1";
            // string nom2 = "personne2";
            int age1 = DemanderAge(nom1);
            int age2 = DemanderAge(nom2); // Ajouter une ligne vide pour plus de visibilité du code
            // DemanderAge(); // On ne peut qu'appeller une fonction qui n'a pas de valeur de retour
            float taille1 = DemanderTaille(nom1);
            float taille2 = DemanderTaille(nom2);
            AfficherResultats(nom1, age1, taille1); // Avec une variable globale : le nom de age_int n'a pas besoin d'être modifié
            AfficherResultats(nom2, age2);

            /*
            // Les noms des constantes sont par convention écrits tout en majuscule et les mots qui le constituent sont séparés par un underscore -> _
            const int NB_PERSONNES = 3;
            
            for(int i = 1; i <= NB_PERSONNES; i++)
            {
                string nom = "personne_" + i;
                int age = DemanderAge(nom);
                double taille = DemanderTaille(nom);
                AfficherResultats(nom, age, taille);
            }

            // une alternative à la boucle for définie ci-dessus
            int i = 1;
            const int NB_PERSONNES = 3;
            while(i <= NB_PERSONNES)
            {
                ...
            }
            // Déduction personnelle : 
            // On peut remplacer la boucle for par while à tous les coups, mais rarement while par for.

            */

        }
    }
}

/*

int i = 0;
// a != b => a est différent de b ?
while (i < 10)
{
    Console.WriteLine("Valeur de i : " + i);
    i = i + 1; // incrémentation ; i++ : incrémente de 1 ; i += 2 : incrémente de 2 etc...
}

Console.WriteLine("\nFin de la boucle, valeur de i : " + i);
*/