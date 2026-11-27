using System;

// Responsabilidade: guardar o nome do estudante e o tópico da tarefa.
public class Tarefa
{
    private string _nomeEstudante;
    private string _topico;

    public Tarefa(string nomeEstudante, string topico)
    {
        _nomeEstudante = nomeEstudante;
        _topico = topico;
    }

    public string ObterResumo()
    {
        return $"{_nomeEstudante} - {_topico}";
    }

    public string ObterNomeEstudante()
    {
        return _nomeEstudante;
    }
}
