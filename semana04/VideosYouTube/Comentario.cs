using System;

// Responsabilidade: guardar o nome da pessoa e o texto do comentário.
public class Comentario
{
    public string _nome = "";
    public string _texto = "";

    public void Exibir()
    {
        Console.WriteLine($"{_nome}: {_texto}");
    }
}
