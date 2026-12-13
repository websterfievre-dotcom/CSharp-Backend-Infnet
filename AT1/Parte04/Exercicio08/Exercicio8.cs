/* AT1 — Exercício 8: Cadastro de funcionários
 * Enunciado: Funcionario com nome, cargo e salário base; Gerente herda e recebe bônus de 20%.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte4;

internal class Exercicio8
{
    public static void Main(string[] args)
    {
        Funcionario funcionario = new Funcionario("Carlos Silva", "Desenvolvedor", 5000m);
        Gerente gerente = new Gerente("Webster Fievre", 5000m);
        funcionario.ExibirDados(); gerente.ExibirDados();
    }
}
