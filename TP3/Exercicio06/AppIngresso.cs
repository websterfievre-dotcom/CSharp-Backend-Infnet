/*
 * TP3 — Exercício 6: Adicionando Construtores à Classe Ingresso
 * Enunciado: Crie construtor obrigatório com nomeDoShow, preco e quantidadeDisponivel. Instancie e exiba o ingresso. Justifique o uso do construtor.
 */
using System;

namespace TP3.Exercicio06;

public class AppIngresso
{
    public static void Main(string[] args)
    {
        Ingresso ingresso = new Ingresso("Festival de Música", 200.0, 80);
        ingresso.ExibirInformacoes();
    }
}
