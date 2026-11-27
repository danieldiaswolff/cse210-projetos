using System;
using System.Collections.Generic;

// Responsabilidade: conduzir a atividade de listagem.
public class AtividadeDeListagem : Atividade
{
    private int _contador;
    private List<string> _perguntas;
    private List<string> _perguntasDisponiveis;
    private Random _aleatorio;

    public AtividadeDeListagem()
        : base(
            "Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área."
        )
    {
        _contador = 0;
        _aleatorio = new Random();

        _perguntas = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu o Espírito Santo neste mês?",
            "Quem são alguns dos seus heróis pessoais?"
        };

        _perguntasDisponiveis = new List<string>(_perguntas);
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine("Liste o máximo de respostas que puder para a pergunta a seguir:");
        Console.WriteLine($"--- {ObterPerguntaAleatoria()} ---");
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.WriteLine();

        List<string> itens = ObterListaDoUsuario();

        Console.WriteLine($"Você listou {_contador} itens!");
        ExibirMensagemFinal();
    }

    public string ObterPerguntaAleatoria()
    {
        if (_perguntasDisponiveis.Count == 0)
        {
            _perguntasDisponiveis = new List<string>(_perguntas);
        }

        int indice = _aleatorio.Next(_perguntasDisponiveis.Count);
        string pergunta = _perguntasDisponiveis[indice];
        _perguntasDisponiveis.RemoveAt(indice);
        return pergunta;
    }

    public List<string> ObterListaDoUsuario()
    {
        List<string> itens = new List<string>();
        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            Console.Write("> ");
            string item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                itens.Add(item);
            }
        }

        _contador = itens.Count;
        return itens;
    }
}
