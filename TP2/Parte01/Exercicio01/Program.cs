/*
 * TP2 — Exercício 1: Cálculo de Idade Precisa
 * Enunciado: Solicite a data de nascimento e calcule a idade exata em anos, meses e dias. Utilize DateTime, considere anos bissextos e formate a saída.
 */
using System;

namespace TP2.Parte01.Exercicio01;

public class Program
{
    public static void Main(string[] args)
    {
        DateTime hoje = DateTime.Today;
        DateTime nascimento = LerData("Nascimento (dd/MM/yyyy): ");
        if (nascimento > hoje) { Console.WriteLine("Data futura inválida."); return; }
        var (anos, meses, dias) = Intervalo(nascimento, hoje);
        Console.WriteLine($"Idade: {anos} anos, {meses} meses e {dias} dias.");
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
