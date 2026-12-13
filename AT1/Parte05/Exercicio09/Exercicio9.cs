/* AT1 — Exercício 9: Controle de estoque
 * Enunciado: Menu inserir/listar/sair, arrays de até cinco produtos e persistência estoque.txt com StreamReader e StreamWriter.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte5;

internal class Exercicio9
{
    public static void Main(string[] args)
    {
        const string arquivo = "estoque.txt";
        string[] nomes = new string[5]; int[] quantidades = new int[5]; decimal[] precos = new decimal[5];
        while (true)
        {
            try
            {
                if (!File.Exists(arquivo)) using (File.CreateText(arquivo)) { }
                int total = 0; bool invalido = false;
                using (StreamReader leitor = new StreamReader(arquivo))
                {
                    while (leitor.ReadLine() is string linha)
                    {
                        if (string.IsNullOrWhiteSpace(linha)) continue;
                        var d = linha.Split(',');
                        if (total >= 5 || d.Length != 3 || !int.TryParse(d[1], out int q) || q < 0 || !decimal.TryParse(d[2], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal p) || p < 0) { invalido = true; continue; }
                        nomes[total] = d[0]; quantidades[total] = q; precos[total++] = p;
                    }
                }
                Console.WriteLine("1 - Inserir Produto\n2 - Listar Produtos\n3 - Sair");
                string? opcao = Console.ReadLine();
                if (opcao is null or "3") return;
                if (opcao == "2") { if (total == 0) Console.WriteLine("Nenhum produto cadastrado."); for (int i=0;i<total;i++) Console.WriteLine($"Produto: {nomes[i]} | Quantidade: {quantidades[i]} | Preço: R$ {precos[i]:F2}"); }
                else if (opcao == "1")
                {
                    if (invalido) { Console.WriteLine("Arquivo com registros inválidos."); continue; }
                    if (total >= 5) { Console.WriteLine("Limite de produtos atingido!"); continue; }
                    Console.Write("Nome: "); string nome = Console.ReadLine() ?? "";
                    Console.Write("Quantidade: "); bool qOk = int.TryParse(Console.ReadLine(), out int q);
                    Console.Write("Preço: "); bool pOk = decimal.TryParse(Console.ReadLine(), out decimal p);
                    if (string.IsNullOrWhiteSpace(nome) || nome.Contains(',') || !qOk || q < 0 || !pOk || p < 0) { Console.WriteLine("Dados inválidos."); continue; }
                    using StreamWriter escritor = File.AppendText(arquivo);
                    escritor.WriteLine($"{nome},{q},{p.ToString("F2", CultureInfo.InvariantCulture)}");
                }
                else Console.WriteLine("Opção inválida.");
            }
            catch (IOException erro) { Console.WriteLine(erro.Message); return; }
            catch (UnauthorizedAccessException erro) { Console.WriteLine(erro.Message); return; }
        }
    }
}
