/* AT1 — Exercício 5: Tempo restante para formatura
 * Enunciado: Leia data atual, rejeite datas futuras e calcule anos, meses e dias até formatura; avise se menos de seis meses ou se passou.
 */
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace AT.Parte2;

internal class Exercicio5
{
    public static void Main(string[] args)
    {
        DateTime dataFormatura = new DateTime(2027, 12, 15);
        Console.Write("Digite a data atual (dd/MM/yyyy): ");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dataAtual)) { Console.WriteLine("Data inválida."); return; }
        if (dataAtual > DateTime.Today) { Console.WriteLine("Erro: A data informada não pode ser no futuro!"); return; }
        if (dataAtual > dataFormatura) { Console.WriteLine("Parabéns! Você já deveria estar formado!"); return; }
        int anos = dataFormatura.Year - dataAtual.Year;
        if (dataAtual.AddYears(anos) > dataFormatura) anos--;
        DateTime marco = dataAtual.AddYears(anos);
        int meses = 0;
        while (meses < 11 && marco.AddMonths(meses + 1) <= dataFormatura) meses++;
        int dias = (dataFormatura - marco.AddMonths(meses)).Days;
        Console.WriteLine($"Faltam {anos} anos, {meses} meses e {dias} dias para sua formatura!");
        if (dataAtual > dataFormatura.AddMonths(-6)) Console.WriteLine("A reta final chegou! Prepare-se para a formatura!");
    }
}
