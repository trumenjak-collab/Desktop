using System;
using System.Collections.Generic;
using System.Text;

namespace Oglasnik
{
    internal class VideoOglas : Oglas
    {
        public string UrlVidea { get; set; }

        public override string Prikaz()
        {
            return base.Prikaz() + $"\nVideo: {UrlVidea}";
        }
    }
}