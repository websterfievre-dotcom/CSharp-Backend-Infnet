/* AT1 — Exercício 3: Calculadora matemática
 * Enunciado: Leia dois números e operação 1–4; valide entradas e divisão por zero.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte2;

internal class Exercicio3
{
    public static void Main(string[] args)
    {
        double numero1, numero2; int operacao;
        Console.Write("Digite o primeiro número: ");
        while (!double.TryParse(Console.ReadLine(), out numero1) || !double.IsFinite(numero1)) Console.Write("Número inválido. Digite novamente: ");
        Console.Write("Digite o segundo número: ");
        while (!double.TryParse(Console.ReadLine(), out numero2) || !double.IsFinite(numero2)) Console.Write("Número inválido. Digite novamente: ");
        Console.WriteLine("1 - Soma\n2 - Subtração\n3 - Multiplicação\n4 - Divisão");
        while (!int.TryParse(Console.ReadLine(), out operacao) || operacao < 1 || operacao > 4) Console.Write("Opção inválida: ");
        switch (operacao) { case 1: Console.WriteLine(numero1 + numero2); break; case 2: Console.WriteLine(numero1 - numero2); break; case 3: Console.WriteLine(numero1 * numero2); break; case 4: if (numero2 == 0) Console.WriteLine("Erro: não é possível dividir por zero."); else Console.WriteLine(numero1 / numero2); break; }
    }
}
