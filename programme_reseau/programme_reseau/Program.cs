using System;
using System.Net; // WebClient

namespace programme_reseau
{
    class Program
    {
        static void Main(string[] args)
        {

            string url = "https://codeavecjonathan.com/res/papillon.jpg";
            WebClient webclient = new();

            Console.WriteLine("Accès au réseau... ");
            try
            {
                webclient.DownloadFile(url, "papillon.jpg");
                Console.WriteLine("Téléchargement terminé.");
            }
            catch(WebException e)
            {
                if(e.Response != null)
                {
                    HttpStatusCode statusCode = ((HttpWebResponse)e.Response).StatusCode; // Récupération de la status du code d'erreur à l'aide du debogueur -> Conversion de e.Response en HttpWebResponse pour pouvoir acceder à StatusCode
                    
                    if (statusCode == HttpStatusCode.NotFound)
                    {
                        Console.WriteLine("Erreur réseau : non trouvé.");
                    }
                    else
                    {
                        Console.WriteLine("ERREUR RESEAU : " + statusCode);//e.Message);
                    }
                }
                else
                {
                    Console.WriteLine("ERREUR RESEAU : " + e.Message);
                }
            }
            //-Response    { System.Net.HttpWebResponse}

            //StatusCode NotFound    System.Net.HttpStatusCode

        }
    }
}