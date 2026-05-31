using System;
using System.Collections.Generic;
using System.Linq;

namespace HomersekletProjekt
{
    public class HomersekletMero
    {
        private List<int> homersekletek;

        public HomersekletMero()
        {
            homersekletek = new List<int>();
        }

        public void Hozzaad(int homerseklet)
        {
            if (homerseklet < -50 || homerseklet > 50)
            {
                throw new ArgumentException("Érvénytelen hőmérséklet!");
            }

            homersekletek.Add(homerseklet);
        }

        public bool VanFagy()
        {
            return homersekletek.Any(x => x < 0);
        }

        public bool VanKanikula()
        {
            return homersekletek.Any(x => x >= 35);
        }

        public int MeresekSzama()
        {
            return homersekletek.Count;
        }

        // SZÁNDÉKOS HIBA
        public int Maximum()
        {
            return homersekletek.Min();
        }
    }
}