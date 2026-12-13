/*
 * TP1 — Exercício 7: Depurar um Programa Simples
 *
 * Objetivo: Identificar erros de compilação e usar a depuração.
 * 1. Introduza Console.Writeline("Hello, world!");.
 * 2. Compile e observe as mensagens de erro.
 * 3. Corrija Writeline para WriteLine.
 * 4. Coloque um breakpoint após a correção.
 * 5. Execute em modo de depuração e observe fluxo e variáveis.
 * 6. Anote erro, correção e observações.
 */

using System;

namespace TP1.Exercicio07;

public class Program
{
    public static void Main(string[] args)
    {
        // Erro proposital (descomente para testar): Console.Writeline("Hello, world!");
        string mensagem = "Hello, world!";
        Console.WriteLine(mensagem); // Coloque um breakpoint aqui.
    }
}
