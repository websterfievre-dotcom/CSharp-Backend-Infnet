/* AT1 — Exercício 6: Cadastro de alunos
 * Enunciado: Classe Aluno com nome, matrícula, curso, média, ExibirDados e VerificarAprovacao (>=7).
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte3;

internal class Exercicio6
{
    public static void Main(string[] args)
    {
        Aluno aluno = new Aluno { Nome = "Webster Fievre", Matricula = "2026001", Curso = "Engenharia da Computação", MediaNotas = 8.5 };
        aluno.ExibirDados();
    }
}
