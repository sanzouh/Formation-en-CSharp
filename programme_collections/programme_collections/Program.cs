using System; // Console.WriteLine, ...etc
using System.Collections; // ArrayList
using System.Collections.Generic; // Directives de préprocesseurs pour l'objet List
using System.Linq; // Linq

namespace programme_collections
{
    class Program
    {
        static int SommeTableau(int[] t)
        {
            int somme = 0;
            for (int i = 0; i < t.Length; i++)
            {
                somme += t[i];
            }
            return somme;
        }

        static void Tableaux()
        {
            /*
             * // Les tableaux : 
             * // À retenir : Les tableaux ont une taille fixe contrairement aux listes, une fois définie, elle ne changera plus
             * // Tous les éléments du tableau non définis seront initialisés à 0 par défaut
            
            int[] tab = new int[5]; // new : pour allouer de la mémoire(pour 5 éléments de type int)
            // Pour accéder aux éléments du tableau et y stocker des données : 
            tab[0] = 1;
            tab[1] = 6;
            tab[2] = 3;
            // tab[2]++; // Peuvent se comporter comme les variables
            tab[3] = 2;
            tab[4] = 5;
            // Console.WriteLine(tab[5]); // Affiche une exception(erreur) : index out of range, on dit qu'on jardine qd on affiche une valeur au delas des capacités du tableau
            */

            // Autre synthaxe pour déclarer un tableau (plus concise et il calcul automatiquement le nombre d'éléments du tab pour définir sa taille) : 
            // int[] tab = { 1, 6, 3, 2, 5 }; // Cette synthaxe ne fonctionne qu'à l'initialisation et ne peut en aucun cas être utilisé pour réaffecter de nouvelles valeurs à un tableau
            // tab[3] = 10; // Mais on peut modifier la valeur des éléments déjà existants


            /*
             * // Tableau de type string[] : 
            string[] tab = new string[] { "Rabe", "Rakoto", "Sebastian" };
            string premierNom = tab[0];
            Console.WriteLine(premierNom[0]);
            Console.WriteLine(tab[1][0]); // 1er [] : l'index de l'élément contenu dans le tableau, 2e [] : l'index du caractère dans la chaîne à afficher
            Console.WriteLine(tab[2][0]);
            */


            /*
            // Pour afficher tous les éléments du tableau : 
            for(int i = 0; i < tab.Length; i++) // tab.Length : récupère le nombre total d'éléments dans le tableau
            {
                Console.WriteLine(tab[i]);
            }
            // Console.WriteLine("Somme : " + SommeTableau(tab)); // On affiche directement l'appel de la fonction SommeTableau avec son argument (tab)
            */

            // Exercice sur les tableaux : 
            // int[] tab = { 100, 20, 45, 72, 30 };
            // AfficherTableau(tab);

            /*
            // Tableau avec des valeurs définies aléatoirement
            const int TAILLE_TABLEAU = 20;
            Random r = new();
            int[] tab = new int[TAILLE_TABLEAU];
            // int[] tab = new int[] { 4, 2, 6, 5 };

            
            for (int i = 0; i < TAILLE_TABLEAU; i++)
            {
                tab[i] = r.Next(101); // int Random.Next(int MaxValue)
            }
            AfficherTableau(tab);
            AfficherValeurMinimale(tab);
            AfficherValeurMaximale(tab);
            */

        }

        static void AfficherTableau(int[] t)
        {
            for(int i = t.Length - 1; i >= 0 ; i--) // for(int i = 0; i < t.Length; i++)
            {
                Console.WriteLine("[" + i + "] " + t[i]);
            }
        }

