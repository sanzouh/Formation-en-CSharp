using System;
using System.Collections.Generic;
using System.Linq;

namespace programme_poo
{
    class Personne : IAffichable // Classe de base / Classe parent de Etudiant
    {
        // Variable de classe/ Variable statique (!= variables d'instance) : static : nombreDePersonnes est une seule variable au niveau de la classe même si on a créé plusieurs instances, ça va rester statique (une seule variable pour tout le monde) et elle est accessible au niveau de la classe seulement (ne peut pas aller en dehors) et est initialisée à 0 une seule fois
        private static int nombreDePersonnes = 0; // Dans la mesure du possible, il faut rendre nos variables privées
        // le mot-clé static est utilisable avec : les variables et les méthodes (méthode de classe)

        // Variables d'instance : car sa valeur est différente d'une instance(un objet) à l'autre
        protected int numeroPersonne; // On ne souhaite pas le passer en paramètre car il doit être calculé automatiquement donc on ne la modifie pas en propriété et on le garde en variable privée

        // En C#, l'equivalent des accesseurs est les propriétés qui permettent de faire les mêmes choses ou même plus : on les utilise comme des variables et on n'a plus besoin d'accesseurs car on définit le niveau de visibilité directement dans la propriété
        /*public string nom { get; init; } // init : on peut initialisé la propriété mais uniquement dans le cadre de la construction de l'objet (lors de l'appel du constructeur : pendant la création de l'objet) et on ne peut plus altérer cette valeur après la construction de l'objet; private : parce qu'on ne veut pas que la valeur de nom soit modifiée après qu'on aie fait appel au constructeur et qu'on aie initialisé la valeur de cette personne (c'est private par défaut)

        // On est obligé de passer en mode fonction pour les deux (get et set) et pas pour un seul, et la propriété ne pourra plus servir comme valeur mais seulement comme une fonction, on doit donc créer une autre variable du même nom mais précédée de _ pour contenir la valeur finale
        int _age;
        public int age
        {
            // Redéfinition du get et obligatoirement du set et vis versa
            get
            {
                // Console.WriteLine("Je suis dans le GET de la propriété age"); // Trace
                return _age;
            }
            set // init
            {
                // Console.WriteLine("Je suis dans le SET de la propriété age"); // Trace
                if (value > 0)
                    _age = value; // le mot-clé set prend comme paramètre invisible "value"
            }
            // set => _age = value; // Autre synthaxe alternative à set { }
        }
        public string emploi { get; init; }
        public string numeroTelephone { get; init; }*/

        // protected : la variable est également accessible aux classes qui sont dérivées (la classe Etudiant peut y acceder); mais n'est plus accessible depuis l'exterieur (le programme principal Main())
        public string nom { get; private set; }
        public int age { get; init; }
        protected string emploi;
        protected string numeroTelephone;

        // Accesseurs : une fonction/methode pour obtenir/assigner une variable définie sur privée (permet de lire mais pas d'ecrire la variable : fonction Get...() ou l'inverse : fonction Set...())
        /* public string GetNom()
        {
            return nom;
        } */
        /* public void SetNom(string nouveauNom)
        {
            nom = nouveauNom;
        } */

#pragma warning disable CS8625 // Impossible de convertir un littéral ayant une valeur null en type référence non-nullable.


#pragma warning disable CS8618 // Un champ non-nullable doit contenir une valeur non-null lors de la fermeture du constructeur. Envisagez de déclarer le champ comme nullable.

        // Des constructeurs personnalisés pour anticiper les différents arguments que pourrait rentrer l'utilisateur : 
        /*public Personne()
        {
            nombreDePersonnes++; // incrémente à chaque création de personne (quand on fait appel au constructeur)
            this.numeroPersonne = nombreDePersonnes;
        }
        public Personne(string nom, int age) : this(nom, age, null, null)
        {

        }
        public Personne(string nom, int age, string emploi) : this(nom, age, emploi, null)
        {

        }*/

        public Personne(string nom, int age, string emploi = null, string numeroTelephone = null) // : this() // this : appel le constructeur correspondant aux infos mis en arguments, s'il n'y en a pas, on appelle le constructeur sans paramètres
        {
            // this : fait référence à l'objet courant(pour construire une nouvelle personne), pour spécifier qu'on parle bien de la variable d'instance (pour éviter la confusion avec la variable mise en paramètre)
            this.nom = nom;
            this.age = age;
            this.emploi = emploi;
            this.numeroTelephone = numeroTelephone;
            // Temporaire : 
            nombreDePersonnes++;
            numeroPersonne = nombreDePersonnes;
        }

