using System.Drawing.Drawing2D;
using TermoLib;
using System.Text;

namespace TermoApp
{
    public partial class FormJogo : Form
    {
        public Termo termo;
        int coluna = 1;
        int colunaSelecionada = 1;
        public FormJogo()
        {
            InitializeComponent();
            termo = new Termo();
        }

        /*
        private void ProcessarLetra(string letra)
        {
            // Foi passada a lógica dentro de "btnTeclado_Click" para cá para conectar com teclado físico
            if (coluna > 5) return;
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";
            var button = (Button)Controls.Find(nomeButton, true)[0];
            button.Text = letra;
            coluna++;
        }
        */
        private void ProcessarLetra(string letra)
        {
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{colunaSelecionada}";
            var buttonTabuleiro = Controls.Find(nomeButton, true).FirstOrDefault() as Button;

            if (buttonTabuleiro != null)
            {
                buttonTabuleiro.Text = letra.ToUpper();

                // Move o cursor para a próxima posição, se não estiver no final
                if (colunaSelecionada < 5)
                {
                    colunaSelecionada++;
                }
                AtualizarFocoVisual(); // Atualiza a cor para o novo local
            }
        }
        private void btnTeclado_Click(object sender, EventArgs e)
        {
            if (coluna > 5) return;
            // Botão do Teclado que foi clicado
            var button = (Button)sender;
            ProcessarLetra(button.Text);
            this.Focus();
            /*
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";
            // Botão do Tabuleiro da linha e coluna atual
            var buttonTabuleiro = (Button)Controls.Find(nomeButton, true)[0];
            buttonTabuleiro.Text = button.Text;
            coluna++;
            */
        }

        /*
        private void ApagarLetra()
        {
            // Não faz nada se já estiver na primeira coluna
            if (coluna <= 1) return;

            // Se estiver em qualquer outro lugar, apaga a letra da coluna anterior
            coluna--;
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{coluna}";
            var buttonTabuleiro = Controls.Find(nomeButton, true).FirstOrDefault() as Button;
            if (buttonTabuleiro != null)
            {
                buttonTabuleiro.Text = "";
            }
        }
        */
        private void ApagarLetra()
        {
            var linha = termo.palavraAtual;
            var nomeButton = $"btn{linha}{colunaSelecionada}";
            var buttonTabuleiro = Controls.Find(nomeButton, true).FirstOrDefault() as Button;

            // Só apaga se não estivermos na primeira posição
            if (colunaSelecionada <= 1)
            {
                buttonTabuleiro.Text = "";
                return;
            }


            if (buttonTabuleiro != null)
            {
                buttonTabuleiro.Text = "";
            }
            colunaSelecionada--;
            AtualizarFocoVisual(); // Atualiza a cor para o novo local
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            ApagarLetra();
            this.Focus();
        }

        private string ConstruirMensagemDeEstatisticas()
        {
            // Busca as estatísticas carregadas na classe Termo
            Estatisticas stats = termo.Stats;
            if (stats == null) return "Estatísticas ainda não carregadas.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("--- SEU PROGRESSO ---");
            sb.AppendLine();
            sb.AppendLine($"Total de Vitórias: {stats.TotalVitorias}");
            sb.AppendLine($"Total de Derrotas: {stats.TotalDerrotas}");

            int totalJogos = stats.TotalVitorias + stats.TotalDerrotas;
            double porcentagemVitorias = 0.0;

            if (totalJogos > 0)
            {
                // Precisa converter (cast) para double para ter uma divisão com casas decimais
                porcentagemVitorias = (double)stats.TotalVitorias / totalJogos * 100;
            }

            // Adiciona a nova linha de porcentagem
            // O .ToString("F0") formata o número para não ter casas decimais (ex: "75%")
            sb.AppendLine($"Porcentagem de Vitórias: {porcentagemVitorias.ToString("F0")}%");

            sb.AppendLine();
            sb.AppendLine("DISTRIBUIÇÃO DE VITÓRIAS:");

            for (int i = 0; i < stats.DistribuicaoVitorias.Length; i++)
            {
                int tentativas = i + 1;
                int vitoriasNestaLinha = stats.DistribuicaoVitorias[i];
                sb.AppendLine($"Acertou em {tentativas} tentativas: {vitoriasNestaLinha}");
            }

            return sb.ToString();
        }

