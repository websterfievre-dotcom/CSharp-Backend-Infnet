/* AT1 — Exercício 8: Cadastro de funcionários
 * Enunciado: Funcionario com nome, cargo e salário base; Gerente herda e recebe bônus de 20%.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte4;

internal class Gerente : Funcionario { public Gerente(string nome,decimal salarioBase) : base(nome,"Gerente",salarioBase) {} public override decimal CalcularSalario() => SalarioBase * 1.20m; }