        // Il existe aussi ce qu'on appelle communément une méthode d'instance, Afficher() en est une (car elle diffère d'une instance à l'autre)
        // public : Accessible depuis l'extérieur (programme principal), sans quoi la fonction servirait à des fins internes à la classe car elle est privée par défaut
        
        protected void AfficherNumNomAgeEtNumTel() // On a fait une refactorisation du code : on l'a centralisé pour éviter la répétition d'un bloc de code utilisé frequemment
        {
            Console.WriteLine("PERSONNE N°" + numeroPersonne);
            Console.WriteLine(" NOM : " + nom);
            Console.WriteLine(" ÂGE : " + age + " ans");
            if (numeroTelephone != null)
            {
                Console.WriteLine(" N° Téléphone : " + numeroTelephone);
            }
        }

        // virtual : la méthode Afficher() peut être surchargée : on peut la redéfinir dans une classe enfant; c'est son contenu qui va être executé, ou peut être un autre code qui viendrait d'une autre fonction Afficher() dans une classe enfant
        public virtual void Afficher() // Afficher() est une méthode de la classe Personne
        {
            // Plus besoin de passer des paramètres car les données (variables) sont déjà contenues dans la Personne
            AfficherNumNomAgeEtNumTel();
            if (emploi == null)
            {
                Console.WriteLine(" Aucun emploi spécifié");
            }
            else
            {
                Console.WriteLine(" EMPLOI : " + emploi);
            }
        }

        // Vu qu'on est à l'intérieur d'une fonction statique, je ne peux pas acceder à mes variables d'instance : nom, age, emploi, numeroPersonne, numeroTelephone
        // Vu qu'on a créé cette fonction AfficherNombreTotalDePersonnes(), on peut rendre la variable nombreDePersonnes private et dès lors elle sera inaccessible de l'extérieur de la classe Personne
        public static void AfficherNombreTotalDePersonnes() // Mais je peux acceder à mes variables statiques (nombreDePersonnes)
        {
            Console.WriteLine("Nombre total de personnes : " + nombreDePersonnes); // nombreDePersonnes : explicitement : Personne.nombreDePersonnes
        }
    }

    
    
    // L'ordre des classes n'est pas important
    // Quand j'hérite, je peux réutiliser les données et les fonctions de la classe de base / classe parent mais je ne peux pas créer d'objets avec les arguments de la classe parent car les constructeurs ne sont pas hérités (propre à chaque classe)
    // ":" : la classe Etudiant hérite de la classe Personne
    class Etudiant : Personne // Etudiant : classe dérivée / classe enfant
    {
        string infosEtudes;
        public Personne professeurPrincipal { get; init; }

        // Constructeur : 
        public Etudiant(string nom, int age, string infosEtudes, string numeroTelephone = null) : base(nom, age, null, numeroTelephone) // base : fais référence au/on appelle le constructeur de la classe parent; Fais appel au constructeur du parent et transmet les valeurs dans les paramètres contenus dans Etudiant vers Personne avec  : base()
        {
            this.infosEtudes = infosEtudes;
            // this.professeurPrincipal = professeurPrincipal;
        }

        protected void AfficherProfesseurPrincipal()
        {
            if (professeurPrincipal != null)
            {
                Console.WriteLine();
                Console.WriteLine(" Son professeur principal est : ");
                professeurPrincipal.Afficher();
            }
        }


        // Surcharger la méthode Afficher() : modifier le contenu de Afficher() dans la classe dérivée (Etudiant)
        // new : n'est pas utilisé pour instancier un objet à partir d'une classe dans le cas présent, il est utilisé pour surcharger les fonctions mais d'une manière différente : les deux versions de la méthode Afficher sont conservées et appelables (la méthode de base est appelée si on converti le type Etudiant en Personne) et new n'ecrase pas l'implémentation(la méthode Afficher) dans la classe de base contrairement à virtual/override qui écrase l'ancienne version de Afficher dans la classe parent -> le polymorphisme
        // Méthode  Afficher() de Etudiant surchargée : 
        public override void Afficher() // override : cette fonction est une fonction qui vient surcharger la fonction du même nom de la classe parent; dans le cas contraire, on utilise le mot clé new pour creer une simple méthode du même nom qui viendrait masquer la méthode du même nom de la classe parent; dans ce cas, c'est intentionnel
        {
            AfficherNumNomAgeEtNumTel();
            Console.WriteLine(" Etudiant en : " + infosEtudes);
            AfficherProfesseurPrincipal();
        }
    }


    class Enfant : Etudiant
    {
        protected string classeEcole;
        protected Dictionary<string, double> notes;

        public Enfant(string nom, int age, string classeEcole, Dictionary<string, double> notes) : base(nom, age, null, null) // null pour infosEtudes car inutile pour Enfant
        {
            this.classeEcole = classeEcole;
            this.notes = notes;
        }

