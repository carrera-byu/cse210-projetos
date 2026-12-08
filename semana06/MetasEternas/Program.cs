using System;

// CRIATIVIDADE / ALÉM DOS REQUISITOS:
// 1. Sistema de Níveis: A cada 1000 pontos sobe de nível e ganha um título (Iniciante, Guerreiro Eterno, Unicórnio Ninja Lendário)
// 2. Meta Negativa: Novo tipo de meta para maus hábitos, que tira pontos em vez de dar
// 3. Títulos divertidos de gamificação para manter a motivação

class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();
        gerenciador.Iniciar();
    }
}