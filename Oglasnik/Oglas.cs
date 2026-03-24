using System;
using System.Collections.Generic;
using System.Text;

namespace Oglasnik
{
    internal class Oglas
    {
        public string Naslov { get; set; }
        public string Opis { get; set; }
        public DateTime DatumObjave { get; set; }

        public virtual string Prikaz()
        {
            return $"{Naslov} ({DatumObjave.Year})\n{Opis}";
        }
    }
}