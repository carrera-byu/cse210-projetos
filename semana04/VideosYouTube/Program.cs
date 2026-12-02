using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Como aprender C# do zero", "Victor", 600);
        video1.AdicionarComentario(new Comentario("Ana", "Muito bom, aprendi muito!"));
        video1.AdicionarComentario(new Comentario("Carlos", "Explica muito bem."));
        video1.AdicionarComentario(new Comentario("Maria", "Quero a parte 2!"));
        videos.Add(video1);

        Video video2 = new Video("Top 5 jogos de 2026", "Victor", 900);
        video2.AdicionarComentario(new Comentario("Joao", "Faltou meu jogo favorito."));
        video2.AdicionarComentario(new Comentario("Lucas", "O número 1 é o melhor mesmo."));
        video2.AdicionarComentario(new Comentario("Pedro", "Vídeo muito divertido!"));
        videos.Add(video2);

        Video video3 = new Video("Como fazer pão em casa", "Victor", 450);
        video3.AdicionarComentario(new Comentario("Julia", "Fiz e ficou perfeito!"));
        video3.AdicionarComentario(new Comentario("Fernanda", "Receita muito fácil."));
        video3.AdicionarComentario(new Comentario("Rafael", "Vou tentar no fim de semana."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Título: {video.GetTitulo()}");
            Console.WriteLine($"Autor: {video.GetAutor()}");
            Console.WriteLine($"Duração: {video.GetDuracaoSegundos()} segundos");
            Console.WriteLine($"Número de comentários: {video.GetNumeroDeComentarios()}");
            Console.WriteLine("Comentários:");

            foreach (Comentario comentario in video.GetComentarios())
            {
                Console.WriteLine($"- {comentario.GetNome()}: {comentario.GetTexto()}");
            }

            Console.WriteLine();
        }
    }
}