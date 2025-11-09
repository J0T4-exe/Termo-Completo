namespace TermoLib
{
    public class Estatisticas
    {
        public int TotalVitorias { get; set; }
        public int TotalDerrotas { get; set; }

        /// Array de 6 posições.
        /// [0] = vitórias na 1ª tentativa
        /// [1] = vitórias na 2ª tentativa
        /// ...
        /// [5] = vitórias na 6ª tentativa
        public int[] DistribuicaoVitorias { get; set; }

        public Estatisticas()
        {
            TotalVitorias = 0;
            TotalDerrotas = 0;
            // Inicializa o array com 6 posições, todas zeradas
            DistribuicaoVitorias = new int[6];
        }
    }
}