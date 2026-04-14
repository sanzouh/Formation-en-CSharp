using System;
using FormationCS;

namespace generateur_mot_de_passe
{
    class Program
    {

        static void Main(string[] args)
        {
            /*
             *  // Le caractère char : 
            string chaine = "ABCD";
            // char caractère = 'A'; // Simple guillemet pour les variables de type char(caractères)
            char caractere = chaine[1]; // chaine[] est de type char
            chaine += caractere; // On peut concaténer une chaîne avec un caractère du coup il y aura conversion implicite de char en string
            // Console.WriteLine((int)caractere); // un char est convertible en int car char est codé sur 8 bits -> 0 - 255 (ascii table)
            string a = "";
            // Utilisable pour générer automatiquement l'alphabet
            for (int numeroChar = 65; numeroChar < 65 + 26; numeroChar++)
            {
                // Console.WriteLine((char)numeroChar); // Conversion de int(décimal) vers char // Affiche les caractères A-Z à partir de leurs numéros(int)
                a += (char)numeroChar; // Concaténation
            }
            Console.WriteLine(a);
            return;
            */


            const int NOMBRE_MOT_DE_PASSE = 10;

            // 1 - Demander la longueur du mot de passe (DemanderNombre) int longueur_mot_de_passe = ...
            int longueurMotDePasse = Outils.DemanderNombrePositifNonNul("Longueur du mot de passe : ");

            // Vous voulez un mot de passe avec : 
            // 1 - Uniquement des caractères en minuscule
            // 2 - Des caractères minuscules et majuscules
            // 3 - Des caractères et des chiffres
            // 4 - Caractères, chiffres et caractères spéciaux

            // Poser la question
            Console.WriteLine();
            int choixAlphabet = Outils.DemanderNombreEntre("Vous voulez un mot de passe avec : \n" +
                "1 - Uniquement des caractères en minuscule\n" +
                "2 - Des caractères minuscules et majuscules\n" +
                "3 - Des caractères et des chiffres\n" +
                "4 - Caractères, chiffres et caractères spéciaux\n" +
                "Votre choix : ", 1, 4, "Rentrez un putain de bon nombre");


            // 2 - Alphabet "abcd1234"
            // 3 - Comment choisir un caractère aléatoire

            string minuscules = "abcdefghijklmnopqrstuvwxyz"; // La chaîne commence à l'index 0
            string majuscules = minuscules.ToUpper();
            string chiffres = "0123456789";
            string caracteresSpeciaux = "&#-+";
            string alphabet;
            string motDePasse = "";

            // En fonction du choix alphabet

            // Cas exceptionnel : On peut supprimer les accolades dans le bloc if,...,else uniquement si chaque condition ne contient qu'une seule ligne
            // La ligne de code en dessous de bloc ne fera plus parti du bloc même si il est correctement indenté (une ligne par condition est pris en compte)
            // Les tabulations ne sont pas pris en compte en C#
            if (choixAlphabet == 1)
                alphabet = minuscules;
            else if (choixAlphabet == 2)
                alphabet = minuscules + majuscules;
            else if (choixAlphabet == 3)
                alphabet = minuscules + majuscules + chiffres;
            else
                alphabet = minuscules + majuscules + chiffres + caracteresSpeciaux;

            
            int longueurAlphabet = alphabet.Length; // Longueur de la chaîne
            Random r = new();


            // 4 - Générer le mot de passe

            // Boucler longueurMotDePasse fois : 

            /*
             * // Ma version : 
            int i = 0;
            while (i != longueurMotDePasse)
            {
                int index = r.Next(0, longueurAlphabet);
                motDePasse += alphabet[index];
                i = motDePasse.Length; // incrémentation
            }
            Console.WriteLine("Mot de passe généré : " + motDePasse);
            */

            // Sa version : 
            for(int j = 0; j < NOMBRE_MOT_DE_PASSE; j++)
            {
                motDePasse = ""; // Réinitialisation de motDePasse pour pouvoir générer un nouveau mdp. Sinon concaténation de tous les mdp générés à chaque passage dans la boucle
                for (int i = 0; i < longueurMotDePasse; i++)
                {
                    int index = r.Next(0, longueurAlphabet); // rand.Next(min, max) avec max : exclusif
                    motDePasse += alphabet[index];
                }
                Console.WriteLine("Mot de passe généré : " + motDePasse);
            }



            // Console.WriteLine(alphabet[0]); // Affiche le premier caractère de la chaîne
            // Console.WriteLine(alphabet[l-1]); // Affiche le dernier caractère de la chaîne
            // Console.WriteLine(alphabet[index]); // Affiche aléatoirement les caractères contenus dans la chaîne un par un


            // 5 - Améliorations : choix alphabet
                // Bien éspacer le code
                // Personnaliser les messages d'erreurs
                // Le caractère char
        }
    }
}