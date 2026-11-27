using System;
using System.Collections.Generic;

// Responsabilidade: conduzir a atividade de reflexão.
public class AtividadeDeReflexao : Atividade
{
    private List<string> _reflexoes;
    private List<string> _perguntas;
    private List<string> _perguntasDisponiveis;
    private Random _aleatorio;

    public AtividadeDeReflexao()
        : base(
            "Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida."
        )
    {
        _aleatorio = new Random();

        _reflexoes = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência que se aplica a outras situações?",
            "O que você aprendeu sobre si mesmo por meio dessa experiência?",
            "Como você pode manter essa experiência em mente no futuro?"
        };

        _perguntasDisponiveis = new List<string>(_perguntas);
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        ExibirReflexoes();
        ExibirPerguntas();
        ExibirMensagemFinal();
    }

    public string ObterReflexoesAleatorias()
    {
        int indice = _aleatorio.Next(_reflexoes.Count);
        return _reflexoes[indice];
    }

    public string ObterPerguntasAleatorias()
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

    public void ExibirReflexoes()
    {
        Console.WriteLine("Considere a seguinte mensagem:");
        Console.WriteLine();
        Console.WriteLine($"--- {ObterReflexoesAleatorias()} ---");
        Console.WriteLine();
        Console.WriteLine("Quando estiver pronto, pressione Enter para continuar.");
        Console.ReadLine();
    }

    public void ExibirPerguntas()
    {
        Console.WriteLine("Agora reflita sobre cada uma das perguntas a seguir relacionadas a essa experiência.");
        Console.WriteLine("Você pode continuar pensando profundamente depois que o indicador de progresso desaparecer.");
        Console.WriteLine();

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);

        while (DateTime.Now < horaFinal)
        {
            Console.Write($"> {ObterPerguntasAleatorias()} ");
            ExibirProgresso(10);
            Console.WriteLine();
        }
    }
}
