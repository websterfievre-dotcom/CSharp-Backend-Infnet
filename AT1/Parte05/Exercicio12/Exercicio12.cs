/* AT1 — Exercício 12: Formatos de exibição de contatos
 * Enunciado: Interface IContatoFormatter, classe base virtual e três subclasses para Markdown, tabela e texto puro; persistência contatos.txt.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte7;

internal class Exercicio12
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
                    List<Contato> contatos = new();
                    using (StreamReader leitor = new StreamReader(arquivo))
                    {
                        while (leitor.ReadLine() is string linha)
                        {
                            if (string.IsNullOrWhiteSpace(linha)) continue;
                            string[] dados = linha.Split(','); if (dados.Length != 3) { Console.WriteLine("Registro inválido."); continue; }
                            contatos.Add(new Contato(dados[0], dados[1], dados[2]));
                        }
                    }
                    if (contatos.Count == 0) { Console.WriteLine("Nenhum contato cadastrado."); continue; }
                    Console.WriteLine("1 - Markdown\n2 - Tabela\n3 - Texto Puro");
                    IContatoFormatter? formatter = Console.ReadLine() switch { "1" => new MarkdownFormatter(), "2" => new TabelaFormatter(), "3" => new RawTextFormatter(), _ => null };
                    if (formatter is null) Console.WriteLine("Formato inválido!"); else formatter.ExibirContatos(contatos);
                }
                else Console.WriteLine("Opção inválida.");
            }
            catch (IOException erro) { Console.WriteLine(erro.Message); }
            catch (UnauthorizedAccessException erro) { Console.WriteLine(erro.Message); }
        }
    }
}
