using System;
using System.Net; // WebClient
using System.Threading; // Thread

namespace AsyncDelegate
{
    class Program
    {
        static bool downloading = false; // Variable globale (pour dire est-ce qu'on est en cours de téléchargement ou non) // static car on est dans une fonction static et on ne peut acceder qu'à des variables static, déclaré à l'exterieur du Main car on souhaite pouvoir y acceder depuis l'autre fonction un peu plus basse
        static void Main(string[] args)
        {
            WebClient webclient = new();
            Console.Write("Téléchargement...");
            string url = "https://codeavecjonathan.com/res/bateau.jpg";
            //webclient.DownloadFile(url, "bateau.jpg");
            
            downloading = true;
            webclient.DownloadFileCompleted += Webclient_DownloadFileCompleted; // Appelé une fois le téléchargement terminé à condition que le programme ne se termine pas avant
            webclient.DownloadFileAsync(new Uri(url), "bateau.jpg");

            while (downloading)
            {
                Thread.Sleep(500); // Thread : Notre programme occupe un espace dans notre microprocesseur sous forme de tâche
                if (downloading) // Pour ne plus ajouter un point à la fin du téléchargement lorsqu'on sort du sleep
                {
                    Console.Write(".");// On rajoute un point toutes les demi secondes
                }
            }
            Console.WriteLine("FIN DU PROGRAMME");
        }

        private static void Webclient_DownloadFileCompleted(object? sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {
            Console.Write("Téléchargement terminé");
            downloading = false;
        }
    }
}