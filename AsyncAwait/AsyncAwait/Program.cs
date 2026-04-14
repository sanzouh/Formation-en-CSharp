using System;
using System.Net.Http; // HttpClient
using System.Threading.Tasks; // Task

namespace AsyncAwait
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // string url3 = "https://www.facebook.com/photo/?fbid=133760816137413&set=pcb.133765219470306";
            string url2 = "https://codeavecjonathan.com/res/pizzas1.json";
            string url1 = "https://codeavecjonathan.com/res/dummy.txt";

            Console.Write("Téléchargement...");
            var displayTask = DisplayProgress();
            var downloadTask1 = DownloadData(url1);
            var downloadTask2 = DownloadData(url2);

            //await downloadTask1; // ON NE PEUT UTILISER await QU'À L'INTERIEUR D'UNE FONCTION async
            //await downloadTask2; // Le 1er téléchargement terminé s'affiche en 1er sans tenir compte de l'ordre d'apparition
            await Task.WhenAll(downloadTask1, downloadTask2); // Quand les 2 tâches seront terminés, tu pourras passer à la suite

            Console.WriteLine("FIN DU PROGRAMME");
        }

        static async Task DownloadData(string url) // TJR TYPE Task POUR LES FONCTIONS async : Task est l'equivalent de void, pour les autres types : Task<int>...
        {
            
            HttpClient httpClient = new();

            string resultat = await httpClient.GetStringAsync(url); // mot-clé await : le programme va attendre la fin de l'execution de cette ligne avant de terminer le programme mais ne va rien bloquer donc il peut effectuer d'autres tâches en paralèlle
            Console.WriteLine("Ok -> " + url);

            //Console.WriteLine(resultat); // resultat : contenu du fichier
        }
        static async Task DisplayProgress()
        {
            await Task.Delay(500);// L'equivalent de Thread.Sleep() avec l'interface async
            Console.WriteLine(".");
        }
    }
}