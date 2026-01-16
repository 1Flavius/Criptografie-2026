using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Substitutia_polialfabetica
{
    internal class Program
    {
        static string alfabetNormal = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        static string[] tablouAlfabete = {
            "FRQSPYMHNJOELKDVAGXTIWBUZC", 
            "SWZCINJTELAFQUMKPXDOVBRGHY", 
            "CITYWLNZEVOMQGUPJFXBRAHSKD" 
        };

        static string Cripteaza(string text)
        {
            StringBuilder rezultat = new StringBuilder();
            int contorLitere = 0;

            foreach (char litera in text.ToUpper())
            {
                if (char.IsLetter(litera))
                {
                    
                    int pozitie = alfabetNormal.IndexOf(litera);

                   
                    int indexAlfabet = contorLitere % 3;
                    string alfabetCurent = tablouAlfabete[indexAlfabet];

                    
                    rezultat.Append(alfabetCurent[pozitie]);

                    
                    contorLitere++;
                }
                else
                {
                    rezultat.Append(litera);
                }
            }
            return rezultat.ToString();
        }

        static string Decripteaza(string text)
        {
            StringBuilder rezultat = new StringBuilder();
            int contorLitere = 0;

            foreach (char litera in text.ToUpper())
            {
                if (char.IsLetter(litera))
                {
                    
                    int indexAlfabet = contorLitere % 3;
                    string alfabetCurent = tablouAlfabete[indexAlfabet];

                    
                    int pozitieInAlfabetCriptat = alfabetCurent.IndexOf(litera);

                    
                    rezultat.Append(alfabetNormal[pozitieInAlfabetCriptat]);

                    contorLitere++;
                }
                else
                {
                    rezultat.Append(litera);
                }
            }
            return rezultat.ToString();
        }
        static void Main(string[] args)
        {
            string textInitial = "ABB BCC AB";
            Console.WriteLine("Text clar: " + textInitial);

            string textCriptat = Cripteaza(textInitial);
            Console.WriteLine("Text criptat: " + textCriptat);

            string textDecriptat = Decripteaza(textCriptat);
            Console.WriteLine("Text decriptat: " + textDecriptat);
        }
    }
}
