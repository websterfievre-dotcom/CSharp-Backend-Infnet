/* AT1 — Exercício 11: Cadastro de contatos
 * Enunciado: Menu de cadastro e listagem de nome, telefone e email em contatos.txt com StreamReader e StreamWriter.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte6;

internal class Exercicio11
{
    public static void Main(string[] args)
    {
        const string arquivo = "contatos.txt";
        while (true)
        {
            Console.WriteLine("1 - Adicionar novo contato\n2 - Listar contatos cadastrados\n3 - Sair");
            string? opcao = Console.ReadLine(); if (opcao is null or "3") return;
            try
            {
                if (opcao == "1")
                {
                    Console.Write("Nome: "); string nome = Console.ReadLine() ?? "";
                    Console.Write("Telefone: "); string telefone = Console.ReadLine() ?? "";
                    Console.Write("Email: "); string email = Console.ReadLine() ?? "";
                    if (new[] {nome, telefone, email}.Any(x => string.IsNullOrWhiteSpace(x) || x.Contains(','))) { Console.WriteLine("Dados inválidos."); continue; }
                    using StreamWriter escritor = File.AppendText(arquivo); escritor.WriteLine($"{nome},{telefone},{email}"); Console.WriteLine("Contato cadastrado com sucesso!");
                }
                else if (opcao == "2")
                {
                    if (!File.Exists(arquivo)) { Console.WriteLine("Nenhum contato cadastrado."); continue; }
                    int total = 0;
                    using (StreamReader leitor = new StreamReader(arquivo))
                    {
                        while (leitor.ReadLine() is string linha)
                        {
                            if (string.IsNullOrWhiteSpace(linha)) continue;
                            string[] dados = linha.Split(','); if (dados.Length != 3) { Console.WriteLine("Registro inválido."); continue; }
                            Console.WriteLine($"Nome: {dados[0]} | Telefone: {dados[1]} | Email: {dados[2]}"); total++;
                        }
                    }
                    if (total == 0) Console.WriteLine("Nenhum contato cadastrado.");
                }
                else Console.WriteLine("Opção inválida.");
            }
            catch (IOException erro) { Console.WriteLine(erro.Message); }
            catch (UnauthorizedAccessException erro) { Console.WriteLine(erro.Message); }
        }
    }
}
