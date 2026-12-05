using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Figura> figuras = new List<Figura>();

        Quadrado quadrado = new Quadrado("Vermelho", 4);
        Retangulo retangulo = new Retangulo("Azul", 5, 3);
        Circulo circulo = new Circulo("Verde", 2);

        figuras.Add(quadrado);
        figuras.Add(retangulo);
        figuras.Add(circulo);

        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"A figura {figura.ObterCor()} tem área {figura.ObterArea()}");
        }
    }
}
