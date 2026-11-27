using System;

// Responsabilidade: conduzir a atividade de respiração.
public class AtividadeDeRespiracao : Atividade
{
    public AtividadeDeRespiracao()
        : base(
            "Respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração."
        )
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime horaFinal = DateTime.Now.AddSeconds(_duracao);
        bool inspirar = true;

        while (DateTime.Now < horaFinal)
        {
            if (inspirar)
            {
                Console.WriteLine();
                Console.Write("Inspire...");
                ExibirContagemRegressiva(4);
            }
            else
            {
                Console.WriteLine();
                Console.Write("Expire...");
                ExibirContagemRegressiva(6);
            }

            inspirar = !inspirar;
        }

        ExibirMensagemFinal();
    }
}
