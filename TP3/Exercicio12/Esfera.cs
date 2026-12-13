/*
 * TP3 — Exercício 12: Testando as Classes de Figuras
 * Enunciado: Instancie Circulo com raio 3 e Esfera com raio 5. Chame os métodos de cálculo e exiba os resultados, sem herança ou polimorfismo.
 */
using System;

namespace TP3.Exercicio12;

public class Esfera
{
    public double Raio;

    public double CalcularVolume()
    {
        return (4.0 / 3.0) * Math.PI * (Raio * Raio * Raio);
    }
}
