using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VrijemeApp
{
    public class VrijemeArgs : EventArgs
    {
        public VrijemeArgs()
        {
            ZadnjeOsvjezenje = DateTime.Now;
        }

        public DateTime ZadnjeOsvjezenje { get; }

        public string ZadnjeOsvjezenjePrikaz
        {
            get => $"Podaci osvjezeni su u : {ZadnjeOsvjezenje}";
        }
    }
}