        private void VerificarPalavra()
        {
            var palavra = string.Empty;
            var linha = termo.palavraAtual;

            // Monta a palavra e verifica se está completa
            for (int i = 1; i <= 5; i++)
            {
                var nomeBotao = $"btn{linha}{i}";
                var botao = Controls.Find(nomeBotao, true).FirstOrDefault() as Button;

                // Se algum botão não for encontrado ou estiver vazio, a palavra não está completa
                if (botao == null || string.IsNullOrEmpty(botao.Text))
                {
                    MessageBox.Show("Você precisa preencher todas as letras!",
                                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Interrompe a execução do método aqui mesmo
                }
                palavra += botao.Text;
            }

            // Validar se a palavra existe na lista.
            if (!termo.PalavraEhValida(palavra))
            {
                MessageBox.Show($"A palavra \"{palavra}\" não existe na lista.",
                                "Palavra Inválida", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return; // Interrompe a execução, não conta como uma tentativa válida.
            }

            // Se o loop terminou, a palavra está completa e existe na lista de palavras possíveis. Prossiga com a checagem.
            termo.ChecaPalavra(palavra);
            AtualizaTabuleiro();
            colunaSelecionada = 1; // Reseta o cursor para a primeira posição da nova linha


            if (termo.JogoFinalizado)
            {
                string mensagemResultado;
                if (palavra.ToUpper() == termo.palavraSorteada)
                {
                    mensagemResultado = "Parabéns, Palavra Correta!";
                }
                else
                {
                    mensagemResultado = $"Fim de jogo! A palavra era: {termo.palavraSorteada}";
                }

                string estatisticas = ConstruirMensagemDeEstatisticas();
                MessageBox.Show(mensagemResultado + "\n\n" + estatisticas,
                                "Jogo Terminado", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);


                termo.Reiniciar();
                ResetarVisualDoJogo();
            }
            else
            {
                // Se o jogo não acabou, atualiza o foco visual para a nova linha
                AtualizarFocoVisual();

                Color corAtiva = Color.FromArgb(110, 92, 98); // cor padrão dos botões ativos
                Color corBordaAtiva = Color.FromArgb(76, 67, 71);

                int proximaLinha = termo.palavraAtual;

                // Percorre a nova linha ativa e restaura a cor dela
                for (int col = 1; col <= 5; col++)
                {
                    var nomeBotao = $"btn{proximaLinha}{col}";
                    var botao = Controls.Find(nomeBotao, true).FirstOrDefault() as Button;
                    if (botao != null)
                    {
                        botao.BackColor = corAtiva;
                        botao.FlatAppearance.BorderSize = 4;
                        botao.FlatAppearance.BorderColor = corBordaAtiva;
                    }
                }
            }
        }
        private void btnEnter_Click(object sender, EventArgs e)
        {
            VerificarPalavra();
            this.Focus();
        }

        private Button RetornaBotao(string name)
        {
            return (Button)Controls.Find(name, true)[0];
        }

        private void AtualizaTabuleiro()
        {
            for (int col = 1; col <= 5; col++)
            {
                var letra = termo.tabuleiro[termo.palavraAtual - 2][col - 1];
                var nomeBotaoTab = $"btn{termo.palavraAtual - 1}{col}";
                var botaoTab = RetornaBotao(nomeBotaoTab);
                var nomeBotaoKey = $"btn{letra.Caracter}";
                var botaoKey = RetornaBotao(nomeBotaoKey);
                if (letra.Cor == 'A')
                {
                    botaoTab.BackColor = Color.FromArgb(211, 173, 105);
                    botaoKey.BackColor = Color.FromArgb(211, 173, 105);
                }
                else if (letra.Cor == 'V')
                {
                    botaoTab.BackColor = Color.FromArgb(58, 163, 148);
                    botaoKey.BackColor = Color.FromArgb(58, 163, 148);
                }
                else
                {
                    botaoTab.BackColor = Color.FromArgb(49, 42, 44);
                    botaoKey.BackColor = Color.FromArgb(89, 75, 79);
                    botaoKey.ForeColor = Color.FromArgb(109, 91, 96);
                }



            }
        }

        private void btnTabuleiro_Click(object sender, EventArgs e)
        {
            // Pega o botão que foi clicado
            var button = (Button)sender;

            // Extrai o NÚMERO DA COLUNA do nome do botão (ex: "btn13" -> "3")
            string nomeDoBotao = button.Name;
            string numeroDaColunaString = nomeDoBotao.Substring(nomeDoBotao.Length - 1);

            // Converte a string para número e atualiza nossa variável de cursor
            int.TryParse(numeroDaColunaString, out colunaSelecionada);

            // Atualiza o feedback visual para mostrar a nova posição
            AtualizarFocoVisual();

            // Devolve o foco principal para o formulário
            this.Focus();
        }
        /*
        private void btnCol1_Click(object sender, EventArgs e)
        {
            coluna = 1;
        }

        private void btnCol2_Click(object sender, EventArgs e)
        {
            coluna = 2;
        }

        private void btnCol3_Click(object sender, EventArgs e)
        {
            coluna = 3;
        }

        private void btnCol4_Click(object sender, EventArgs e)
        {
            coluna = 4;
        }

        private void btnCol5_Click(object sender, EventArgs e)
        {
            coluna = 5;
        }
        */

        private void AtualizarFocoVisual()
        {
            var linha = termo.palavraAtual;
            var nomeBotao = $"btn{linha}{colunaSelecionada}";
            var botao = Controls.Find(nomeBotao, true).FirstOrDefault() as Button;

            Control parentContainer = this.TabuleiroGrpBox;

            if (botao != null)
            {
                // Define o container pai onde o painel de relevo está.
                //Control parentContainer = this.TabuleiroGrpBox;

                // --- A LINHA QUE FALTAVA ---
                // Pega a localização do botão e converte para coordenadas absolutas da TELA.
                Point posicaoBotaoNaTela = botao.Parent.PointToScreen(botao.Location);

                // Converte as coordenadas da TELA de volta para coordenadas RELATIVAS ao container do painel.
                Point posicaoCorretaNoContainer = parentContainer.PointToClient(posicaoBotaoNaTela);

                // Agora, usa as coordenadas corrigidas para posicionar o painel.
                panelRelevoCursor.Location = new Point(
                   posicaoCorretaNoContainer.X,
                   posicaoCorretaNoContainer.Y + botao.Height - panelRelevoCursor.Height
                );

                panelRelevoCursor.Width = botao.Width;
                panelRelevoCursor.Visible = true;
                panelRelevoCursor.BringToFront();
            }
            else
            {
                // Se por algum motivo não há botão selecionado, esconde o relevo
                panelRelevoCursor.Visible = false;
            }
        }

        /*
        private void TecladoFisico(object sender, KeyEventArgs e)
        {
            // Verifica se a tecla pressionada é uma letra do alfabeto (de A a Z)
            if (e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z)
            {
                // Converte o código da tecla para uma string (ex: Keys.D -> "D")
                string letraPressionada = e.KeyCode.ToString();

                ProcessarLetra(letraPressionada);
                e.Handled = true;
            }

            else if (e.KeyCode == Keys.Enter)
            {
                VerificarPalavra();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Back)
            {
                ApagarLetra();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left)
            {
                if (coluna > 1)
                {
                    coluna--;
                    e.Handled = true;
                }
            }
            else if (e.KeyCode == Keys.Right)
            {
                if (coluna < 6)
                {
                    coluna++;
                    e.Handled = true;
                }
            }
        }
        */

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Se o jogo já terminou, ignora todas as teclas.
            if (termo.JogoFinalizado)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            // Verifica se a tecla pressionada é uma letra do alfabeto
            if (keyData >= Keys.A && keyData <= Keys.Z)
            {
                ProcessarLetra(keyData.ToString());
                // Retorna 'true' para dizer ao sistema: "Eu já cuidei desta tecla, não faça mais nada."
                return true;
            }

            // Usa um switch para outras teclas importantes
            switch (keyData)
            {
                case Keys.Enter:
                    VerificarPalavra();
                    // Retorna 'true' para impedir que o botão focado seja "clicado".
                    return true;

                case Keys.Back:
                    ApagarLetra();
                    // Retorna 'true' para impedir qualquer ação padrão de backspace.
                    return true;
                case Keys.Left:
                    if (colunaSelecionada > 1)
                    {
                        colunaSelecionada--;
                        AtualizarFocoVisual();
                    }
                    return true;

                case Keys.Right:
                    if (colunaSelecionada < 5)
                    {
                        colunaSelecionada++;
                        AtualizarFocoVisual();
                    }
                    return true;
            }

            // Para qualquer outra tecla que não nos interessa (como Tab, Shift, etc.),
            // deixamos o sistema continuar com seu comportamento padrão.
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Método auxiliar para criar um GraphicsPath com cantos arredondados
        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            // Top-Left Corner
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            // Top-Right Corner
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            // Bottom-Right Corner
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            // Bottom-Left Corner
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void Termo_Load(object sender, EventArgs e)
        {
            //this.ActiveControl = null;
            this.Focus();
            AtualizarFocoVisual();

            // Escurece as linhas inativas do tabuleiro
            Color corInativa = Color.FromArgb(97, 84, 88);
            Color corBordaAtiva = Color.FromArgb(76, 67, 71);

            int radius = 8; // Raio para os cantos arredondados

            for (int linha = 1; linha <= 6; linha++)
            {
                for (int col = 1; col <= 5; col++)
                {
                    var nomeBotao = $"btn{linha}{col}";
                    var botao = Controls.Find(nomeBotao, true).FirstOrDefault() as Button;
                    if (botao != null)
                    {
                        if (linha == 1) // A primeira linha começa ATIVA
                        {
                            botao.FlatAppearance.BorderSize = 4;
                            botao.FlatAppearance.BorderColor = corBordaAtiva;
                        }
                        else // As demais linhas começam INATIVAS
                        {
                            botao.BackColor = corInativa;
                            botao.FlatAppearance.BorderSize = 0; // Remove a borda
                        }
                        // Aplica os cantos arredondados aos botões
                        botao.Region = new Region(GetRoundedRect(botao.ClientRectangle, radius));
                    }
                }
            }

            // Este loop percorre todos os controles dentro do GroupBox do teclado.
            foreach (Control ctrl in TecladoGrpBox.Controls)
            {
                // Verifica se o controle é de fato um Botão
                if (ctrl is Button)
                {
                    Button botaoDoTeclado = (Button)ctrl;
                    ArredondarBotoesRecursivamente(this.TecladoGrpBox, radius);
                }
            }
            // Aplica os cantos arredondados ao painel de relevo
            panelRelevoCursor.Region = new Region(GetRoundedRect(panelRelevoCursor.ClientRectangle, radius));

            AtualizarFocoVisual(); // Chama no final para posicionar o relevo
        }

        private void AplicarEstiloArredondado(Button botao, int radius)
        {
            if (botao == null) return;

            // Define o estilo Flat e remove a borda padrão
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;

            // Aplica os cantos arredondados
            botao.Region = new Region(GetRoundedRect(botao.ClientRectangle, radius));
        }

        private void ArredondarBotoesRecursivamente(Control container, int radius)
        {
            foreach (Control ctrl in container.Controls)
            {
                // Se o controle for um botão, aplica o estilo
                if (ctrl is Button)
                {
                    AplicarEstiloArredondado(ctrl as Button, radius);
                }
                // Se o controle tiver outros controles dentro dele (como um Panel ou TLP),
                // chama este mesmo método para procurar mais botões lá dentro.
                if (ctrl.HasChildren)
                {
                    ArredondarBotoesRecursivamente(ctrl, radius);
                }
            }
        }

        private void Botao_Resize(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            if (botao != null)
            {
                AplicarEstiloArredondado(botao, 8);

                // Ajusta o tamanho da fonte para ser 40% da altura do botão.
                float novoTamanho = botao.Height * 0.4F;

                // Evita que a fonte fique pequena demais
                if (novoTamanho < 1) novoTamanho = 1;

                botao.Font = new Font("Microsoft Sans Serif", novoTamanho, FontStyle.Bold);
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            // 1. Reinicia a lógica do jogo (sorteia nova palavra, reseta tentativas)
            termo.Reiniciar();

            // 2. Reinicia o visual do tabuleiro e do teclado
            ResetarVisualDoJogo();
        }

        private void btnEstatisticas_Click(object sender, EventArgs e)
        {
            string estatisticas = ConstruirMensagemDeEstatisticas();
            MessageBox.Show(estatisticas, "Estatísticas do Jogo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Focus(); // Devolve o foco para o Form para o teclado físico funcionar
        }

        private void btnZerarEstatisticas_Click(object sender, EventArgs e)
        {
            // 1. Pede confirmação ao usuário
            string mensagem = "Você tem certeza que quer apagar todo o seu progresso? (Vitórias, Derrotas, etc.)\n\nEsta ação não pode ser desfeita.";
            string titulo = "Zerar Estatísticas?";

            var confirmResult = MessageBox.Show(mensagem, titulo,
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Warning);

            // 2. Se o usuário clicar "Sim"
            if (confirmResult == DialogResult.Yes)
            {
                // 3. Chama o método da lógica para zerar e salvar
                termo.ZerarEstatisticas();

                // 4. Avisa o usuário que a ação foi concluída
                MessageBox.Show(
                    "Suas estatísticas foram zeradas.",
                    "Progresso Apagado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            // Devolve o foco ao form principal para o teclado físico
            this.Focus();
        }

        private void ResetarVisualDoJogo()
        {
            Color corInativa = Color.FromArgb(97, 84, 88);
            Color corAtiva = Color.FromArgb(110, 92, 98);
            Color corBordaAtiva = Color.FromArgb(76, 67, 71);

            // 1. Reseta o Tabuleiro Visual
            for (int linha = 1; linha <= 6; linha++)
            {
                for (int col = 1; col <= 5; col++)
                {
                    var nomeBotao = $"btn{linha}{col}";
                    var botao = Controls.Find(nomeBotao, true).FirstOrDefault() as Button;
                    if (botao != null)
                    {
                        botao.Text = ""; // Limpa o texto
                        if (linha == 1) // A primeira linha começa ATIVA
                        {
                            botao.BackColor = corAtiva;
                            botao.FlatAppearance.BorderSize = 4;
                            botao.FlatAppearance.BorderColor = corBordaAtiva;
                        }
                        else // As demais linhas começam INATIVAS
                        {
                            botao.BackColor = corInativa;
                            botao.FlatAppearance.BorderSize = 0; // Remove a borda
                        }
                    }
                }
            }

            // 2. Reseta as cores do Teclado Visual
            Color corTecladoPadrao = Color.FromArgb(76, 67, 71);
            Color corTextoPadrao = SystemColors.ButtonFace;

            // Usamos a função recursiva para encontrar todos os botões
            ResetarCoresBotoesRecursivamente(this.TecladoGrpBox, corTecladoPadrao, corTextoPadrao);

            // 3. Reseta o cursor (lógico e visual)
            colunaSelecionada = 1;
            AtualizarFocoVisual();
            this.Focus();
        }

        /// <summary>
        /// Método auxiliar para resetar as cores dos botões do teclado.
        /// </summary>
        private void ResetarCoresBotoesRecursivamente(Control container, Color backColor, Color foreColor)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is Button botao)
                {
                    botao.BackColor = backColor;
                    botao.ForeColor = foreColor;
                }
                if (ctrl.HasChildren)
                {
                    ResetarCoresBotoesRecursivamente(ctrl, backColor, foreColor);
                }
            }
        }

        private void btn55_Click(object sender, EventArgs e)
        {

        }
    }
}
