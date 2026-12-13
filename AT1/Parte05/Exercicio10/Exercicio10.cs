/* AT1 — Exercício 10: Jogo de adivinhação
 * Enunciado: Adivinhe número de 1 a 50 em cinco tentativas, trate entradas inválidas.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte6;

internal class Exercicio10
{
    public static void Main(string[] args)
    {
        int secreto = new Random().Next(1, 51);
        int tentativa = 1;
        while (tentativa <= 5)
        {
            Console.Write($"Tentativa {tentativa}/5: ");
            string? entrada = Console.ReadLine(); if (entrada is null) return;
            try { int numero = int.Parse(entrada); if (numero < 1 || numero > 50) { Console.WriteLine("Erro: digite um número entre 1 e 50."); continue; } if (numero == secreto) { Console.WriteLine("Parabéns! Você acertou!"); return; } Console.WriteLine(numero < secreto ? "O número secreto é maior." : "O número secreto é menor."); tentativa++; }
            catch (FormatException) { Console.WriteLine("Digite apenas números inteiros."); }
            catch (OverflowException) { Console.WriteLine("Número fora do intervalo."); }
        }
        Console.WriteLine($"O número era {secreto}.");
    }
}
