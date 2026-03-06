using System;

namespace Lift
{
    internal class Lift
    {
        public string datum;
        public int kartya;
        public int indul;
        public int cel;

        public Lift(string datum, int kartya, int indul, int cel)
        {
            this.datum = datum;
            this.kartya = kartya;
            this.indul = indul;
            this.cel = cel;
        }
    }
}