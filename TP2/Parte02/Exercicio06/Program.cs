/*
 * TP2 — Exercício 6: Cálculo de IMC
 * Enunciado: Solicite peso e altura, calcule IMC = peso / (altura * altura) e classifique conforme as faixas de IMC.
 */
using System;

namespace TP2.Parte02.Exercicio06;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Peso (kg): ");
        if (!double.TryParse(Console.ReadLine(), out double peso) || !double.IsFinite(peso) || peso <= 0) { Console.WriteLine("Peso inválido."); return; }
        Console.Write("Altura (m): ");
        if (!double.TryParse(Console.ReadLine(), out double altura) || !double.IsFinite(altura) || altura <= 0) { Console.WriteLine("Altura inválida."); return; }
        double imc = peso / (altura * altura);
        string classe;
        if (imc < 18.5) classe = "Abaixo do peso";
        else if (imc < 25) classe = "Peso normal";
        else if (imc < 30) classe = "Sobrepeso";
        else if (imc < 35) classe = "Obesidade grau I";
        else if (imc < 40) classe = "Obesidade grau II";
        else classe = "Obesidade grau III";
        Console.WriteLine($"IMC: {imc:F2} — {classe}");
    }
}
