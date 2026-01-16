using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Substitutie_monoalfabetica
{
    internal class Program
    {
        static string Alfabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        static string GenerareCheieAleatorie()
        {
            return new string(Alfabet.ToCharArray().OrderBy(s => Guid.NewGuid()).ToArray());
        }

        static string Cripteaza(string text, string cheie)
        {
            char[] rez = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                int index = Alfabet.IndexOf(text[i]);
                rez[i] = (index != -1) ? cheie[index] : text[i];
            }
            return new string(rez);
        }

        static string Decripteaza(string text, string cheie)
        {
            char[] rez = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                int index = cheie.IndexOf(text[i]);
                rez[i] = (index != -1) ? Alfabet[index] : text[i];
            }
            return new string(rez);
        }

        static void Main(string[] args)
        {
            string cheie = GenerareCheieAleatorie();
            Console.WriteLine($"Alfabet: {Alfabet}");
            Console.WriteLine($"Cheie:   {cheie}");

            string clar = Console.ReadLine().ToUpper();

            string criptat = Cripteaza(clar, cheie);
            Console.WriteLine($"Text Criptat: {criptat}");

            string decriptat = Decripteaza(criptat, cheie);
            Console.WriteLine($"Text Decriptat: {decriptat}");

        }
    }
}
