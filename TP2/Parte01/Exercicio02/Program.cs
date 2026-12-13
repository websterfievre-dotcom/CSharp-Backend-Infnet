/*
 * TP2 — Exercício 2: Dias até o Próximo Aniversário
 * Enunciado: Solicite a data de nascimento e informe quantos dias faltam para o próximo aniversário. Utilize DateTime e exiba o resultado em dias.
 */
using System;

namespace TP2.Parte01.Exercicio02;

public class Program
{
    public static void Main(string[] args)
    {
        DateTime hoje = DateTime.Today;
        DateTime nascimento = LerData("Nascimento (dd/MM/yyyy): ");
        if (nascimento > hoje) { Console.WriteLine("Data futura inválida."); return; }
        DateTime proximo = nascimento.AddYears(hoje.Year - nascimento.Year);
        if (proximo < hoje) proximo = nascimento.AddYears(hoje.Year - nascimento.Year + 1);
        Console.WriteLine($"Faltam {(proximo - hoje).Days} dias para o aniversário.");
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
}
