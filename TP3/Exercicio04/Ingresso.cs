/*
 * TP3 — Exercício 4: Testando a Classe Ingresso
 * Enunciado: Crie AppIngresso com Main, instancie Ingresso, atribua valores iniciais, altere preço e quantidade e exiba informações.
 */
using System;

namespace TP3.Exercicio04;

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
