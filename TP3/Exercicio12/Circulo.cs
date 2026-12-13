/*
 * TP3 — Exercício 12: Testando as Classes de Figuras
 * Enunciado: Instancie Circulo com raio 3 e Esfera com raio 5. Chame os métodos de cálculo e exiba os resultados, sem herança ou polimorfismo.
 */
using System;

namespace TP3.Exercicio12;

public class Circulo
{
    public double Raio;

    public double CalcularArea()
    {
        return Math.PI * (Raio * Raio);
    }
}
