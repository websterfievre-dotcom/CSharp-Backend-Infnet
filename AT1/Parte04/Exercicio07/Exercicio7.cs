/* AT1 — Exercício 7: Banco digital
 * Enunciado: ContaBancaria com saldo privado, titular público, depósito e saque validados e ExibirSaldo.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte4;

internal class Exercicio7
{
    public static void Main(string[] args)
    {
        ContaBancaria conta = new ContaBancaria("Webster Fievre");
        Console.WriteLine($"Titular: {conta.Titular}");
        conta.Depositar(500); conta.ExibirSaldo(); conta.Sacar(700); conta.Sacar(200); conta.ExibirSaldo();
    }
}
