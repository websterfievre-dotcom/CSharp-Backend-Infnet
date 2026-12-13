/*
 * TP3 — Exercício 1: Conceitos de Classe, Objeto, Campos e Métodos
 * Enunciado: Explique classe, objeto, campos e métodos. Declare uma classe com dois campos e um método que os utilize, e instancie um objeto.
 */
using System;

namespace TP3.Exercicio01;

public class Program
{
    public static void Main(string[] args)
    {
        Carro carro = new Carro();
        carro.Modelo = "Toyota";
        carro.Velocidade = 20;
        carro.Acelerar(10);
    }
}
