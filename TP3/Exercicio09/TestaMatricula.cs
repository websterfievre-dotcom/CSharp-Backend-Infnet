/*
 * TP3 — Exercício 9: Testando a Classe de Matrícula
 * Enunciado: Instancie Matricula, atribua valores e demonstre Trancar, Reativar e ExibirInformacoes antes e depois.
 */
using System;

namespace TP3.Exercicio09;

public class TestaMatricula
{
    public static void Main(string[] args)
    {
        Matricula matricula = new Matricula();
        matricula.NomeDoAluno = "Webster";
        matricula.Curso = "Engenharia de Computação";
        matricula.NumeroMatricula = 1001;
        matricula.Situacao = "Ativa";
        matricula.DataInicial = "01/01/2025";
        matricula.ExibirInformacoes();
        matricula.Trancar();
        matricula.ExibirInformacoes();
        matricula.Reativar();
        matricula.ExibirInformacoes();
    }
}