        static void AfficherValeurMaximale(int[] t)
        {
            int max = t[0];
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] > max)
                {
                    max = t[i];
                }
            }
            Console.WriteLine("La valeur maximale est : " + max);
            // La valeur maximale est : xx
        }

        static void AfficherValeurMinimale(int[] t)
        {
            int min = t[0];
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] < min)
                {
                    min = t[i];
                }
            }
            Console.WriteLine("La valeur minimale est : " + min);
            // La valeur minimale est : xx
        }

        static void AfficherElementsCommuns(List<string> l1, List<string> l2)
        {
            Console.WriteLine("Le(s) élément(s) en commun(s) est(sont) : ");
            for(int i = 0; i < l1.Count; i++)
            {
                // string nom1 = l1[i];
                if (l2.Contains(l1[i])) // l2.Contains(nom1)
                {
                    Console.WriteLine("_ " + l1[i]); // nom1
                }
                // On pourrait refaire une boucle for pour parcourir la liste l2 au lieu de Contains() : 
                /*
                for (int j = 0; j < l2.Count; j++)
                {
                    if (l1[i] == l2[j])
                    {
                        Console.WriteLine(l2[j]);
                    }
                }
                */
            }
        }

        static void Listes()
        {
            System.Collections.Generic.List<string> noms1 = new() { "Paul", "Jean", "Pierre", "Emilie", "Martin" };
            System.Collections.Generic.List<string> noms2 = new() { "Sophie", "Jean", "Martin", "Toto" };
            // Jean, Martin
            // .Contains()

            AfficherElementsCommuns(noms1, noms2);

            /*
            List<int> liste = new List<int>(); // Taille indéfinie car elle s'adapte automatiquement 
            liste.Add(2);
            liste.Add(6);
            liste.Add(4);
            liste.Add(4);
            liste.Add(4);
            liste[2]++;
            liste.Remove(2); // Supprime le premier occurence du nombre mis en argument si il existe dans la liste
            // L'ordre de la liste est altéré après l'utilisation de la fonction Remove() -> si y a une boucle => boucler à partir de la fin
            liste.RemoveAt(0); // Supprime l'élément de la liste à l'index mis en argument
            AfficherListe(liste);
            */

            // Autres synthaxes de déclaration d'une liste : 
            // List<string> noms = new();
            // var noms = new List<string>();
            // List<string> noms = new List<string>();

            /*
            var noms = new List<string>() { "Jean", "Paul" }; // Déclaration + assignation de valeurs
            while (true)
            {
                Console.Write("Rentrez un nom (ENTER pour finir) : ");
                string nom = Console.ReadLine();
                if (nom == "")
                {
                    break;
                }
                if (noms.Contains(nom)) // Parcours la liste pour trouver une correspondance avec l'argument parmis les éléments de la liste et retourne un bool : true : trouvé; false : non trouvé
                {
                    Console.WriteLine("Vous avez déjà rentré ce nom");
                }
                else
                {
                    noms.Add(nom);
                }
            }
            */

            // AfficherListe(noms.GetRange(0, 3)); // Affiche uniquement les éléments de la liste compris dans la plage de valeur entre l'index (min, max) où max est exclusif
            // List<string> lesPremiersNoms = noms.GetRange(0, 3); // GetRanger(min, max) : Séléctionne une partie de la liste
            // Console.WriteLine(lesPremiersNoms);

            /*
            // Supprimer tous les noms qui terminent par "e"
            for (int i = noms.Count - 1; i >= 0; i--)
            {
                /*
                 * // Ou : 
                string nom = noms[i];
                int longueurChaine = noms[i].Length;
                if (nom[longueurChaine - 1] == 'e') {;}
                nom[longueurChaine - 1] retourne un char -> utilisation de ''
                */
                
                /*
                // [noms[1].Length - 1] est remplaçable par [^1]
                if (noms[i][noms[i].Length - 1] == 'e')
                {
                    noms.RemoveAt(i);
                }
                */

                /*
                 * // Attention!! : 
                 * // il faut utiliser une boucle décrémentée i-- lorsqu'on utilise RemoveAt() pour eviter un bug d'index : 
                // for (int i = 0; i < noms.Count; i++)
                // count = 3;
                // O        1       2
                // Paul, Emilie, Sophie
                // i = 1 -> RemoveAt(1)
                // 0        1
                // Paul, Sophie
                // Count = 2;
                // i++ = 2 
                // i = 2 : On sort de la boucle et Sophie n'est pas supprimée
                
                
                for (int i = noms.Count - 1; i >= 0; i--)
                // count = 3;
                // O        1       2
                // Paul, Emilie, Sophie
                // i = 2 -> RemoveAt(2)
                // 0        1
                // Paul, Emilie
                // Count = 2;
                // i = 1 -> RemoveAt(1)
                // 0
                // Paul
                // i = 0, Count = 1;
                // => Tout s'est déroulé comme prévu
                */

            /*
            }
            AfficherListe(noms);
            */
        }

        static void AfficherListe(List<string> l, bool ordreDescendant = false)
        {
            if (!ordreDescendant)
            {
                for (int i = 0; i < l.Count; i++)
                {
                    Console.WriteLine(l[i]);
                }
            }
            else
            {
                for (int i = l.Count - 1; i >= 0; i--)
                {
                    Console.WriteLine(l[i]);
                }
            }
            /*
             * // Le nom le plus long
             * // Ma version : 
            string nomLePlusLong = l[0];
            int nombreCaracteresMax = l[0].Length;
            for (int i = 0; i < l.Count; i++)
            {
                if (nombreCaracteresMax < l[i].Length)
                {
                    nombreCaracteresMax = l[i].Length;
                    nomLePlusLong = l[i];
                }
            }
            Console.WriteLine("Le nom le plus long est : " + nomLePlusLong);
            */

                // Sa version : 
                string nomLePlusLong = "";
            // int longueurMax = 0;
            for (int i = l.Count - 1; i >= 0; i--)
            {
                string nom = l[i];
                if (nom.Length > nomLePlusLong.Length) // (nom.Length > longueurMax)
                {
                    // longueurMax = nom.Length;
                    nomLePlusLong = nom;
                }
            }
            Console.WriteLine("Le nom le plus long est : " + nomLePlusLong);
        }

        static void ArrayList()
        {

            System.Collections.ArrayList al = new();
            // ArrayList al = new ArrayList();
            // ArrayList est un objet qui n'est pas strictement typé
            // L'ArrayList est rarement utilisé, c'est déconseillé car mixer les types n'est pas une bonne pratique en programmation, c'est souvent une source de confusion donc de bug qui sera difficile à gérer
            al.Add("Toto"); // Nom
            al.Add(49); // Âge
            al.Add(true); // Homme/Femme
            
            /*
             * // Autre synthaxe d'une déclaration d'ArrayList + assignation sans passer par la fonction .Add()
            System.Collections.ArrayList al = new()
            {
                "Toto", // Nom
                49, // Âge
                true // Homme/Femme
            };
            */

            // al retourne un élément de type object : string nom = al[0]; est donc invalide sauf en cas de conversion forcée
            // string nom = (string)al[0]; // On appelle cette conversion explicite : cast
            // Autre alternatives : 
            // var nom = al[0];
            // Avec object, on n'a pas accès à toutes les possibilités des types
            object nom = al[0];
            // var age = al[1];
            // En cas d'utilisation de i++ (age++), utilisation de cast (int) requis : 
            // int age = (int)al[1];
            var age = (int)al[1]; // Cast
            age++;
            // L'utilisation de ArrayList est dangereuse, dès qu'on change l'ordre des éléments, on aura potentiellement un bug
            for (int i = 0; i < al.Count; i++)
            {
                Console.WriteLine(al[i]);
            }
            Console.WriteLine("Le nom de la personne est : " + nom);
            Console.WriteLine("L'âge prochain de la personne est : " + age);
        }

        static void ListesDeListes()
        {
            // France : Paris, Toulouse, Nice, Bordeaux, Lille
            // Etats-Unis : New-York, Chicago, Los Angeles, San Francisco
            // Espagne : Madrid, Barcelone, Séville
            // Italie : Venise, Florence, Milan, Pise
            /*
            var villes = new List<String>();
            villes.Add("France : Paris, Toulouse, Nice, Bordeaux, Lilles");
            villes.Add("Etats-Unis : New-York, Chicago, Los Angeles, San Francisco");
            villes.Add("Espagne : Madrid, Barcelone, Séville");
            villes.Add("Italie : Venise, Florence, Milan, Pise");
            AfficherListe(villes);
            */

            // Le 1er élément va être le nom du pays
            // l'utilisation de différents variables pays comme france, espagne n'est pas judicieux car elles seront difficiles à afficher avec une seule instruction et elles sont inutiles car on ne peut pas les afficher avec une boucle, cw(pays[i]), on ne peut afficher que leurs contenus qui sont des listes également
            /*
             * // Ma version : passage par variables : à déconseiller
            List<string> france = new() { "France", "Paris", "Toulouse", "Nice", "Bordeaux", "Lilles" };
            List<string> etatsUnis = new() { "Etats-Unis", "New-York", "Chicago", "Los Angeles", "San Francisco" };
            List<string> espagne = new() { "Espagne", "Madrid", "Barcelone", "Séville" };
            List<string> italie = new() { "Italie", "Venise", "Florence", "Milan", "Pise", "Rome" };
            italie.Add("Turin"); // Ajoute un objet À LA FIN de la liste;
            List<List<string>> pays = new List<List<string>>() { france, etatsUnis, espagne, italie };
            */

            /*
            List<List<string>> pays = new();
            // pays.Add(france); // On ne va pas passer par une variable france, etatsUnis,... on les mettra en 1er élément de la liste imbriquée, comme ça, ils pourront être affichés
            pays.Add(new List<string> { "France", "Paris", "Toulouse", "Nice", "Bordeaux", "Lilles" });
            pays.Add(new List<string> { "Etats-Unis", "New-York", "Chicago", "Los Angeles", "San Francisco" });
            pays.Add(new List<string> { "Espagne", "Madrid", "Barcelone", "Séville" });
            pays.Add(new List<string> { "Italie", "Venise", "Florence", "Milan", "Pise", "Rome" });            List<List<string>> pays = new();
            */

            // List<List<string>> pays = new List<List<string>>();
            List<List<string>> pays = new()
            {
                new List<string> { "France", "Paris", "Toulouse", "Nice", "Bordeaux", "Lilles" },
                new List<string> { "Etats-Unis", "New-York", "Chicago", "Los Angeles", "San Francisco" },
                new List<string> { "Espagne", "Madrid", "Barcelone", "Séville" },
                new List<string> { "Italie", "Venise", "Florence", "Milan", "Pise", "Rome" }
            };

            for (int i = 0; i < pays.Count; i++)
            {
                var p = pays[i]; // p récupère une valeur de type List<string>
                /*
                 * // Pour n'afficher que les villes de la France : 
                if (p[0] == "France")
                {
                    Console.WriteLine(p[0] + " : " + (p.Count - 1) + " villes");
                    for (int j = 1; j < p.Count; j++)
                    {
                        Console.WriteLine("  " + p[j]);
                    }
                }
                */
                Console.WriteLine(p[0] + " : " + (p.Count - 1) + " villes"); // p[0] : pays[i][0]; p.Count : pays[i].Count
                for (int j = 1; j < p.Count; j++)
                {
                    // Affiche la liste des villes
                    Console.WriteLine("  " + p[j]); // p[j] : pays[i][j]
                }
            }
        }

        static void Dictionnaire()
        {
            string personneAChercher = "Safidy";
            // Dictionary
            // il fonctionne par une association : Clef -> Valeur, la clef est comme un index
            // Nom -> Numero de téléphone; Nom : la clef pour identifier la personne dans le dictionnaire pour pouvoir faire des recherches directes, Num tel : la valeur
            // Dictionary<string, string> d = new Dictionary<string, string>();
            // Idéal comme algorithme de recherche : le dictionnaire car on aura tjr un accès direct peu importe le nombre de données
            // var d = new Dictionary<string, string>(); // 1er string : pour le Nom; 2e string : pour le num tel en cas d'utilisation de car spéciaux // var pour alléger la synthaxe
            Dictionary<string, string> d = new();
            d.Add("Santa", "0344114066");
            d.Add("Tsianto", "0340942072");
            // Autre synthaxe : 
            d["Safidy"] = "0341040324";
            d["Toto"] = "0658398472";
            /*
            Dictionary<string, string> d = new()
            {
                { "Santa", "0344114066" },
                { "Tsianto", "0340942072" }
            };
            // Autre synthaxe : 
            d["Safidy"] = "0341040324";
            d["Toto"] = "0658398472";
            */
            if (d.ContainsKey(personneAChercher))
            {
                Console.WriteLine(d[personneAChercher]); // On a une exception, pour la gérer : try, catch ou d.ContainsKey(Key)
            }
            else
            {
                Console.WriteLine("Cette personne n'a pas été trouvée");
            }

            // Liste de tableau (similaire aux listes de listes) : 
            // Inefficace dans un projet de grande envergure : très lent car il faut parcourir tous les données pour trouver la correspondance
            List<string[]> l = new() // Assignation de valeurs sans passer par la fonction .Add()
            {
                new string[] { "Santa", "0344114066" }, // l[0]
                new string[] { "Tsianto", "0340942072" }, // l[1]
                new string[] { "Safidy", "0341040324" }, // l[2]
                new string[] { "Toto", "0658398472" } // l[3]
            };
            /*
            List<string[]> l = new();
            l.Add(new string[] { "Santa", "0344114066" }); // l[0]
            l.Add(new string[] { "Tsianto", "0340942072" }); // l[1]
            l.Add(new string[] { "Safidy", "0341040324" }); // l[2]
            l.Add(new string[] { "Toto", "0658398472" }); // l[3]
            */

            // Pour boucler sur la liste l : 
            for (int i = 0; i < l.Count; i++)
            {
                string[] liste = l[i];
                if (liste[0] == personneAChercher)
                {
                    Console.WriteLine(liste[1]);
                    break; // Pour arrêter la boucle une fois la personne trouvée
                }
                else
                {
                    Console.WriteLine("Cette personne n'a pas été trouvée");
                }
            }
        }

        static void BoucleForEach()
        {
            // Elle s'applique exclusivement aux collections
            // Boucler pour chaque élément de notre collection (Tableau, Liste, ArrayList, Dictionnaire, Listes de listes, Listes de tableaux, [Tableaux de listes], ...)

            /*
            // Tableaux : 
            string[] noms = new string[] { "Santa", "Tsianto", "Safidy", "Rhyton" };

            foreach (string nom in noms)
            {
                Console.WriteLine(nom);
            }
            */
            /*
             * // Equivalent de foreach : 
            for (int i = 0; i < noms.Length; i++)
            {
                Console.WriteLine(noms[i]);
            }
            */

            /*
            // Listes : 
            List<string> names = new() { "Santa", "Tsianto", "Sitraka", "Maevatiana" };
            foreach(string name in names)
            {
                Console.WriteLine(name);
            }
            */
            /*
             * // Equivalent : 
            for (int i = 0; i < names.Count; i++)
            {
                Console.WriteLine(names[i]);
            }
            */


            // Dictionnaires : 
            Dictionary<string, string> anarana = new()
            {
                { "Sitraka", "0345222377" },
                { "Safidy", "0341040324" },
                { "Santa", "0344114066" }
            };
            anarana.Add("Mama", "0345271117");
            anarana["Tsianto"] = "0340942072";
            // Console.WriteLine(anarana["Sitraka"]);

            foreach(var anarako in anarana)
            {
                Console.WriteLine(anarako.Key + " -> " + anarako.Value);
            }
        }

        static void TrisEtLinq() // Tris : pour organiser et trier nos collections (ex : par ordre alphabétique ascendant, descendant); Linq : pour séléctionner une partie des valeurs dans notre collection, pour trier selon certains critères
        {
            /*
            List<string> noms = new() { "Toto", "Jean", "Pierre", "Emilie", "Sophie", "Martin", "Benoît", "Vincent" };
            // string[] noms = new string[] { "Toto", "Jean", "Pierre", "Emilie", "Sophie", "Martin", "Benoît", "Vincent" };
            // noms.Sort(); // Trier des listes
            // Array.Sort(noms); // Trier des tableaux
            // Si on veut ecraser la liste/le tableau par la valeur contenue dans une fonction Linq (comme OrderBy), on doit impérativement passer par une conversion (ex : .ToList(), .ToArray())
            // noms = noms.OrderBy(nom => nom).ToList(); // Tri par ordre alphabétique
            // Ou on peut tout simplement affecter les nouvelles valeurs dans une nouvelle variable : 
            // var nomsTries = noms.OrderByDescending(nom => nom[nom.Length - 1]); // Prend en paramètre une expression lambda : permet de définir comment on veut trier (synthaxe similaire à la boucle foreach()); retourne de nouvelles valeurs mais ne modifie pas la variable d'origine            
            
            // D'autres possibilités avec Linq : 
            // C'est pour dire : je souhaite séléctionner uniquement les éléments qui correspondent à certains critères : 
            noms = noms.Where(nom => nom[nom.Length - 1] == 'e').ToList(); // Les noms qui se terminent par 'e'; Les conditions viennent se compléter car la liste est déjà triée par ordre alphabétique précédemment
            foreach (string nom in noms)
            {
                Console.WriteLine(nom);
            }
            */

            List<int> notes = new() { 4, 8, 1, 9, 2 };
            // notes.Sort();
            notes = notes.OrderByDescending(note => -note).ToList(); // OrderByDescending et le signe - de -note s'annulent et réarangent la liste du plus petit au plus grand
            notes = notes.Where(note => note >= 5).ToList(); // Les notes qui ont eu la moyenne, faisable à la main mais grâce au Linq, on peut faire ça avec une seule ligne
            foreach (int note in notes)
            {
                Console.WriteLine(note);
            }
        }

        // Avec 'out', le param p est à la fois en entrée et en sortie : passage par référence (elle vient altérer le contenu de la variable a)
        static void MaFonction(out int p) // La variable p est locale à la fonction mais avec le mot-clef 'out'(paramètre de sortie) : à la sortie de la fonction, sort la valeur du paramètre et va venir le réaffecter à la variable passée en argument même si p est tjr une var locale
        {
            // Console.WriteLine("Dans ma fonction p = " + p);
            p = 10;
            // Console.WriteLine("Dans ma fonction p = " + p);
        }

        static void MaFonction2(List<int> p)
        {
            p[0] = 10;
            Console.WriteLine(p[0]);
        }

        static void PassageParValeursOuReferences()
        {
            int a = 5;
            MaFonction(out a); // MaFonction(a) : passage par valeur de la valeur de a (qui est une variable au niv de la fonc PassageParValeurOuReferences()) vers la fonction Mafonction(int p) var p != var a
            // MaFonction(out a) : passage par référence 
            // Console.WriteLine(a);

            // int num = int.Parse("abcdef");
            // int num = 0; // Par défaut
            if (int.TryParse("abcde", out int num)) // TryParse gère un bloc try catch à l'intérieur, le résultat de la conversion de "15" va être stocké au niveau du num et retourne un bool : True : la conversion s'est bien passée; False : le contraire
            {
                Console.WriteLine("Conversion OK");
                num++;
            }
            else
            {
                Console.WriteLine("Problème de conversion");
            }
            Console.WriteLine(num);

            /*
            List<int> l = new() { 5 };
            Console.WriteLine(l[0]); 
            MaFonction2(l); // Passage par référence : Mafonction2(Lint <int> p) altère le contenu de la liste l, donc l'opération est réussi comme on parle d'une seule et même liste(valable pour toutes les collections qui agissent comme un conteneur). Mais si on crée une nouvelle liste dans MaFonction2 et qu'on y assigne une valeur, la liste l restera inchangée
            Console.WriteLine(l[0]);
            */
        }

        static void Main(string[] args) // On peut passer des arguments lors du démarrage du programme en ligne de commande pour modifier le comportement de notre programme ou pour ouvrir un fichier en passant son nom en paramètre...etc
        {
            // Tableaux();
            // Listes();
            // ArrayList();
            // ListesDeListes();
            // Dictionnaire();
            // BoucleForEach();
            // TrisEtLinq();
            PassageParValeursOuReferences();
        }
    }
}