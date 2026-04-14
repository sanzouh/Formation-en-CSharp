using System;
using System.Globalization; // Culture

namespace programme_DateTime
{
    class Program
    {
        static void Main(string[] args)
        {
            DateTime date = DateTime.Now;
            // Si version U.S de Windows, il faut lui passer la culture : 
            CultureInfo cultureUS = CultureInfo.GetCultureInfo("en-US");


            Console.WriteLine(date.ToString("ddd d/M/yyyy HH:mm:ss", cultureUS));
            DateTime dateDemain = date.AddDays(1);
            Console.WriteLine("Demain : " + dateDemain.ToString("ddd d/M/yyyy HH:mm:ss", cultureUS));
            //var diff = (dateDemain.Subtract(date)).TotalMinutes;
            var diff = dateDemain - date;
            Console.WriteLine("Différence en heures : " + diff.TotalHours + " heures");
        }
    }
}