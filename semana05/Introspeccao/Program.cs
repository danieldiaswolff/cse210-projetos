using System;

// Criatividade / além dos requisitos básicos:
// 1) Conta quantas vezes cada atividade foi feita e mostra o resumo ao sair.
// 2) Nas atividades de Reflexão e Listagem, as perguntas aleatórias não se
//    repetem até que todas tenham sido usadas pelo menos uma vez.
class Program
{
    static void Main(string[] args)
    {
        int vezesRespiracao = 0;
        int vezesReflexao = 0;
        int vezesListagem = 0;

        string escolha = "";

        while (escolha != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Opções:");
            Console.WriteLine("  1. Começar atividade de respiração");
            Console.WriteLine("  2. Começar atividade de reflexão");
            Console.WriteLine("  3. Começar atividade de listagem");
            Console.WriteLine("  4. Sair");
            Console.Write("Selecione uma escolha do menu: ");
            escolha = Console.ReadLine();

            if (escolha == "1")
            {
                AtividadeDeRespiracao atividade = new AtividadeDeRespiracao();
                atividade.Executar();
                vezesRespiracao++;
            }
            else if (escolha == "2")
            {
                AtividadeDeReflexao atividade = new AtividadeDeReflexao();
                atividade.Executar();
                vezesReflexao++;
            }
            else if (escolha == "3")
            {
                AtividadeDeListagem atividade = new AtividadeDeListagem();
                atividade.Executar();
                vezesListagem++;
            }
            else if (escolha != "4")
            {
                Console.WriteLine("Opção inválida. Pressione Enter para continuar.");
                Console.ReadLine();
            }
        }

        Console.Clear();
        Console.WriteLine("Resumo das atividades:");
        Console.WriteLine($"Respiração: {vezesRespiracao}");
        Console.WriteLine($"Reflexão: {vezesReflexao}");
        Console.WriteLine($"Listagem: {vezesListagem}");
        Console.WriteLine();
        Console.WriteLine("Até logo!");
    }
}
