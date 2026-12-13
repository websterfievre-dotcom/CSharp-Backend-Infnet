/*
 * TP1 — Exercício 10: Uso de Variáveis e Tipos Simples
 *
 * Objetivo: Praticar declaração e impressão de variáveis.
 * 1. Declare uma string para nome e um int para idade.
 * 2. Atribua valores e imprima uma mensagem como Meu nome é [nome] e eu tenho [idade] anos.
 * 3. Compile e execute para verificar.
 */

using System;

namespace TP1.Exercicio10;

public class Program
{
    public static void Main(string[] args)
    {
        string nome = "Webster";
        int idade = 25;
        Console.WriteLine($"Meu nome é {nome} e eu tenho {idade} anos");
    }
}
