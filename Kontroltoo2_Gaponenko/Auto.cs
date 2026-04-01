using System;

namespace Kontrolltoo2
{
    //4. Auto klass 
    public class Auto
    {
        public string Mudel;
        public double KutuseKulu;       // liitrit 100 km kohta
        public double PaagisOnKutust;   // liitrit paagis praegu

        public Auto(string mudel, double kutuseKulu, double paagisOnKutust)
        {
            Mudel = mudel;
            KutuseKulu = kutuseKulu;
            PaagisOnKutust = paagisOnKutust;
        }

        // Arvutab, mitu kilomeetrit auto saab olemasoleva kütusega sõita
        public double ArvutaSoiduulatus()
        {
            return (PaagisOnKutust / KutuseKulu) * 100;
        }
    }
}
