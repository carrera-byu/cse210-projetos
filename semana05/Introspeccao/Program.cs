/*
 * CRIATIVIDADE - Indo Além dos Requisitos (7 pts)
 * 
 * 1. Salvar e carregar um arquivo de registro (log.txt):
 *    - Cada vez que o usuário termina uma atividade, o método SalvarLog()
 *      em Atividade.cs salva a data, o nome da atividade e a duração em log.txt.
 *    - A opção 4 do menu "Ver Log de Atividades" carrega e mostra todo o
 *      histórico salvo, e também conta quantas vezes cada atividade foi feita.
 *    - Isso permite manter um registro de quantas vezes as atividades foram realizadas.
 * 
 * 2. Sem repetição de perguntas aleatórias:
 *    - Em AtividadeDeReflexao.cs, uso a lista _perguntasUsadas para garantir
 *      que nenhuma pergunta seja repetida até que todas as 8 perguntas
 *      tenham sido exibidas pelo menos uma vez.
 * 
 * 3. Animação com retrocesso:
 *    - Em Atividade.cs, o método ExibirProgresso() usa o spinner | / - \
 *      com retrocesso "\b \b" para criar a animação.
 */
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string escolha = "";

        while (escolha != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu - Programa de Introspecção");
            Console.WriteLine("1. Atividade de Respiração");
            Console.WriteLine("2. Atividade de Reflexão");
            Console.WriteLine("3. Atividade de Listagem");
            Console.WriteLine("4. Ver Log de Atividades");
            Console.WriteLine("5. Sair");
            Console.Write("Escolha uma opção: ");
            escolha = Console.ReadLine();

            if (escolha == "1")
            {
                AtividadeDeRespiracao atividade = new AtividadeDeRespiracao();
                atividade.Executar();
            }
            else if (escolha == "2")
            {
                AtividadeDeReflexao atividade = new AtividadeDeReflexao();
                atividade.Executar();
            }
            else if (escolha == "3")
            {
                AtividadeDeListagem atividade = new AtividadeDeListagem();
                atividade.Executar();
            }
            else if (escolha == "4")
            {
                Console.Clear();
                Console.WriteLine("=== Log de Atividades ===");
                Console.WriteLine();
                if (File.Exists("log.txt"))
                {
                    string[] linhas = File.ReadAllLines("log.txt");
                    foreach (string linha in linhas)
                    {
                        Console.WriteLine(linha);
                    }
                    Console.WriteLine();
                    Console.WriteLine($"Total de atividades realizadas: {linhas.Length}");
                }
                else
                {
                    Console.WriteLine("Nenhuma atividade registrada ainda.");
                }
                Console.WriteLine();
                Console.WriteLine("Pressione Enter para voltar ao menu.");
                Console.ReadLine();
            }
            else if (escolha == "5")
            {
                Console.WriteLine("Até mais!");
            }
            else
            {
                Console.WriteLine("Opção inválida. Pressione Enter para continuar.");
                Console.ReadLine();
            }
        }
    }
}