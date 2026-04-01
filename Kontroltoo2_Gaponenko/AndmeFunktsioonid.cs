using Kontrolltoo2;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kontroltoo2_Gaponenko
{
    internal class AndmeFunktsioonid
    {
        // 1. Kirjutab logi.txt kuupäeva ja kellaajaga
        public static void KirjutaLogi(string teade)
        {
            using (StreamWriter sw = new StreamWriter("logi.txt", append: true))
            {
                string rida = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " - " + teade;
                sw.WriteLine(rida);
            }
            Console.WriteLine("Logi kirjutatud");
        }
        public static void KuvaLogi()
        {
            if (!File.Exists("logi.txt"))
            {
                Console.WriteLine("Logifaili ei eksisteeri");
                return;
            }
            Console.WriteLine("\nlogi.txt sisu");
            using (StreamReader sr = new StreamReader("logi.txt"))
            {
                string rida;
                while ((rida = sr.ReadLine()) != null)
                    Console.WriteLine(rida);
            }

        }

        // 2. Otsib riiki sõnastikust koodi järgi
        public static void RiigiOtsing()
        {
            Dictionary<string, string> riigid = new Dictionary<string, string>
            {
                { "EE", "Eesti" },
                { "FI", "Soome" },
                { "DE", "Saksamaa" }
            };
            Console.Write("Sisesta riigi kood (EE, FI, DE): ");
            string kood = Console.ReadLine().ToUpper();

            if (riigid.ContainsKey(kood))
            {
                Console.WriteLine("Riik: " + riigid[kood]);
            }
            else
            {
                Console.WriteLine("Koodi ei leitud.");
                Console.Write("Mis riik see on?: ");
                string nimi = Console.ReadLine();
                riigid.Add(kood, nimi);
                Console.WriteLine("Lisatud: " + kood + " = " + nimi);
            }


            Console.WriteLine("\nKõik riigid sõnastikus:");
            foreach (KeyValuePair<string, string> paar in riigid)
                Console.WriteLine(paar.Key + " - " + paar.Value);

        }

        // 3. Loeb arvud failist, arvutab summa ja keskmise
        public static Tuple<int, double> LoeJaArvuta()
        {
            try
            {
                string tekst = File.ReadAllText("arvud.txt");
                string[] osad = tekst.Split(',');

                int summa = 0;
                int kogus = 0;

                foreach (string osa in osad)
                {
                    string puhas = osa.Trim();
                    if (puhas != "")
                    {
                        summa += int.Parse(puhas);
                        kogus++;
                    }
                }

                double keskmine = kogus > 0 ? (double)summa / kogus : 0;
                return new Tuple<int, double>(summa, keskmine);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Faili 'arvud.txt' ei leitud");
                return new Tuple<int, double>(0, 0);
            }
            catch (Exception e)
            {
                Console.WriteLine("Viga faili lugemisel: " + e.Message);
                return new Tuple<int, double>(0, 0);
            }
        }

        //5. Haldab autoparki
        public static void HaldaAutosid()
        {
            List<Auto> autod = new List<Auto>();
            autod.Add(new Auto("Toyota", 5.5, 40));
            autod.Add(new Auto("BMW", 8.0, 15));
            autod.Add(new Auto("Honda", 6.0, 8));
            autod.Add(new Auto("Ford", 7.5, 50));
            autod.Add(new Auto("Hyundai", 5.0, 9));

            Console.WriteLine("\nKõik autod:");
            foreach (Auto a in autod)
                Console.WriteLine(a.Mudel + " - sõiduulatus: " + a.ArvutaSoiduulatus().ToString("F") + " km");

            // Suurima sõiduulatusega auto
            Auto parim = autod[0];
            foreach (Auto a in autod)
            {
                if (a.ArvutaSoiduulatus() > parim.ArvutaSoiduulatus())
                    parim = a;
            }
            Console.WriteLine("\nSuurima sõiduulatusega auto: " + parim.Mudel + " (" + parim.ArvutaSoiduulatus().ToString("F") + " km)");

            // Alla 10 liitri
            Console.WriteLine("\nAutod, mis vajavad kohe tankimist (alla 10L):");
            bool leiti = false;
            foreach (Auto a in autod)
            {
                if (a.PaagisOnKutust < 10)
                {
                    Console.WriteLine(a.Mudel + " (" + a.PaagisOnKutust + "L)");
                    leiti = true;
                }
            }
            if (!leiti)
                Console.WriteLine("Kõik autod on piisavalt tankitud.");
        }
    }
}
