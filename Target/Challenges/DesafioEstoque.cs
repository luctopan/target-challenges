using System.Text.Json;

namespace Target.Challenges
{
    public class Produto
    {
        public int CodigoProduto { get; set; }
        public string DescricaoProduto { get; set; } = string.Empty;
        public int Estoque { get; set; }
    }

    public class DadosEstoque
    {
        public List<Produto> Estoque { get; set; } = null!;
    }

    public static class DesafioEstoque
    {
        public static void Executar()
        {
            const string caminhoArquivo = "Data/estoque.json";

            if (!File.Exists(caminhoArquivo))
            {
                Console.WriteLine($"Arquivo {caminhoArquivo} não encontrado.");
                return;
            }

            string jsonContent = File.ReadAllText(caminhoArquivo);
            var dadosEstoque = JsonSerializer.Deserialize<DadosEstoque>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            var listaProdutos = dadosEstoque!.Estoque;

            // Exemplos de movimentação
            RealizarMovimentacao(listaProdutos, 101, -50, "Venda Cliente A");
            RealizarMovimentacao(listaProdutos, 105, 10, "Compra Fornecedor B");
            RealizarMovimentacao(listaProdutos, 999, 1, "Produto Inexistente");
        }

        private static void RealizarMovimentacao(List<Produto> produtos, int codigo, int quantidade, string descricao)
        {
            var produto = produtos.FirstOrDefault(p => p.CodigoProduto == codigo);

            if (produto != null)
            {
                string idUnico = Guid.NewGuid().ToString().Substring(0, 8);
                produto.Estoque += quantidade;

                Console.WriteLine($"[ID: {idUnico}] {descricao} -> Produto: {produto.DescricaoProduto} | Novo Saldo: {produto.Estoque}");
            }
            else
            {
                Console.WriteLine($"Erro: Produto {codigo} não encontrado para movimentação '{descricao}'.");
            }
        }
    }
}