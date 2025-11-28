namespace Target.Challenges
{
    public static class DesafioJuros
    {
        public static void Executar()
        {
            // Inputs simulados
            double valorOriginal = 1000.00;

            DateTime dataVencimento = DateTime.Now.AddDays(-10); // 10 dias atrás

            double juros = Calcular(valorOriginal, dataVencimento);
            double total = valorOriginal + juros;

            Console.WriteLine($"Valor Original: {valorOriginal:C}");
            Console.WriteLine($"Vencimento: {dataVencimento:dd/MM/yyyy}");
            Console.WriteLine($"Juros (2.5% a.d): {juros:C}");
            Console.WriteLine($"Total a Pagar: {total:C}");
        }

        private static double Calcular(double valor, DateTime vencimento)
        {
            if (DateTime.Now <= vencimento) return 0;

            int diasAtraso = (DateTime.Now - vencimento).Days;
            return valor * 0.025 * diasAtraso;
        }
    }
}