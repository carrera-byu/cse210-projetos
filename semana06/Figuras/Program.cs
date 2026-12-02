class Program
{
    static void Main(string[] args)
    {
        List<Forma> formas = new List<Forma>();

        formas.Add(new Quadrado("Vermelho", 4));
        formas.Add(new Retangulo("Azul", 5, 3));
        formas.Add(new Circulo("Verde", 2));

        foreach (Forma forma in formas)
        {
            Console.WriteLine($"Cor: {forma.ObterCor()} - Área: {forma.ObterArea()}");
        }
    }
}