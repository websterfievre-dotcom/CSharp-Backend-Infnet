/* AT1 — Exercício 8: Cadastro de funcionários
 * Enunciado: Funcionario com nome, cargo e salário base; Gerente herda e recebe bônus de 20%.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte4;

internal class Funcionario { public string Nome {get;set;} public string Cargo {get;set;} public decimal SalarioBase {get;set;} public Funcionario(string nome,string cargo,decimal salarioBase) { Nome=nome; Cargo=cargo; SalarioBase=salarioBase; } public virtual decimal CalcularSalario() => SalarioBase; public void ExibirDados() => Console.WriteLine($"Nome: {Nome}\nCargo: {Cargo}\nSalário: R$ {CalcularSalario():F2}"); }
