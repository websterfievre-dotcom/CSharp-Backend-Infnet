/*
 * TP3 — Exercício 5: Criando Métodos de Propriedade (Getters e Setters)
 * Enunciado: Crie GetNomeDoShow, GetPreco, GetQuantidadeDisponivel e os respectivos setters. Demonstre SetPreco(200.0) e GetPreco. Explique sua utilidade.
 */
using System;

namespace TP3.Exercicio05;

public class AppIngresso
{
    public static void Main(string[] args)
    {
        Ingresso ingresso = new Ingresso();
        ingresso.SetNomeDoShow("Festival de Música");
        ingresso.SetPreco(150.0);
        ingresso.SetQuantidadeDisponivel(100);
        ingresso.SetPreco(200.0);
        Console.WriteLine($"Show: {ingresso.GetNomeDoShow()}");
        Console.WriteLine($"Preço: {ingresso.GetPreco():F2}");
        Console.WriteLine($"Quantidade: {ingresso.GetQuantidadeDisponivel()}");
    }
}
