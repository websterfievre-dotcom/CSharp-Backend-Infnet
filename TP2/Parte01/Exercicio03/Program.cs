/*
 * TP2 — Exercício 3: Diferença Entre Duas Datas
 * Enunciado: Solicite duas datas e calcule a diferença em dias, meses e anos. Utilize DateTime e TimeSpan e formate o intervalo.
 */
using System;

namespace TP2.Parte01.Exercicio03;

public class Program
{
    public static void Main(string[] args)
    {
        DateTime inicio = LerData("Primeira data (dd/MM/yyyy): ");
        DateTime fim = LerData("Segunda data (dd/MM/yyyy): ");
        if (inicio > fim) (inicio, fim) = (fim, inicio);
        TimeSpan total = fim - inicio;
        var (anos, meses, dias) = Intervalo(inicio, fim);
        Console.WriteLine($"Intervalo: {anos} anos, {meses} meses e {dias} dias.");
        Console.WriteLine($"Total de dias: {total.Days}");
    }

    static DateTime LerData(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime data))
                return data.Date;
            Console.WriteLine("Data inválida. Use dd/MM/yyyy.");
        }
    }
    static (int anos, int meses, int dias) Intervalo(DateTime inicio, DateTime fim)
    {
        int anos = fim.Year - inicio.Year;
        if (inicio.AddYears(anos) > fim) anos--;
        DateTime marco = inicio.AddYears(anos);
        int meses = 0;
        while (meses < 11 && marco.AddMonths(meses + 1) <= fim) meses++;
        int dias = (fim - marco.AddMonths(meses)).Days;
        return (anos, meses, dias);
    }
}
