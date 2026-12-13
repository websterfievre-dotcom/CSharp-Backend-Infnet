/*
 * TP1 — Exercício 9: Uso de Variáveis e Tipos
 *
 * Objetivo: Praticar declaração de variáveis e entender tipos de dados.
 * 1. Declare int para idade, string para nome e double para altura.
 * 2. Atribua valores e imprima com Console.WriteLine.
 * 3. Compile e execute para verificar.
 */

using System;

namespace TP1.Exercicio09;

public class Program
{
    public static void Main(string[] args)
    {
        int idade = 25;
        string nome = "Webster";
        double altura = 1.75;
        Console.WriteLine($"Idade: {idade}");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Altura: {altura}");
    }
}
