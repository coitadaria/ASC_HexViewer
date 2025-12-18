using System;
using System.IO;

class Program
{
    static void Main()
    {

        string numeFisier = "test.txt";
        byte[] octeti = File.ReadAllBytes(numeFisier);
        Console.WriteLine("Programul afiseaza formatul hexazecimalal al fisierului dat.");
        Console.WriteLine($"Fisier: {numeFisier}.");
        Console.WriteLine($"Dimensiune: {octeti.Length} octeti.");

        AfiseazaHexViewer(octeti);
    }

    static void AfiseazaHexViewer(byte[] octeti)
    {
        for (int i = 0; i < octeti.Length; i += 16)
        {
            // Offset în hexazecimal cu 8 caractere
            Console.Write($"{i:X8}:  ");

            //  Prima parte/ Partea stângă (primi 8 octeți (0-7))
            AfiseazaHexOcteti(octeti, i, 0, 8);

            //Separator între cele două părți hexazecimale
            Console.Write("|");

            //  A doua parte /Partea dreaptă  (ultimii 8 octeți (8-15))
            AfiseazaHexOcteti(octeti, i, 8, 8);

            // Completează cu spații dacă linia e incompletă
            CompleteazaSpatiiHex(octeti, i);

            // Separator inainte de ASCII
            Console.Write(" |");

            // Partea ASCII
            AfiseazaParteaAscii(octeti, i);

            Console.WriteLine();
        }
    }

    static void AfiseazaHexOcteti(byte[] octeti, int startIndex, int offset, int count)
    {
        for (int j = 0; j < count; j++)
        {
            int index = startIndex + offset + j;
            if (index < octeti.Length)
            {
                Console.Write($"{octeti[index]:X2} "); // afseaza octetul in hexazecimal cu 2 cifre
            }
            else
            {
                Console.Write("   ");
            }
        }
    }

    static void CompleteazaSpatiiHex(byte[] octeti, int startIndex)
    {
        int octetiRamasi = octeti.Length - startIndex;
        if (octetiRamasi < 16)
        {
            int spatiiNecesare = (16 - octetiRamasi) * 3;  // vor fi 3 spatii pentru fiecare octet lipsă
            Console.Write(new string(' ', spatiiNecesare));
        }
    }

    static void AfiseazaParteaAscii(byte[] octeti, int startIndex)
    {
        for (int j = 0; j < 16 && startIndex + j < octeti.Length; j++)
        {
            byte b = octeti[startIndex + j];

            // Verifică dacă caracterul este afișabil intre 32 (spatiu) si 126 (~)
            if (b >= 32 && b <= 126)
            {
                Console.Write((char)b);
            }
            else
            { 
                Console.Write(".");
            }
        }
    }
}