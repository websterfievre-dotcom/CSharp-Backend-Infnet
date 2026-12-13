/* AT1 — Exercício 6: Cadastro de alunos
 * Enunciado: Classe Aluno com nome, matrícula, curso, média, ExibirDados e VerificarAprovacao (>=7).
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte3;

internal class Aluno { public string Nome {get;set;} = ""; public string Matricula {get;set;} = ""; public string Curso {get;set;} = ""; public double MediaNotas {get;set;} public string VerificarAprovacao() => MediaNotas >= 7 ? "Aprovado" : "Reprovado"; public void ExibirDados() { Console.WriteLine($"Nome: {Nome}\nMatrícula: {Matricula}\nCurso: {Curso}\nMédia: {MediaNotas:F1}\nSituação: {VerificarAprovacao()}"); } }
