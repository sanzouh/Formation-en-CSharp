using System;

namespace nouvautes_cs9
{
    class Program
    {
        // Permet de tester rapidement la valeur des champs et eventuellement cloner des objets avec les mêmes valeurs -> records mais sans les contraintes
        struct PersonneStruct // La structure n'a pas la notion d'héritage, ni la possibilité de créer des constructeurs par défauts où on ne passerait aucun paramètre et s'utilise généralement dans un cadre très particulier(quand vous avez très peu de données : moins de 16 octets) car les différentes valeurs des struct(dans la gestion des données par valeurs) sont stockés dans la Stack, très rapide d'accès mais limité en espace de stockage
        {
            public string nom { get; set; }
            public int age { get; set; }

            public void afficher()
            {
                Console.WriteLine("Nom : " + nom + " - age : " + age + " ans");
            }
        }
        // struct fonctionne par valeur : personne2 ne pointe pas vers une référence. Il n'y a pas de notion de référence pour les structures -> l'opérateur = d'affectation recopie juste les valeurs(nom et age) dans la structure personne2


        /*record PersonneRecord // Utilisé dans un cas bien spécifique mais on utilise les classes dans 99% des cas
        {
            public string nom { get; init; }
            public int age { get; init; }

            public PersonneRecord(string nom, int age)
            {
                this.nom = nom;
                this.age = age;
            }

            public void Deconstruct(out string nom, out int age)
            {
                nom = this.nom;
                age = this.age;
            }


            public void afficher()
            {
                Console.WriteLine("Nom : " + nom + " - age : " + age + " ans");
            }
        }*/

        record PersonneRecord(string nom, int age); // Synthaxe de génération automatique : l'equivalent de tout ce bloc de code : propriétés(init only) + constructeur + deconstructeur -> Objet immutable(son état ne changera pas) : le nom et l'âge ne seront plus modifiables
        // Les records supportent l'héritage : 

        record PersonneRecordAffichable : PersonneRecord
        {
            public PersonneRecordAffichable(string nom, int age) : base(nom, age)
            {

            }

            public void afficher()
            {
                Console.WriteLine("Nom : " + nom + " - age : " + age + " ans");
            }
        }

        class PersonneClass // Les données des classes sont stockés dans la Heap ("tas" en français), bloc de mémoire alloué pour chaque objet
        {
            public string nom { get; set; }
            public int age { get; set; }

            public void afficher()
            {
                Console.WriteLine("Nom : " + nom + " - age : " + age + " ans");
            }

            public override bool Equals(object? obj)
            {
                PersonneClass objetAComparer = (PersonneClass)obj;
                if((objetAComparer.nom == nom) && (objetAComparer.age == age)) return true;

                return false;
                //return base.Equals(obj);
            }
        }

        static void Main(string[] args)
        {
            // personne.nom = "Titi";
            /*personne1.afficher();
            Console.WriteLine("Je m'appelle " + personne1.nom);*/

            /*int a = 5;
            int b = 10;

            b = a;
            a = 6;
            // Passage par valeur

            Console.WriteLine("a : " + a); // int est de type valeur
            Console.WriteLine("b : " + b);*/

            /*
            Console.WriteLine("Hello World!");
            foreach (string arg in args)
            {
                Console.Write(string.Join(",", arg));
            }*/

            /*PersonneStruct personne1 = new() { nom = "Toto", age = 20 }; // personne1 va contenir la référence c-à-d l'adresse d'un objet qui a été crée en mémoire, personne1 pointe sur cette adresse, adresse = référence. personne1 est l'adresse, new Personne() { ... } est la personne qui y habite
            PersonneStruct personne2 = new() { nom = "Toto", age = 20 };*/
            // PersonneStruct personne2 = personne1; // On stocke l'adresse de personne1 dans l'adresse de personne2

            PersonneRecordAffichable personne1 = new("Toto", 20); // { nom = "Toto", age = 20 };
            PersonneRecord personne2 = personne1 with { nom = "Tata" };

            //personne1.nom = "Titi";
            var (nom, age) = personne1; // Deconstruct permet de simplifier l'écriture

            Console.WriteLine("nom : " + personne1.nom);
            Console.WriteLine("nom : " + nom);
            Console.WriteLine("age : " + age);


            personne1.afficher();
            //personne2.afficher(); // Personne est un type objet donc fonctionne par référence, ils pointent vers le même objet (sur le même bloc en mémoire) donc sur la même personne. On sauvegarde la référence et non les valeurs du nom, de l'âge, etc...

            //Console.WriteLine(personne1 == personne2); // Console.WriteLine(personne1.Equals(personne2)); // Equals va tester tous les champs de la structure // False pour l'égalité de 2 classes de même valeurs de champs car on compare les 2 objets(adresses) et non les valeurs des 2 objets
            // Passage par référence


            /* Types simples (int, float, char...) -> Value Type : des types qui fonctionnent par valeur
             * structures -> Value Type : valeur = les valeurs des champs(variables, propriétés, etc...)
             * class -> Reference Type : valeur = référence de l'objet
             * record -> Reference Type mais possède certaines fonctionnalités des Value Types comme la possibilité de clonner un objet et obtenir un nouvel objet différent grâce à with { } et tester l'égalité des champs et non les adresses comme les class
             * List<string> -> Reference Type : valeur = référence de l'objet
             */
        }
    }
}   