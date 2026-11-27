using System;

// Responsabilidade: guardar e exibir os dados específicos de uma tarefa de matemática.
public class TarefaDeMatematica : Tarefa
{
    private string _secaoLivro;
    private string _problemas;

    public TarefaDeMatematica(string nomeEstudante, string topico, string secaoLivro, string problemas)
        : base(nomeEstudante, topico)
    {
        _secaoLivro = secaoLivro;
        _problemas = problemas;
    }

    public string ObterListaDeTarefas()
    {
        return $"Capítulo {_secaoLivro} Problemas {_problemas}";
    }
}
