/*
 * TP2 — Exercício 7: Verificador de Número Par ou Ímpar
 * Enunciado: Solicite um inteiro e determine se é par ou ímpar usando estruturas condicionais.
 */
using System;

namespace TP2.Parte03.Exercicio07;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Número inteiro: ");
        if (!int.TryParse(Console.ReadLine(), out int numero)) { Console.WriteLine("Número inválido."); return; }
        if (numero % 2 == 0) Console.WriteLine("Par");
        else Console.WriteLine("Ímpar");
    }
}
