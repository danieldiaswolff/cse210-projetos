using System;
using System.Collections.Generic;
using System.Threading;

// Responsabilidade: guardar dados comuns e comportamentos compartilhados das atividades.
public class Atividade
{
    protected string _nome;
    protected string _descricao;
    protected int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
        _duracao = 0;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();
        Console.WriteLine($"Bem-vindo à atividade de {_nome}.");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();
        Console.Write("Por quantos segundos você gostaria que durasse essa atividade? ");
        string entrada = Console.ReadLine();
        _duracao = int.Parse(entrada);

        Console.Clear();
        Console.WriteLine("Prepare-se para começar...");
        ExibirProgresso(5);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Bom trabalho!!");
        ExibirProgresso(3);
        Console.WriteLine();
        Console.WriteLine($"Você concluiu a atividade de {_nome} por {_duracao} segundos.");
        ExibirProgresso(5);
    }

    public void ExibirProgresso(int segundos)
    {
        List<string> animacao = new List<string> { "|", "/", "-", "\\" };
        DateTime horaFinal = DateTime.Now.AddSeconds(segundos);

        int i = 0;
        while (DateTime.Now < horaFinal)
        {
            string simbolo = animacao[i];
            Console.Write(simbolo);
            Thread.Sleep(250);
            Console.Write("\b \b");

            i++;
            if (i >= animacao.Count)
            {
                i = 0;
            }
        }
    }

    public void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}
