/* AT1 — Exercício 2: Cifrador de nome
 * Enunciado: Desloque letras duas posições usando array de caracteres; preserve espaços e acentos.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte2;

internal class Exercicio2
{
    public static void Main(string[] args)
    {
        Console.Write("Digite seu nome completo: ");
        string nome = Console.ReadLine() ?? "";
        char[] caracteres = nome.ToCharArray();
        for (int i = 0; i < caracteres.Length; i++)
        {
            char letra = caracteres[i];
            if (letra >= 'a' && letra <= 'z') caracteres[i] = (char)('a' + (letra - 'a' + 2) % 26);
            else if (letra >= 'A' && letra <= 'Z') caracteres[i] = (char)('A' + (letra - 'A' + 2) % 26);
        }
        Console.WriteLine($"Nome original: {nome}");
        Console.WriteLine($"Nome cifrado: {new string(caracteres)}");
    }
}
