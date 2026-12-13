/* AT1 — Exercício 7: Banco digital
 * Enunciado: ContaBancaria com saldo privado, titular público, depósito e saque validados e ExibirSaldo.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte4;

internal class ContaBancaria { public string Titular {get;set;} private decimal saldo; public ContaBancaria(string titular) { Titular = titular; saldo = 0; } public void Depositar(decimal valor) { if (valor <= 0) { Console.WriteLine("O valor do depósito deve ser positivo!"); return; } saldo += valor; Console.WriteLine($"Depósito de R$ {valor:F2} realizado com sucesso!"); } public void Sacar(decimal valor) { if (valor <= 0) { Console.WriteLine("O valor do saque deve ser positivo!"); return; } if (valor > saldo) { Console.WriteLine("Saldo insuficiente para realizar o saque!"); return; } saldo -= valor; Console.WriteLine($"Saque de R$ {valor:F2} realizado com sucesso!"); } public void ExibirSaldo() => Console.WriteLine($"Saldo atual: R$ {saldo:F2}"); }
