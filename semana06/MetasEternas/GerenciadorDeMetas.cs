using System;
using System.Collections.Generic;
using System.IO;

// Responsabilidade: controlar o menu, a lista de metas e a pontuação.
public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private int _pontos;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void Iniciar()
    {
        string escolha = "";

        while (escolha != "6")
        {
            ExibirInfoJogador();
            Console.WriteLine();
            Console.WriteLine("Menu Opções:");
            Console.WriteLine("  1. Criar Nova Meta");
            Console.WriteLine("  2. Listar Metas");
            Console.WriteLine("  3. Salvar Metas");
            Console.WriteLine("  4. Carregar Metas");
            Console.WriteLine("  5. Registrar Evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma escolha do menu: ");
            escolha = Console.ReadLine();
            Console.WriteLine();

            if (escolha == "1")
            {
                CriarMeta();
            }
            else if (escolha == "2")
            {
                ListarDetalhesDasMetas();
            }
            else if (escolha == "3")
            {
                SalvarMetas();
            }
            else if (escolha == "4")
            {
                CarregarMetas();
            }
            else if (escolha == "5")
            {
                RegistrarEvento();
            }
            else if (escolha != "6")
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }

    public void ExibirInfoJogador()
    {
        int nivel = ObterNivel();
        string titulo = ObterTitulo(nivel);
        Console.WriteLine($"Você tem {_pontos} pontos.");
        Console.WriteLine($"Nível {nivel}: {titulo}");
    }

    public void ListarNomesDasMetas()
    {
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNome()}");
        }
    }

    public void ListarDetalhesDasMetas()
    {
        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesEmTexto()}");
        }
    }

    public void CriarMeta()
    {
        Console.WriteLine("Os tipos de Metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas");
        Console.Write("Qual tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine();
        Console.Write("Qual é uma breve descrição dela? ");
        string descricao = Console.ReadLine();
        Console.Write("Qual é a quantidade de pontos associada a essa meta? ");
        int pontos = int.Parse(Console.ReadLine());

        if (tipo == "1")
        {
            _metas.Add(new MetaSimples(nome, descricao, pontos));
        }
        else if (tipo == "2")
        {
            _metas.Add(new MetaEterna(nome, descricao, pontos));
        }
        else if (tipo == "3")
        {
            Console.Write("Quantas vezes essa meta precisa ser realizada para uma bonificação? ");
            int total = int.Parse(Console.ReadLine());
            Console.Write("Qual é a bonificação por realizá-la essa quantidade de vezes? ");
            int bonus = int.Parse(Console.ReadLine());
            _metas.Add(new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus));
        }
        else
        {
            Console.WriteLine("Tipo inválido.");
        }
    }

    public void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Não há metas para registrar.");
            return;
        }

        Console.WriteLine("As metas são:");
        ListarNomesDasMetas();
        Console.Write("Qual meta você realizou? ");
        int indice = int.Parse(Console.ReadLine()) - 1;

        if (indice < 0 || indice >= _metas.Count)
        {
            Console.WriteLine("Meta inválida.");
            return;
        }

        int nivelAntes = ObterNivel();
        int pontosGanhos = _metas[indice].RegistrarEvento();
        _pontos += pontosGanhos;

        Console.WriteLine($"Parabéns! Você ganhou {pontosGanhos} pontos!");
        Console.WriteLine($"Agora você tem {_pontos} pontos.");

        int nivelDepois = ObterNivel();
        if (nivelDepois > nivelAntes)
        {
            Console.WriteLine($"*** SUBIU DE NÍVEL! Agora você é Nível {nivelDepois}: {ObterTitulo(nivelDepois)} ***");
        }
    }

    public void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para a lista de metas? ");
        string nomeArquivo = Console.ReadLine();

        using (StreamWriter arquivo = new StreamWriter(nomeArquivo))
        {
            arquivo.WriteLine(_pontos);
            foreach (Meta meta in _metas)
            {
                arquivo.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine("Metas salvas.");
    }

    public void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo para a lista de metas? ");
        string nomeArquivo = Console.ReadLine();

        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(nomeArquivo);
        _metas.Clear();
        _pontos = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partesPrincipais = linhas[i].Split(":");
            string tipo = partesPrincipais[0];
            string[] partes = partesPrincipais[1].Split("|");

            if (tipo == "MetaSimples")
            {
                _metas.Add(new MetaSimples(
                    partes[0],
                    partes[1],
                    int.Parse(partes[2]),
                    bool.Parse(partes[3])
                ));
            }
            else if (tipo == "MetaEterna")
            {
                _metas.Add(new MetaEterna(
                    partes[0],
                    partes[1],
                    int.Parse(partes[2])
                ));
            }
            else if (tipo == "MetaDeListaDeTarefas")
            {
                _metas.Add(new MetaDeListaDeTarefas(
                    partes[0],
                    partes[1],
                    int.Parse(partes[2]),
                    int.Parse(partes[4]),
                    int.Parse(partes[3]),
                    int.Parse(partes[5])
                ));
            }
        }

        Console.WriteLine("Metas carregadas.");
    }

    private int ObterNivel()
    {
        return (_pontos / 500) + 1;
    }

    private string ObterTitulo(int nivel)
    {
        if (nivel >= 10)
        {
            return "Lenda Eterna";
        }
        if (nivel >= 7)
        {
            return "Guerreiro da Luz";
        }
        if (nivel >= 4)
        {
            return "Discípulo Fiel";
        }
        if (nivel >= 2)
        {
            return "Aprendiz Dedicado";
        }

        return "Iniciante da Jornada";
    }
}