        public override void Afficher()
        {
            AfficherNumNomAgeEtNumTel();
            Console.WriteLine(" Enfant en classe de : " + classeEcole);
            if(notes != null && notes.Count > 0)
            {
                Console.WriteLine(" Notes moyennes : ");
                foreach (KeyValuePair<string, double> note in notes)
                {
                    Console.WriteLine("    " + note.Key + " = " + note.Value + " / 10");
                }
            }
            AfficherProfesseurPrincipal();
        }

    }


    class TableDeMultiplication : IAffichable // La classe TableDeMultiplication répond à cette interface IAffichable, la synthaxe est la même c'est comme si on héritait de quelque chose mais comme c'est une interface, ça veut dire qu'on implémente cette interface
    {
        int numero;
        public TableDeMultiplication(int numero)
        {
            this.numero = numero;
        }

        public void Afficher()
        {
            Console.WriteLine("Table de multiplication de " + numero + " : ");

            for(int i = 0; i <= 10; i++)
            {
                int j = i * numero;
                Console.WriteLine(numero + "x" + i + " = " + j);
            }
        }
    }

    // L'interface contient les éléments communs entre plusieurs classes pour pouvoir l'utiliser ensemble, dans notre cas il s'agit de la méthode Afficher(), l'interface défini juste les obligations de définition 
    // Dans l'interface, on ne peut mettre que des fonctions, permet d'avoir un code unique pour plusieurs types d'implémentation si les différentes classes partagent bien des caractéristiques communes
    interface IAffichable // La bonne pratique c'est d'ajouter un I devant l'interface pour préciser qu'il s'agit bien d'un interface
    {
        void Afficher(); // Cette classe va contenir une fonction void Afficher(), si tu contiens cette fonction Afficher() tu es forcément Affichable
    }


    class Program
    {
        // Programmation impérative : 
        /*static void AfficherInfosPersonnes(string nom, int age, string emploi)
        {
            Console.WriteLine("NOM : " + nom);
            Console.WriteLine("ÂGE : " + age);
            Console.WriteLine("EMPLOI : " + emploi);
        }*/

