using System;
using System.Collections.Generic;
using System.Text;

namespace KonferenciaBerles
{
    public class Teremberles
    {
        public string CegNev { get; set; }

        public string TeremTipus { get; set; }

        public int BereltOrak { get; set; }

        public int ResztvevokSzama { get; set; }

        public bool Kaveszunet { get; set; }
        public Teremberles(string sor)
        {
            string[] adatok = sor.Split(';');

            CegNev = adatok[0];

           TeremTipus = adatok[1];

            BereltOrak = int.Parse(adatok[2]);

            ResztvevokSzama = int.Parse(adatok[3]);

            Kaveszunet = bool.Parse(adatok[4]);
        }
        public int Fizetendo()
        {
            int vegosszeg = 0;

            if (TeremTipus == "Kisterem")
            {
                vegosszeg = 12000;
            }

            else if (TeremTipus == "Nagyterem")
            {
                vegosszeg = 25000;
            }

            if(BereltOrak >=6)
            {
                vegosszeg = (int)(vegosszeg * 9/10);
            }
            return vegosszeg;
        }
        public override string ToString()
        {
            string Alma = Kaveszunet ? "Kávészünettel" : "Kávészünet nélkül";
            return $"{CegNev} ({TeremTipus}): {BereltOrak} éjszaka, {ResztvevokSzama} fő [{Alma}] - Fizetendő: {Fizetendo()} Ft";
        }
    }
    
}
