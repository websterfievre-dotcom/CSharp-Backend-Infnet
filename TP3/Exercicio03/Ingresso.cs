/*
 * TP3 — Exercício 3: Métodos Básicos da Classe Ingresso
 * Enunciado: Implemente AlterarPreco(double novoPreco), AlterarQuantidade(int novaQuantidade) e ExibirInformacoes().
 */
using System;

namespace TP3.Exercicio03;

public class Ingresso
{
    public string nomeDoShow = "";
    public double preco;
    public int quantidadeDisponivel;

    public void AlterarPreco(double novoPreco)
    {
        preco = novoPreco;
    }

    public void AlterarQuantidade(int novaQuantidade)
    {
        quantidadeDisponivel = novaQuantidade;
    }

    public void ExibirInformacoes()
    {
        Console.WriteLine($"Show: {nomeDoShow}");
        Console.WriteLine($"Preço: R$ {preco:F2}");
        Console.WriteLine($"Quantidade disponível: {quantidadeDisponivel}");
    }
}
