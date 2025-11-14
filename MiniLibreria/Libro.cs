using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniLibreria
{
    internal class Libro
    {
        public string Titolo { get; set; }
        public string Autore { get; set; }
        public int Pagine { get; set; }

        public Libro(string titolo, string autore, int pagine)
        {
            Titolo = titolo;
            Autore = autore;
            Pagine = pagine;
        }

        public override string ToString()
        {
            return $"{Titolo} di {Autore}, {Pagine} pagine";
        }
    }
}
