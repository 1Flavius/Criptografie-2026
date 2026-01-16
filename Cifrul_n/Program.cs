using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cifrul_n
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

        static void Criptanaliza(string ciphertext)
        {
            
            for (int cheiePosibila = 0; cheiePosibila < 26; cheiePosibila++)
            {
                string incercare = Proceseaza(ciphertext, -cheiePosibila);
                Console.WriteLine($"Cheia n={cheiePosibila:D2} | Rezultat: {incercare}");
            }
        }
        static void Main(string[] args)
        {
            string textOriginal = Console.ReadLine();

            if (!int.TryParse(Console.ReadLine(), out int n)) n = 3;

            // Criptare
            string textCriptat = Proceseaza(textOriginal, n);
            Console.WriteLine($"\nText Criptat (+{n}): {textCriptat}");

            // Decriptare 
            string textDecriptat = Proceseaza(textCriptat, -n);
            Console.WriteLine($"Text Decriptat (-{n}): {textDecriptat}");

            // Criptanaliză
            Criptanaliza(textCriptat);
        }
    }
}
