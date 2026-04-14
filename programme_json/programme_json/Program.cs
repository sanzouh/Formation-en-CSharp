using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;


namespace programme_json
{
    class Program
    {
        class Personne
        {
            public string nom { get; init; }
            public int age { get; init; }
            public bool majeur { get; init; }

            public Personne(string nom, int age, bool majeur)
            {
                this.nom = nom;
                this.age = age;
                this.majeur = majeur;
            }

            public void Afficher()
            {
                Console.WriteLine("Nom : " + nom + " - Age : " + age + " ans.");
            }
        }

        static void Main()
        {
            /*Personne personne1 = new("Toto", 20, true); // { nom = "Toto", age = 20, majeur = true };
            personne1.Afficher();

            string json = JsonConvert.SerializeObject(personne1);
            Console.WriteLine(json);

            string jsonTiti = "{ \"nom\":\"Titi\",\"age\":15,\"majeur\":false }";
            Personne titi = JsonConvert.DeserializeObject<Personne>(jsonTiti);
            titi.Afficher();*/

            /*
            List<Personne> personnes = new()
            {
                new ("Marc", 17, false),
                new ("Rabe", 20, true),
                new ("Antonio", 21, true),
                new ("Marie", 16, false)

            };

            string jsonPersonnes = JsonConvert.SerializeObject(personnes);
            // string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            // string fileName = "personnes.json";
            // string pathAndFile = Path.Combine(path, fileName);
            // File.WriteAllText(pathAndFile, jsonPersonnes);
            // Console.WriteLine("Fichier : " + pathAndFile); // Trace
            File.WriteAllText("personnes.txt", jsonPersonnes);
            */

            string json = File.ReadAllText("personnes.txt");
            List<Personne> listePersonnes = JsonConvert.DeserializeObject<List<Personne>>(json);
            foreach (Personne personne in listePersonnes)
            {
                personne.Afficher();
            }

        }
    }
}