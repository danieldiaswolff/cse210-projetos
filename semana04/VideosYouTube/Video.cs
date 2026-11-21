using System;
using System.Collections.Generic;

// Responsabilidade: guardar título, autor, duração e a lista de comentários do vídeo.
public class Video
{
    public string _titulo = "";
    public string _autor = "";
    public int _duracaoSegundos;
    public List<Comentario> _comentarios = new List<Comentario>();

    public void AdicionarComentario(Comentario comentario)
    {
        _comentarios.Add(comentario);
    }

    public int ObterNumeroDeComentarios()
    {
        return _comentarios.Count;
    }

    public void Exibir()
    {
        Console.WriteLine($"Título: {_titulo}");
        Console.WriteLine($"Autor: {_autor}");
        Console.WriteLine($"Duração: {_duracaoSegundos} segundos");
        Console.WriteLine($"Número de comentários: {ObterNumeroDeComentarios()}");
        Console.WriteLine("Comentários:");

        foreach (Comentario comentario in _comentarios)
        {
            comentario.Exibir();
        }

        Console.WriteLine();
    }
}
