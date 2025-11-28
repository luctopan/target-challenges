using System.Text.Json;

namespace Target.Challenges
{
    public class Venda
    {
        public string Vendedor { get; set; } = string.Empty;
        public double Valor { get; set; }
    }

    public class DadosVendas
    {
        public List<Venda> Vendas { get; set; } = null!;
    }

    public static class DesafioComissoes
    {
        public static void Executar()
        {
            const string caminhoArquivo = "Data/vendas.json";
            if (!File.Exists(caminhoArquivo))
            {
                Console.WriteLine($"Arquivo {caminhoArquivo} não encontrado.");
                return;
            }

            string jsonContent = File.ReadAllText(caminhoArquivo);
            var dados = JsonSerializer.Deserialize<DadosVendas>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var relatorio = dados!.Vendas
                .GroupBy(v => v.Vendedor)
                .Select(g => new
                {
                    Vendedor = g.Key,
                    TotalComissao = g.Sum(v => CalcularRegraComissao(v.Valor))
                });

            foreach (var item in relatorio)
            {
                Console.WriteLine($"Vendedor: {item.Vendedor} | Comissão Total: R$ {item.TotalComissao:F2}");
            }
        }

        private static double CalcularRegraComissao(double valor)
        {
            if (valor < 100) return 0;
            if (valor < 500) return valor * 0.01;
            return valor * 0.05;
        }
    }
}