using System.Text.Json;
using System.IO;
using System.Linq;

namespace TermoLib
{
    public class Letra
    {
        public Letra(char caracter, char cor)
        {
            Caracter = caracter;
            Cor = cor;
        }
        public char Caracter;
        public char Cor;
    }

    public class Termo
    {
        public List<string> palavras;
        public string palavraSorteada;
        public List<List<Letra>> tabuleiro;
        public Dictionary<char, char> teclado;
        public int palavraAtual;
        public bool JogoFinalizado;
        public Estatisticas Stats { get; private set; }
        private const string ARQUIVO_ESTATISTICAS = "estatisticas.json";

        private Random rnd;

        public Termo()
        {
            rnd = new Random();

            CarregaPalavras("Palavras Importadas.txt");
            CarregarEstatisticas();
            SorteiaPalavra();
            palavraAtual = 1;
            JogoFinalizado = false;
            tabuleiro = new List<List<Letra>>();
            teclado = new Dictionary<char, char>();
            for(int i=65; i<=90; i++)
            {
                teclado.Add((char)i, 'C');
            }
        }

        public void CarregaPalavras(string fileName)
        {
            palavras = File.ReadAllLines(fileName).Select(p => p.Trim().ToUpper()).Where(p => p.Length == 5).ToList();
  
        }
        public void SorteiaPalavra()
        {
            var index = rnd.Next(0, palavras.Count());
            palavraSorteada = palavras[index];
            System.Diagnostics.Debug.WriteLine($"Nova palavra: {palavraSorteada}");
        }

       
        public void ChecaPalavra(string palavra)
        {
            palavra = palavra.ToUpper(); 

            if (palavra.Length != 5)
                throw new Exception("Palavra com tamanho incorreto!");

            var coresResultado = new char[5]; 
            var letrasSecretaContagem = new Dictionary<char, int>();

            foreach (char c in palavraSorteada)
            {
                if (letrasSecretaContagem.ContainsKey(c))
                    letrasSecretaContagem[c]++;
                else
                    letrasSecretaContagem[c] = 1;
            }

            for (int i = 0; i < 5; i++)
            {
                char letraChute = palavra[i];
                if (letraChute == palavraSorteada[i])
                {
                    coresResultado[i] = 'V';
                    letrasSecretaContagem[letraChute]--;
                }
            }

            for (int i = 0; i < 5; i++)
            {
                if (coresResultado[i] == 'V')
                    continue;

                char letraChute = palavra[i];

                if (letrasSecretaContagem.ContainsKey(letraChute) && letrasSecretaContagem[letraChute] > 0)
                {
                    coresResultado[i] = 'A';
                    letrasSecretaContagem[letraChute]--;
                }
                else
                {
                    coresResultado[i] = 'P';
                }
            }
            var palavraTabuleiro = new List<Letra>();
            for (int i = 0; i < 5; i++)
            {
                char letraChute = palavra[i];
                char corResultado = coresResultado[i];
                palavraTabuleiro.Add(new Letra(letraChute, corResultado));
                char corAtualNoTeclado = teclado[letraChute];

                if (corResultado == 'V')
                {
                    teclado[letraChute] = 'V'; 
                }
                else if (corResultado == 'A' && corAtualNoTeclado != 'V')
                {
                    teclado[letraChute] = 'A'; 
                }
                else if (corResultado == 'P' && corAtualNoTeclado != 'V' && corAtualNoTeclado != 'A')
                {
                    teclado[letraChute] = 'P'; 
                }
            }

            tabuleiro.Add(palavraTabuleiro);

            if (palavra == palavraSorteada)
            {
                JogoFinalizado = true;
                Stats.TotalVitorias++;
                Stats.DistribuicaoVitorias[palavraAtual - 1]++;
                SalvarEstatisticas();
            }
            else if (palavraAtual == 6) 
            {
                JogoFinalizado = true;
                Stats.TotalDerrotas++;
                SalvarEstatisticas();
            }
            palavraAtual++;
        }

        public bool PalavraEhValida(string palavra)
        {
            return palavras.Contains(palavra);
        }

        public void Reiniciar()
        {
            palavraAtual = 1;
            JogoFinalizado = false;
            SorteiaPalavra();
            tabuleiro.Clear();
            teclado.Clear();
            for (int i = 65; i <= 90; i++)
            {
                teclado.Add((char)i, 'C');
            }
        }

        private void CarregarEstatisticas()
        {
            try
            {
                if (File.Exists(ARQUIVO_ESTATISTICAS))
                {
                    string json = File.ReadAllText(ARQUIVO_ESTATISTICAS);
                    Stats = JsonSerializer.Deserialize<Estatisticas>(json) ?? new Estatisticas();
                }
                else
                {
                    Stats = new Estatisticas();
                }
            }
            catch (Exception)
            {
                Stats = new Estatisticas();
            }
        }

        private void SalvarEstatisticas()
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Stats, options);
                File.WriteAllText(ARQUIVO_ESTATISTICAS, json);
            }
            catch (Exception ex)
            {

                System.Diagnostics.Debug.WriteLine($"Erro ao salvar estatísticas: {ex.Message}");
            }
        }

        public void ZerarEstatisticas()
        {
       
            Stats = new Estatisticas();
            SalvarEstatisticas();
        }
    }
}
