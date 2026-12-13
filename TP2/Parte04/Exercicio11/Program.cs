/*
 * TP2 — Exercício 11: Tabuada Interativa
 * Enunciado: Solicite um número e exiba sua tabuada de 1 a 10 usando um laço.
 */
using System;

namespace TP2.Parte04.Exercicio11;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Número inteiro: ");
        if (!int.TryParse(Console.ReadLine(), out int numero)) { Console.WriteLine("Número inválido."); return; }
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{numero} x {i} = {(long)numero * i}");
    }
}
