using System;

// Responsabilidade: meta que precisa ser cumprida várias vezes até um total.
public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;

    public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus)
        : base(nome, descricao, pontos)
    {
        _concluidas = 0;
        _total = total;
        _bonus = bonus;
    }

    public MetaDeListaDeTarefas(string nome, string descricao, int pontos, int total, int bonus, int concluidas)
        : base(nome, descricao, pontos)
    {
        _concluidas = concluidas;
        _total = total;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (_concluidas >= _total)
        {
            return 0;
        }

        _concluidas++;
        int pontosGanhos = _pontos;

        if (_concluidas == _total)
        {
            pontosGanhos += _bonus;
        }

        return pontosGanhos;
    }

    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }

    public override string ObterDetalhesEmTexto()
    {
        string caixa = EstaConcluida() ? "[X]" : "[ ]";
        return $"{caixa} {_nome} ({_descricao}) -- Concluída {_concluidas}/{_total} vezes";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaDeListaDeTarefas:{_nome}|{_descricao}|{_pontos}|{_bonus}|{_total}|{_concluidas}";
    }
}
