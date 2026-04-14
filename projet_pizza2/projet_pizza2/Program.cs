using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.IO;
using System.Net; // WebClient

namespace projet_pizza2
{
    class Pizza
    {
        public string Nom { get; init; }
        public float Prix { get; init; }
        public bool Vegetarienne { get; private set; }

        public List<string> ingredients { get; protected set; }

        public Pizza(string nom, float prix, bool vegetarienne, List<string> ingredients)
        {
            this.Nom = nom;
            this.Prix = prix;
            this.Vegetarienne = vegetarienne;
            this.ingredients = ingredients;
        }

        public virtual void Afficher()
        {
            /*if (Vegetarienne)
            {
                Console.WriteLine(Nom + " (V) - " + Prix + " euros");
            }
            else
            {
                Console.WriteLine(Nom + " - " + Prix + " euros");
            }*/
            string badgeVegetarienne = " (V)";
            badgeVegetarienne = Vegetarienne ? " (V)" : ""; // if sur une seule ligne : est equivaut à else
            /*if (!Vegetarienne)
            {
                badgeVegetarienne = "";
            }*/

            string nomAfficher = FormatPremierelettreMajuscule(Nom);

            Console.WriteLine(nomAfficher + badgeVegetarienne + " - " + Prix + " euros");

            /*List<string> ingredientsAfficher = new();
            for (int i = 0; i < ingredients.Count; i++)
            {
                ingredientsAfficher.Add(FormatPremierelettreMajuscule(ingredients[i]));
            }
            Console.WriteLine(string.Join(", ", ingredientsAfficher));*/
            List<string> ingredientsAfficher = ingredients.Select(i => FormatPremierelettreMajuscule(i)).ToList(); // Alternative en une seule ligne
            Console.WriteLine(string.Join(", ", ingredientsAfficher));
            Console.WriteLine();
        }

        protected static string FormatPremierelettreMajuscule(string s)
        {
            if (string.IsNullOrEmpty(s)) // (s == null || s.Length == 0)
                return s;

            string minuscules = s.ToLower();
            string majuscules = s.ToUpper();
            // chaineFormatee = majuscules[0] + minuscules.Substring(1) // Substring(1) : toute la chaîne à partir de la position 1
            string chaineFormatee = majuscules[0] + minuscules[1..]; // Passage par une nouvelle variable : C'est important d'avoir une fonction qui fait uniquement ce qu'elle est censée faire -> Afficher() ne fait qu'afficher quelque chose à l'écran et ne vient pas modifier ou altérer la valeur de Nom
            return chaineFormatee;
        }


        protected static List<string> FormatPremierelettreMajusculeListe(List<string> l)
        {
            for (int i = 0; i < l.Count; i++)
            {
                string minuscules = l[i].ToLower();
                string majuscules = l[i].ToUpper();
                string formatee = majuscules[0] + minuscules[1..];
                l[i] = formatee;
            }
            return l;
        }


        public bool ContientIngredient(string ingredient)
        {
            return ingredients.Where(i => i.ToLower().Contains(ingredient)).ToList().Count > 0;
        }
    }


    class PizzaPersonnalisee : Pizza
    {
        protected static int nbPizzaPersonnalisee = 0;
        public PizzaPersonnalisee() : base("Personnalisée", 5, false, null)
        {

            nbPizzaPersonnalisee++;
            int numeroPizzaPersonnalisee = nbPizzaPersonnalisee;
            Nom = "Personnalisée " + numeroPizzaPersonnalisee;
            ingredients = new();
            // List<string> ingredientsPluriel = new();
            while (true)
            {
                Console.Write("Rentrez un ingredient pour la pizza personnalisée " + numeroPizzaPersonnalisee + " (ENTER pour terminer) : ");
                /*
                 * // Ma façon : 
                string ingredientRentre = Console.ReadLine().ToLower();
                string ingredientRentrePluriel = ingredientRentre + "s";
                if (!string.IsNullOrWhiteSpace(ingredientRentre))
                {
                    if ((ingredients.Contains(ingredientRentre) || ingredients.Contains(ingredientRentrePluriel)) || (ingredientsPluriel.Contains(ingredientRentre) || ingredientsPluriel.Contains(ingredientRentrePluriel)))
                    {
                        Console.WriteLine("Vous avez déjà rentré cet ingrédient");
                    }
                    else
                    {
                        ingredients.Add(ingredientRentre);
                        ingredientsPluriel.Add(ingredientRentrePluriel);
                        // List<string> ingredientsAfficher = FormatPremierelettreMajusculeListe(ingredients);
                        // Console.WriteLine("ingrédients rentrés : \n" + string.Join(", ", ingredientsAfficher));
                        Console.WriteLine("ingrédients rentrés : \n" + string.Join(", ", ingredients));
                        Console.WriteLine();
                    }
                }*/
                string ingredientRentre = Console.ReadLine();
                string ingredientRentreAfficher = FormatPremierelettreMajuscule(ingredientRentre);
                string ingredientRentreSansS = "";
                if (ingredientRentre.Length != 0)
                {
                    // string ingredientRentreSansS = ingredientRentreAfficher[..];
                    ingredientRentreSansS = ingredientRentreAfficher.Substring(0, ingredientRentreAfficher.Length - 1);
                }
                if (!string.IsNullOrWhiteSpace(ingredientRentre))
                {
                    if (ingredients.Contains(ingredientRentreAfficher) || ingredients.Contains(ingredientRentreAfficher + 's') || ingredients.Contains(ingredientRentreSansS))
                    {
                        Console.WriteLine("Vous avez déjà rentré cet ingrédient");
                    }
                    else
                    {
                        ingredients.Add(ingredientRentreAfficher);
                        Prix += 1.5f;
                        // List<string> ingredientsAfficher = FormatPremierelettreMajusculeListe(ingredients);
                        // Console.WriteLine("ingrédients rentrés : \n" + string.Join(", ", ingredientsAfficher));
                        Console.WriteLine("ingrédients rentrés : \n" + string.Join(", ", ingredients));
                    }
                    Console.WriteLine();
                }
                else
                {
                    Console.Clear();
                    break;
                }
                /*if (ingredientRentre.Trim() == "")
                {
                    break;
                }*/

                // Prix = 5 + (ingredients.Count * 1.5f);
            }
        }
    }


