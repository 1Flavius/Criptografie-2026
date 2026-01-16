using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cifrul_Cezar
{
    internal class Program
    {
        static string Proceseaza(string input, int shift)
        {
            char[] buffer = input.ToCharArray();

            for (int i = 0; i < buffer.Length; i++)
            {
                char c = buffer[i];

                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';

                    int pozitieNoua = (c - offset + shift) % 26;
                    if (pozitieNoua < 0) pozitieNoua += 26;

                    buffer[i] = (char)(pozitieNoua + offset);
                }
            }

            return new string(buffer);
        }

        static void Criptanaliza(string textCriptat)
        {
            for (int i = 1; i < 4; i++)
            {
                Console.WriteLine($"Salt -{i}: {Proceseaza(textCriptat, -i)}");
            }
        }

        static void Main(string[] args)
        {
            string text = Console.ReadLine();

            // Criptare
            string criptat = Proceseaza(text, 3);
            Console.WriteLine($"\nText Criptat (+3): {criptat}");

            // Decriptare
            string decriptat = Proceseaza(criptat, -3);
            Console.WriteLine($"Text Decriptat (-3): {decriptat}");

            // Criptanaliza
            Criptanaliza(criptat);
        }
    }
}
