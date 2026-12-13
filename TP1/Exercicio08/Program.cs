/*
 * TP1 — Exercício 8: Ler Entrada do Usuário
 *
 * Objetivo: Criar um programa que lê a entrada do usuário.
 * 1. Modifique Hello World para pedir o nome.
 * 2. Utilize Console.ReadLine() para capturar a entrada.
 * 3. Imprima Olá, [nome]! com o nome informado.
 * 4. Compile e execute para testar.
 */

using System;

namespace TP1.Exercicio08;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Digite seu nome: ");
        string? nome = Console.ReadLine();
        Console.WriteLine($"Olá, {nome}!");
    }
}