    class Program
    {
        public static List<Pizza> GetPizzasFromCode()
        {
            // Génération des données : 
            List<Pizza> pizzas = new()
        {
            new Pizza("vegetarienne", 9f, true, new List<string>{ "oignons", "poivrons", "carottes","tomate" }),
            new Pizza("Fruit de mer", 13.5f, false, new List<string>{ "crevêttes", "olives", "poissons" }),
            new Pizza("Indépendance", 8.5f, true, new List<string>{ "tomates", "fromages", "jambons","basilics" }),
            new Pizza("CARBONARA", 12f, false, new List<string>{ "curry", "persil", "sauces tomates" }),
            new("4 Fromage", 11.5f, true, new List<string>{ "mozzarella", "gruyère", "conté", "cantal", "Tomate" }),
            //new PizzaPersonnalisee(),
            //new PizzaPersonnalisee()
        };
            return pizzas;
        }

        public static List<Pizza> GetPizzasFromFile(string name)
        {
            string json = null;
            List<Pizza> pizzas = null;
            try
            {
                json = File.ReadAllText(name);
            }
            catch
            {
                Console.WriteLine("Erreur de lecture du fichier : " + name);
                return pizzas;
            }

            try
            {
                pizzas = JsonConvert.DeserializeObject<List<Pizza>>(json);
            }
            catch
            {
                Console.WriteLine("Erreur : les données du json ne sont pas valides.");
                return pizzas;
            }
            return pizzas;
        }

        public static string GenerateJsonFile(List<Pizza> pizzas, string name)
        {
            string jsonFile = JsonConvert.SerializeObject(pizzas);
            File.WriteAllText(name, jsonFile);
            return jsonFile;
        }

        public static List<Pizza> GetPizzasFromUrl(string url)
        {
            WebClient webclient = new();
            Console.WriteLine("Accès Réseaux...");
            string json = "";
            try
            {
                json = webclient.DownloadString(url);
                Console.WriteLine("Téléchargement terminé.");
            }
            catch
            {
                Console.WriteLine("Erreur réseau.");
                return null;
            }

            List<Pizza> pizzas = null;
            try
            {
                pizzas = JsonConvert.DeserializeObject<List<Pizza>>(json);
                return pizzas;
            }
            catch
            {
                Console.WriteLine("Erreur : les données du json son invalides.");
                return null;
            }
        }

        static void Main(string[] arg)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string fileName = "listePizzas.json";

            //List<Pizza> listePizzas = GetPizzasFromCode();
            //string json = GenerateJsonFile(listePizzas, fileName);
            //List<Pizza> listePizzas = GetPizzasFromFile(fileName);

            // https://codeavecjonathan.com/res/pizzas2.json
            List<Pizza> listePizzas = GetPizzasFromUrl("https://codeavecjonathan.com/res/pizzas2.json");

            /*
            // Tris : 
            List<Pizza> listePizzasTriee = listePizzas.OrderByDescending(i => i.Prix).ToList(); // i représente chaque objet Pizza contenu dans listePizzas

            List<Pizza> pizzasVegetariennes = listePizzas.Where(i => i.Vegetarienne).ToList();

            listePizzas = listePizzas.Where(p => p.ContientIngredient("tomate")).ToList(); // Pour lister les pizzas qui contiennent un ingrédient spécifique
            */
            if(listePizzas != null)
            {
                foreach (Pizza pizza in listePizzas)
                {
                    pizza.Afficher();
                }
            }
            /*
             *  La pizza la plus chère et la moins chère : 
            float prixMin, prixMax;
            Pizza pizzaPrixMin = null;
            Pizza pizzaPrixMax = null;

            // prixMin = listePizzas[0].Prix;
            // prixMax = listePizzas[0].Prix;
            pizzaPrixMin = listePizzas[0];
            pizzaPrixMax = listePizzas[0];

            foreach (Pizza pizza in listePizzas)
            {
                if (pizza.Prix < pizzaPrixMin.Prix)
                {
                    pizzaPrixMin = pizza;
                }
                if (pizza.Prix > pizzaPrixMax.Prix)
                {
                    pizzaPrixMax = pizza;
                }
            }
            Console.WriteLine();
            Console.WriteLine("La pizza la moins chère est : ");
            pizzaPrixMin.Afficher();
            Console.WriteLine("La pizza la plus chère est : ");
            pizzaPrixMax.Afficher();
            */
            /*
             *  // Test : 
            List<string> ingredients = new() { "curry", "persil", "sauces tomates" };
            bool contientTomate = ingredients.Where(i => i.ToLower().Contains("tomate")).ToList().Count > 0;
            Console.WriteLine(contientTomate);
            */
        }
    }
}