using System;
using System.Collections.Generic;
using System.Text;

namespace Oglasnik
{
    internal class SlikovniOglas : Oglas
    {
        public string UrlSlike { get; set; }

        public override string Prikaz()
        {
            return base.Prikaz() + $"\nSlika: {UrlSlike}";
        }
    }
}