/*
 * TP3 — Exercício 4: Testando a Classe Ingresso
 * Enunciado: Crie AppIngresso com Main, instancie Ingresso, atribua valores iniciais, altere preço e quantidade e exiba informações.
 */
using System;

namespace TP3.Exercicio04;

public class AppIngresso
{
    public static void Main(string[] args)
    {
        Ingresso ingresso = new Ingresso();
        ingresso.nomeDoShow = "Festival de Música";
        ingresso.preco = 150.0;
        ingresso.quantidadeDisponivel = 100;
        ingresso.AlterarPreco(200.0);
        ingresso.AlterarQuantidade(80);
        ingresso.ExibirInformacoes();
    }
}
