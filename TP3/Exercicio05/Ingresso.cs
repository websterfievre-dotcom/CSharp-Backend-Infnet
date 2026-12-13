/*
 * TP3 — Exercício 5: Criando Métodos de Propriedade (Getters e Setters)
 * Enunciado: Crie GetNomeDoShow, GetPreco, GetQuantidadeDisponivel e os respectivos setters. Demonstre SetPreco(200.0) e GetPreco. Explique sua utilidade.
 */
using System;

namespace TP3.Exercicio05;

public class Ingresso
{
    private string nomeDoShow = "";
    private double preco;
    private int quantidadeDisponivel;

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
