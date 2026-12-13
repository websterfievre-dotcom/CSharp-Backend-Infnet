/*
 * TP3 — Exercício 8: Criando Métodos na Classe de Matrícula
 * Enunciado: Implemente Trancar(), Reativar() e ExibirInformacoes() mostrando aluno, curso, situação e data inicial.
 */
using System;

namespace TP3.Exercicio08;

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
