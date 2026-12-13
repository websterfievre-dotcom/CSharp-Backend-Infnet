/*
 * TP2 — Exercício 4: Formulário de Cadastro Simples
 * Enunciado: Solicite nome, idade, telefone e e-mail usando Console.ReadLine() e exiba os dados de forma organizada.
 */
using System;

namespace TP2.Parte02.Exercicio04;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Nome: ");
        string? nome = Console.ReadLine();
        Console.Write("Idade: ");
        if (!int.TryParse(Console.ReadLine(), out int idade) || idade < 0) { Console.WriteLine("Idade inválida."); return; }
        Console.Write("Telefone: ");
        string? telefone = Console.ReadLine();
        Console.Write("E-mail: ");
        string? email = Console.ReadLine();
        Console.WriteLine($"\nCadastro\nNome: {nome}\nIdade: {idade}\nTelefone: {telefone}\nE-mail: {email}");
    }
}
