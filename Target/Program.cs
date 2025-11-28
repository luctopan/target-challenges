using Target.Challenges;

namespace Target
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== DESAFIO 1: COMISSÕES ===");
            DesafioComissoes.Executar();

            Console.WriteLine("\n=== DESAFIO 2: ESTOQUE ===");
            DesafioEstoque.Executar();

            Console.WriteLine("\n=== DESAFIO 3: JUROS ===");
            DesafioJuros.Executar();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}