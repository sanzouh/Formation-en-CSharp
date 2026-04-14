using System;

namespace jeu_de_maths
{
    class Program
    {
        // Définition d'un nouveau type qu'on pourra utiliser dans le programme
        enum Operateurs
        {
            ADDITION = 0,
            MULTIPLICATION = 1,
            SOUSTRACTION = 2,
        }


        static bool PoserQuestion(int NOMBRE_MIN, int NOMBRE_MAX)
        {
            // int reponseInt = 0; // Est non adéquate car 0 est une réponse valide.
            // bool reponseValide = false;
            while(true) // On peut également utiliser : while(!reponseValide) ou reponseValide == false
            {
                Random r = new();
                int a = r.Next(NOMBRE_MIN, NOMBRE_MAX + 1);
                int b = r.Next(NOMBRE_MIN, NOMBRE_MAX + 1);
                Operateurs o = (Operateurs)r.Next(0, 3); // (Operateurs) : c'est une conversion directe de int vers enum; il n'y a pas de conversion directe de string vers int
                // 0 : Addition; 1 : Multiplication; 2 : SOUSTRACTION; 3 : Exclusif(exclu)
                
                // Pour eviter des doublons de codes dans le bloc if, on fait un passage par variable : 
                int reponseAttendue;

                switch (o) // o : La valeur qu'on veut analyser
                {
                    case Operateurs.ADDITION: // case est l'equivalent de (...) == ...
                        Console.Write($"{a} + {b} = ");
                        reponseAttendue = a + b;
                        break; // Pour sortir du bloc de code dans lequel il se trouve
                    case Operateurs.MULTIPLICATION:
                        Console.Write($"{a} x {b} = ");
                        reponseAttendue = a * b;
                        break;
                    case Operateurs.SOUSTRACTION:
                        Console.Write($"{a} - {b} = ");
                        reponseAttendue = a - b;
                        break;
                    default:
                        // Cas inconnu
                        Console.WriteLine("ERREUR : Opérateur inconnu.");
                        return false;
                }

                /*
                // Une alternative à switch case

                if (o == Operateurs.ADDITION)
                {
                    Console.Write($"{a} + {b} = ");
                    reponseAttendue = a + b;
                }
                else if (o == Operateurs.MULTIPLICATION)
                {
                    Console.Write($"{a} x {b} = ");
                    reponseAttendue = a * b;
                }
                else if (o == Operateurs.SOUSTRACTION)
                {
                    Console.Write($"{a} - {b} = ");
                    reponseAttendue = a - b;
                }
                else
                {
                    // Cas inconnu
                    Console.WriteLine("ERREUR : Opérateur inconnu.");
                    return false;
                }
                */

                // Console.Write($"{a} + {b} = ");
                // Console.WriteLine(a + " + " + b + " = ");
                string reponse = Console.ReadLine();
                try
                {
                    int reponseInt = int.Parse(reponse);
                    // reponseValide = true;
                    if (reponseInt == reponseAttendue)
                    {
                        return true;
                    }
                    // return false; // Pas besoin d'ecrire else car on tombera forcément dans return false si la condition au dessus n'est pas remplie
                    else
                    {
                        return false;
                    }
                }
                catch
                {
                    Console.WriteLine();
                    Console.WriteLine("AVERTISSEMENT : Vous avez rentré un nombre invalide");
                    Console.WriteLine();
                }
            }
            // reponseInt
        }


        static void Main(string[] args)
        {
            // 5 + 2 = ?
            const int MIN = 0;
            const int MAX = 10;
            const int NOMBRE_QUESTIONS = 5;

            int j = 0;
            // for(int i = NOMBRE_QUESTIONS; i > 0; i--)
            for(int i = 0; i < NOMBRE_QUESTIONS; i++)
            {
                Console.WriteLine("Question n° " + (i+1) + "/" + NOMBRE_QUESTIONS);
                bool reponseUtilisateur = PoserQuestion(MIN, MAX);
                if (reponseUtilisateur)
                {
                    Console.WriteLine("-> Bonne réponse");
                    j++;
                }
                else
                {
                    Console.WriteLine("-> Mauvaise réponse");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Score : " + j + "/" + NOMBRE_QUESTIONS);
            if (j == NOMBRE_QUESTIONS)
            {
                Console.WriteLine("Vous êtes doué(e) ! ");
            }
            else if(j == 0)
            {
                Console.WriteLine("Veuillez vous remettre en question. ");
            }
            else if(j > (NOMBRE_QUESTIONS/2))
            // ex: 5/2 = 2.5 si stocké dans var int, arrondi à 2(moyenne basse)
            {
                Console.WriteLine("Pas mal ! ");
            }
            else
            {
                Console.WriteLine("Vous avez encore du chemin à faire. ");
            }
            Console.WriteLine();
        }
    }
}