/*
 * TP3 — Exercício 9: Testando a Classe de Matrícula
 * Enunciado: Instancie Matricula, atribua valores e demonstre Trancar, Reativar e ExibirInformacoes antes e depois.
 */
using System;

namespace TP3.Exercicio09;

public class Matricula
{
    public string NomeDoAluno = "";
    public string Curso = "";
    public int NumeroMatricula;
    public string Situacao = "";
    public string DataInicial = "";

    public void Trancar() { Situacao = "Trancada"; }
    public void Reativar() { Situacao = "Ativa"; }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"Aluno: {NomeDoAluno}");
        Console.WriteLine($"Curso: {Curso}");
        Console.WriteLine($"Matrícula: {NumeroMatricula}");
        Console.WriteLine($"Situação: {Situacao}");
        Console.WriteLine($"Data inicial: {DataInicial}");
    }
}
