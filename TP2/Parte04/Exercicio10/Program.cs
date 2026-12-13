/*
 * TP2 — Exercício 10: Contagem Regressiva
 * Enunciado: Solicite um número e exiba uma contagem regressiva até 0 usando um laço, com números separados por vírgula.
 */
using System;

namespace TP2.Parte04.Exercicio10;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Número não negativo: ");
        if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 0) { Console.WriteLine("Número inválido."); return; }
        for (int i = numero; i >= 0; i--)
        {
            Console.Write(i);
            if (i > 0) Console.Write(", ");
        }
        Console.WriteLine();
    }
}