        static void Main(string[] args) // Le point d'entrée Main est statique car on veux juste une fonction pour écrire du code à l'intérieur, on est obligée d'ecrire dans la classe Program mais on n'a pas créé d'objets, on n'a pas fait un new Program(); donc elle ne va pas être ratachée à plusieurs objets Program. Tout le monde ne souhaite pas forcément faire de la POO au début quand on crée un programme
        {
            // Héritage : 
            /*
            // Etudiant etudiant = new() { age = 20, nom = "David" };
            Etudiant etudiant1 = new("John", 35, "école d'Ingénierie informatique", "0344114O66") {
                professeurPrincipal = null // new Personne("Jules", 59, "Professeur") // Phase d'initialisation de variables sans passer d'arguments comme pour les propriétés
            }; // La classe Etudiant n'hérite pas des constructeurs de la classe parent (Personne) mais fait appel à ce constructeur grâce au mot clé : base() implémenté au niveau du constructeur de la classe dérivée
            // etudiant1.professeurPrincipal = new Personne("Jules", 59, "Professeur")
            etudiant1.Afficher(); // J'ai hérité de la fonction Afficher() de la classe Personne et j'ai ensuite surchargé la méthode Afficher()
            Console.WriteLine();
            Console.WriteLine();
            
            // On ne peut pas boucler sur un élément qui est nul -> condition if obligatoire
            Enfant enfant1 = new("Sophie", 7, "CP1-A", new() // Dictionary<string, double>
            {
                { "Maths", 5 },
                { "Geo", 8.5 },
                { "Dictée", 3.25 }
            }) {
                professeurPrincipal = null // etudiant1.professeurPrincipal
                // professeurPrincipal = new Personne("Latouche", 42, "Professeur d'école", "0341040324")
            };
            enfant1.Afficher();
            Console.WriteLine();
            */

            // Liste : 
            // Nom, âge, emploi
            /*List<string> noms = new() { "Paul", "Jacques", "David", "Juliette" };
            List<int> ages = new() { 30, 35, 20, 8 };
            List<string> emplois = new() { "Développeur", "Professeur", "Etudiant", "CP" };

            for (int i = 0; i < noms.Count; i++)
            {
                AfficherInfosPersonnes(noms[i], ages[i], emplois[i]);
            }*/



            // Création d'objets à partir de classes : 
            // On dit qu'on instancie la classe Personne pour créer un nouvel objet personne qu'on va stocker dans la variable personne1
            // La classe Personne, une fois créée peut maintenant être perçue comme un type (au même titre que int, string, ...)
            Personne personne1 = new("Paul", 30, "Développeur", "0633544701"); // Quand on crée un objet avec new, on fait appel au constructeur de sa classe(qui a le même nom que la classe)
            // personne1.Afficher();

            // Console.WriteLine("Nom personne1 : " + personne1.nom);
            // personne1.nom = "Santa";
            // personne1.Afficher();

            // Personne personne2 = new("Jacques", 35, "Professeur", "0619427611");
            // personne2.Afficher();

            // /*
            List<IAffichable> listeDElements = new() // Je ne peux pas créer un new IAffichable() mais je peux créer un new() d'une classe qui implémente IAffichable notamment une Personne, Etudiant, Enfant, ... Ensuite, je peux acceder à cette méthode qui est définie dans l'interface
            {
                personne1,
                new Personne("Jacques", 35, "Professeur", "0619427611"),
                new Etudiant("David", 20, "Philosophie"), // Etudiant et Enfant peuvent s'afficher (sont IAffichable) grâce au mécanisme d'héritage via la classe Personne
                new Enfant("Juliette", 08, "CP", null),
                new TableDeMultiplication(2)
            };
            // */

            // listeDePersonnes.Sort(); // La fonction .Sort() ne va pas marcher car il utilise des tris par défaut (or la classe Personne est un élément composé de différentes données) -> la précision des critères de tris est requise (avec .OrderBy())
            // listeDePersonnes = listeDePersonnes.OrderBy(personne => personne.nom).ToList(); // tri par ordre alphabétique des noms, le reste des infos suit automatiquement : .nom est accessible grâce à son niveau de visibilité qui a été défini sur public

            // /*

            // listeDePersonnes = listeDePersonnes.Where(personne => personne.age > 20).ToList();
            // listeDePersonnes = listeDePersonnes.Where(personne => ((personne.nom[0] == 'j' || personne.nom[0] == 'J') && personne.age > 20)).ToList();
            // listeDePersonnes = listeDePersonnes.Where(personne => personne is Enfant).ToList();
            foreach (IAffichable element in listeDElements) // Chaque élément de la liste est désormais IAffichable et on ne peut acceder qu'à ce que j'ai mis dans la définition d'interface donc que des fonctions
            {
                element.Afficher();
                Console.WriteLine();
            }
            // */


            // On peut acceder au numero de la personne en la configurant sur public : 
            // Console.WriteLine(listeDePersonnes[0].numeroPersonne);

            // Il en est de même pour les variables de classe mais il y a une différence fondamentale : 
            // nombreDePersonnes n'est pas une variable qui est à l'intérieur d'une personne (inaccessible par : personne1.nombreDePersonnes), elle est à l'intérieur de la classe Personne. Donc même si elle est public, elle ne reste pas moins static; Du coup si on veut y acceder, comme c'est une variable de la classe Personne, il faut passer par cette dernière : Personne.nombreDePersonnes
            Personne.AfficherNombreTotalDePersonnes(); // Ma variable nombreDePersonnes est maintenant protégée car on ne peut plus la lire ou l'ecrire depuis l'extérieur (notamment depuis le programme Main())


            // Table de multiplication : 
            // TableDeMultiplication table2 = new(2);
            // table2.Afficher();


            /*
             * // Propriétés et constructeur par défaut : 
            Personne personne5; // null est la valeur par défaut pour les objets (equivalent de : Personne personne5 = null;) int ne peut pas stocker la valeur null car c'est réservé exclusivement aux nombres, et un nombre ne peut pas être null
            // personne5 = new Personne(); // equivalent à personne5 = new();
            // personne5 = new Personne { emploi = "Ingénieur", nom = "Paul", age = 30, numeroTelephone = "0633544701" }; // Vue que je n'ai mis aucun argument, il va appeller le constructeur sans paramètre, l'ordre d'initialisation des propriétés n'est pas strict car on précise leurs noms grâce aux propriétés
            
            // personne5 = new Personne() { emploi = "Ingénieur", nom = "Paul", age = 30, numeroTelephone = "0633544701" }; // Avec cette synthaxe, l'ambigûeté provoquée par les types de variables qui se confondent dans les paramètres des constructeurs est évitée
            // Personne personne6 = new("Jacques", 35, "Professeur", "0619427611");
            
            // Console.WriteLine("Nom de la personne : " + personne5.GetNom());
            Console.WriteLine("Nom de la personne : " + personne5.nom);
            // personne5.nom = "Toto";
            // personne5.SetNom("Toto"); // On peut que modifier la valeur de nom sans pouvoir l'afficher (le lire)
            personne5.age = 32;
            Console.WriteLine(personne5.age);
            personne5.Afficher();
            */
        }
    }
}