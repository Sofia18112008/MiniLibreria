using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniLibreria
{
    internal class Libreria
    {
        public string Nome { get; set; }

        List<Libro> Libri = new List<Libro>();

        public Libreria(string nome, Libro libro) 
        { 
            Nome = nome;
            Libri.Add(libro);
        }

        public void AggiungiLibro(Libro libro)
        {
            Libri.Add(libro);
        }

        public void RimuoviLibro(Libro libro)
        {
            Libri.Remove(libro);
        }

        public List<Libro> ElencaLibri()
        {
            return Libri;
        }
    }
}
