using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video();
        video1._titulo = "Como aprender C# do zero";
        video1._autor = "Dev Brasil";
        video1._duracaoSegundos = 720;

        Comentario c1 = new Comentario();
        c1._nome = "Ana";
        c1._texto = "Explicação bem clara, obrigada!";
        video1.AdicionarComentario(c1);

        Comentario c2 = new Comentario();
        c2._nome = "Carlos";
        c2._texto = "Esse vídeo me ajudou muito na faculdade.";
        video1.AdicionarComentario(c2);

        Comentario c3 = new Comentario();
        c3._nome = "Beatriz";
        c3._texto = "Poderia fazer um sobre classes também?";
        video1.AdicionarComentario(c3);

        videos.Add(video1);

        Video video2 = new Video();
        video2._titulo = "Abstração na programação orientada a objetos";
        video2._autor = "Código Limpo";
        video2._duracaoSegundos = 540;

        Comentario c4 = new Comentario();
        c4._nome = "Diego";
        c4._texto = "Agora entendi a diferença entre classe e objeto.";
        video2.AdicionarComentario(c4);

        Comentario c5 = new Comentario();
        c5._nome = "Fernanda";
        c5._texto = "Ótimos exemplos práticos.";
        video2.AdicionarComentario(c5);

        Comentario c6 = new Comentario();
        c6._nome = "Hugo";
        c6._texto = "Salvei nos favoritos.";
        video2.AdicionarComentario(c6);

        Comentario c7 = new Comentario();
        c7._nome = "Julia";
        c7._texto = "Muito bom para quem está começando.";
        video2.AdicionarComentario(c7);

        videos.Add(video2);

        Video video3 = new Video();
        video3._titulo = "Listas em C# na prática";
        video3._autor = "Programação Fácil";
        video3._duracaoSegundos = 480;

        Comentario c8 = new Comentario();
        c8._nome = "Lucas";
        c8._texto = "Consegui fazer o exercício depois desse vídeo.";
        video3.AdicionarComentario(c8);

        Comentario c9 = new Comentario();
        c9._nome = "Marina";
        c9._texto = "Gostei do ritmo da explicação.";
        video3.AdicionarComentario(c9);

        Comentario c10 = new Comentario();
        c10._nome = "Pedro";
        c10._texto = "Pode gravar um sobre dicionários?";
        video3.AdicionarComentario(c10);

        videos.Add(video3);

        Video video4 = new Video();
        video4._titulo = "Encapsulamento com exemplos reais";
        video4._autor = "Tech Academy";
        video4._duracaoSegundos = 660;

        Comentario c11 = new Comentario();
        c11._nome = "Rafael";
        c11._texto = "Finalmente entendi private e public.";
        video4.AdicionarComentario(c11);

        Comentario c12 = new Comentario();
        c12._nome = "Sofia";
        c12._texto = "Exemplo da conta bancária foi excelente.";
        video4.AdicionarComentario(c12);

        Comentario c13 = new Comentario();
        c13._nome = "Tiago";
        c13._texto = "Conteúdo direto ao ponto.";
        video4.AdicionarComentario(c13);

        videos.Add(video4);

        foreach (Video video in videos)
        {
            video.Exibir();
        }
    }
}
