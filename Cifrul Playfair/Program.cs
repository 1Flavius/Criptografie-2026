using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cifrul_Playfair
{
    internal class Program
    {
        static char[,] GenereazaMatrice(string cheie)
        {
            string alfabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";
            string deAdaugat = (cheie + alfabet).Replace("J", "I");
            string finala = "";

            foreach (char c in deAdaugat)
            {
                if (!finala.Contains(c)) finala += c;
            }

            char[,] matrice = new char[5, 5];
            for (int i = 0; i < 25; i++)
                matrice[i / 5, i % 5] = finala[i];

            return matrice;
        }

        static string PregatesteText(string text)
        {
            text = text.Replace("J", "I").Replace(" ", "");
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                sb.Append(text[i]);
                if (i + 1 < text.Length && text[i] == text[i + 1])
                {
                    sb.Append('X');
                }
            }

            if (sb.Length % 2 != 0) sb.Append('X');
            return sb.ToString();
        }

        static string Proceseaza(string text, char[,] mat, bool criptare)
        {
            string pregatit = criptare ? PregatesteText(text) : text;
            StringBuilder rezultat = new StringBuilder();
            int shift = criptare ? 1 : 4;

            for (int i = 0; i < pregatit.Length; i += 2)
            {
                char a = pregatit[i], b = pregatit[i + 1];
                var p1 = GasestePozitie(mat, a);
                var p2 = GasestePozitie(mat, b);

                if (p1.r == p2.r) 
                {
                    rezultat.Append(mat[p1.r, (p1.c + shift) % 5]);
                    rezultat.Append(mat[p2.r, (p2.c + shift) % 5]);
                }
                else if (p1.c == p2.c) 
                {
                    rezultat.Append(mat[(p1.r + shift) % 5, p1.c]);
                    rezultat.Append(mat[(p2.r + shift) % 5, p2.c]);
                }
                else 
                {
                    rezultat.Append(mat[p1.r, p2.c]);
                    rezultat.Append(mat[p2.r, p1.c]);
                }
            }
            return rezultat.ToString();
        }

        static (int r, int c) GasestePozitie(char[,] mat, char l)
        {
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    if (mat[i, j] == l) return (i, j);
            return (-1, -1);
        }

        static void AfiseazaMatrice(char[,] mat)
        {
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++) Console.Write(mat[i, j] + " ");
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            string cheie = Console.ReadLine().ToUpper();

            string textClar = Console.ReadLine().ToUpper();

            char[,] matrice = GenereazaMatrice(cheie);
            AfiseazaMatrice(matrice);

            string textCriptat = Proceseaza(textClar, matrice, true);
            Console.WriteLine("\nText Criptat: " + textCriptat);

            string textDecriptat = Proceseaza(textCriptat, matrice, false);
            Console.WriteLine("Text Decriptat: " + textDecriptat);
        }
    }
}
