using System.Text;

namespace Kontroltoo2_Gaponenko
{
    internal class StartPage
    {
       public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
           
            // Loo testfail arvud.txt
            if (!File.Exists("arvud.txt"))
                File.WriteAllText("arvud.txt", "10, 20, 5, 100, 4");

            while (true)
            {
                Console.WriteLine("1. Kirjuta logi");
                Console.WriteLine("2. Kuva logi");
                Console.WriteLine("3. Riigi otsing");
                Console.WriteLine("4. Loe arvud failist ja arvuta");
                Console.WriteLine("5. Halda autosid");
                Console.WriteLine("0. Välju");
                Console.Write("Vali: ");

                string valik = Console.ReadLine();

                if (valik == "1")
                {
                    Console.Write("Sisesta logi teade: ");
                    string teade = Console.ReadLine();
                    AndmeFunktsioonid.KirjutaLogi(teade);
                }
                else if (valik == "2")
                {
                    AndmeFunktsioonid.KuvaLogi();
                }
                else if (valik == "3")
                {
                    AndmeFunktsioonid.RiigiOtsing();
                }
                else if (valik == "4")
                {
                    var tulemus = AndmeFunktsioonid.LoeJaArvuta();
                    if (tulemus.Item1 != 0 || tulemus.Item2 != 0)
                    {
                        Console.WriteLine("Summa: " + tulemus.Item1);
                        Console.WriteLine("Keskmine: " + tulemus.Item2.ToString("F2"));
                    }
                }
                else if (valik == "5")
                {
                    AndmeFunktsioonid.HaldaAutosid();
                }
                else if (valik == "0")
                {
                    AndmeFunktsioonid.KirjutaLogi("Programm suleti");
                    Console.WriteLine("Nägemist!");
                    break;
                }
                else
                {
                    Console.WriteLine("Palun vali 0-5");
                }
            }
                

        }

    }
}
