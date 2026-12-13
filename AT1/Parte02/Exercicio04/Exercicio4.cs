/* AT1 — Exercício 4: Próximo aniversário
 * Enunciado: Calcule dias até aniversário com DateTime, anos bissextos e aviso se menos de sete dias.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte2;

internal class Exercicio4
{
    public static void Main(string[] args)
    {
        Console.Write("Nascimento (dd/MM/yyyy): ");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var nascimento) || nascimento > DateTime.Today) { Console.WriteLine("Data inválida."); return; }
        DateTime hoje = DateTime.Today;
        DateTime proximo = nascimento.AddYears(hoje.Year - nascimento.Year);
        if (proximo < hoje) proximo = nascimento.AddYears(hoje.Year - nascimento.Year + 1);
        int dias = (proximo - hoje).Days;
        Console.WriteLine($"Faltam {dias} dias para o seu próximo aniversário.");
        if (dias < 7) Console.WriteLine("Seu aniversário está chegando!");
    }
}
