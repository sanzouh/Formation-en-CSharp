using System; // cw
using System.IO; // File
using System.Collections.Generic; // Collections
using System.Text; // StringBuilder

namespace programme_fichiers
{
    class Program
    {
        static void Main(string[] arg)
        {
            //string path = Environment.GetFolderPath(Environment.SpecialFolder.Personal); // Si le chemin n'est pas spécifié, il crée le fichier dans le même répertoire contenant que le programme
            string path = "out";

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string fileName = "monFichier.txt"; // @ : pour dire de ne pas prendre l'\ dans une chaîne comme une séquence d'echappement mais juste comme le caractère \
            //string fileName2 = "monFichier2.txt";



            // c:\User\... : Windows
            // /User/... : Mac & Linux
            string pathAndFile = Path.Combine(path, fileName);
            //string pathAndFile2 = Path.Combine(path, fileName2);


            Console.WriteLine("FICHIER : " + pathAndFile); // Trace

            if (File.Exists(pathAndFile))
            {
                Console.WriteLine("Le fichier existe déjà, on va écraser son contenu");
            }
            else
            {
                Console.WriteLine("Le fichier n'existe pas, on va le créer");
            }

            /*List<string> noms = new()
            {
                "Jean",
                "Paul",
                "Martin"
            };*/

            // string est un objet immutable qui est fixe. Avec l'opération += sur un string, il ne concatène pas au string mais réalloue de l'espace mémoire et répète le processus depuis le début et recrée tout de zéro à chaque tour de boucle, c'est ce qui cause la lenteur de l'execution du programme
            //-> Problème de gestion de mémoire : utilisation d' / Passage par un objet mutable : StringBuilder : Alloue un gros bloc de mémoire et évite de refairer des allocations à chaque tour de boucle

            StringBuilder texte = new();
            int nbLignes = 10000000;

            //---------------------------------------------------
            /*DateTime t1 = DateTime.Now;

            Console.Write("Préparation des données... ");
            for (int i = 1; i <= nbLignes; i++)
            {
                texte.Append("Ligne " + i + "\n");
            }
            Console.WriteLine("OK");

            Console.Write("Ecriture des données... ");
            File.WriteAllText(pathAndFile, texte.ToString()); // Permet de créer un fichier dans le même répertoire que le programme et si reexecuté après création il vient réecraser le contenu du fichier
            Console.WriteLine("OK");

            DateTime t2 = DateTime.Now;
            double diff = (int)((t2 - t1).TotalMilliseconds);
            Console.WriteLine("Temps total d'execution du programme (ms) : " + diff);*/
            //-----------------------------------------------------------------------

            DateTime t1 = DateTime.Now;

            Console.Write("Ecriture des données... ");
            using (StreamWriter writeStream = File.CreateText(pathAndFile)) // Il est mieux de délimiter l'utilisation de certains objets (tel que Stream) en utilisant : "using" pour pouvoir liberer de l'espace après utilisation
            {
                for (int i = 1; i <= nbLignes; i++)
                {
                    writeStream.Write("Ligne " + i + "\n"); // On écrit une ligne dans le fichier directement(rajout de lignes)
                }
            } // stream = flux pour générer les données et les écrire dans le fichier à la volée, pas besoin de tout stocker en mémoire 
            Console.WriteLine("OK");

            DateTime t2 = DateTime.Now;
            double diff = (int)((t2 - t1).TotalMilliseconds);
            Console.WriteLine("Temps total d'execution du processus (ms) : " + diff);


            // Lecture d'un fichier avec Stream : 
            using (StreamReader readStream = File.OpenText(pathAndFile)) // Il est mieux de délimiter l'utilisation de certains objets (tel que Stream) en utilisant : "using" pour pouvoir liberer de l'espace après utilisation
            {
                //while (true)
                //{
                //    var line = readStream.ReadLine();
                //    if(line == null)
                //    {
                //        break;
                //    }
                //    Console.WriteLine(line);
                //}
                string? line;
                while ((line = readStream.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }

            // File.AppendAllText(fileName, "Je rajoute ce texte."); // Concatène
            // File.WriteAllLines(pathAndFile, noms); // WriteAllLines : similaire au WriteAllText mais on va ecrire une collection de string (tableaux de string, liste de string, ...) et non simplement du texte. On passe la collection en argument à la fonction WriteAllLines
            // Les fonctions asynchrones permettent de libérer le programme pour par exemple afficher une barre de progression au fur et à mesure qu'elles écrivent du contenu dans le fichier
            /*try
            {
                // Pour provoquer artificiellement une exception : la division par 0 est impossible
                // int a = 1;
                // a = 1 / 0;
                // string resultat = File.ReadAllText(pathAndFile); // Retourne le contenu du tableau (dans le cas d'une collection) sur une seule ligne séparée par un \r\n : retour à la ligne qui marche à tous les coups sur tout type de système d'exploitation
                string[] resultat = File.ReadAllLines(pathAndFile);
                for (int i = 0; i < resultat.Length; i++)
                {
                    Console.WriteLine(resultat[i]);
                }
            }
            catch(FileNotFoundException ex)
            {
                Console.WriteLine("Erreur : ce fichier n'existe pas. (" + ex.Message + ")");
            }
            catch
            {
                Console.WriteLine("Une erreur inconnue est survenue.");
            }*/

            // File.Copy(pathAndFile, pathAndFile2);
            // File.Delete(pathAndFile2);
            //File.Move(pathAndFile, pathAndFile2); // Renommer (en restant dans le même répertoire) ou déplacer dans un autre répertoire avec un nouveau nom

        }
    }

}