using System;

// Criatividade / além dos requisitos básicos:
// 1) Sistema de níveis: a cada 500 pontos o jogador sobe de nível.
// 2) Títulos de gamificação (Iniciante, Aprendiz, Discípulo, Guerreiro, Lenda).
// 3) Mensagem especial quando o jogador sobe de nível ao registrar um evento.
class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}
