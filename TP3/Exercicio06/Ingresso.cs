/*
 * TP3 — Exercício 6: Adicionando Construtores à Classe Ingresso
 * Enunciado: Crie construtor obrigatório com nomeDoShow, preco e quantidadeDisponivel. Instancie e exiba o ingresso. Justifique o uso do construtor.
 */
using System;

namespace TP3.Exercicio06;

public class Ingresso
{
    private string nomeDoShow;
    private double preco;
    private int quantidadeDisponivel;

    public Ingresso(string nomeDoShow, double preco, int quantidadeDisponivel)
    {
        this.nomeDoShow = nomeDoShow;
        this.preco = preco;
        this.quantidadeDisponivel = quantidadeDisponivel;
    }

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

    public string GetNomeDoShow() { return nomeDoShow; }
    public double GetPreco() { return preco; }
    public int GetQuantidadeDisponivel() { return quantidadeDisponivel; }

    public void SetNomeDoShow(string novoNome) { nomeDoShow = novoNome; }
    public void SetPreco(double novoPreco) { preco = novoPreco; }
    public void SetQuantidadeDisponivel(int novaQtd) { quantidadeDisponivel = novaQtd; }
}
