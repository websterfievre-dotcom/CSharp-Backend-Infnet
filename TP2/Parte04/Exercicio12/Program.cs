/*
 * TP2 — Exercício 12: Jogo de Adivinhação
 * Enunciado: Gere um número aleatório de 1 a 100 com Random. Permita múltiplos palpites usando um laço e informe se são maiores ou menores até acertar.
 */
using System;

namespace TP2.Parte04.Exercicio12;

public class Program
{
    public static void Main(string[] args)
    {
        int secreto = new Random().Next(1, 101);
        while (true)
        {
            Console.Write("Palpite (1 a 100): ");
            string? entrada = Console.ReadLine();
            if (entrada is null) return;
            if (!int.TryParse(entrada, out int palpite) || palpite < 1 || palpite > 100) { Console.WriteLine("Palpite inválido."); continue; }
            if (palpite == secreto) { Console.WriteLine("Parabéns! Você acertou."); break; }
            if (palpite > secreto) Console.WriteLine("Seu palpite é maior que o número secreto.");
            else Console.WriteLine("Seu palpite é menor que o número secreto.");
        }
    }
}
