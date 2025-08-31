using System;

namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string turn = "X"; // Começando com o "X"
        int plays = 0; // Contador de jogadas para verificar o empate

        public MainPage()
        {
            InitializeComponent();
        }

        // Função do Clicar nos botões do jogo da velha
        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            btn.IsEnabled = false;

            plays++; // Incrementa o número de jogadas

            if(turn == "X")
            {
                btn.Text = "X";
                btn.TextColor = Colors.Red; // Cor para o "X"
                turn = "O";
            }
            else
            {
                btn.Text = "O";
                btn.TextColor = Colors.Blue; // Cor para o "O"
                turn = "X";
            }

            // Após cada jogada, verifica se alguém ganhou ou se deu velha
            if (VerificarVencedor())
            {
                // A mensagem de vencedor já é exibida dentro do método
                Zerar(); // Zera o tabuleiro
            }
            else if (VerificarVelha())
            {
                DisplayAlert("Empate!", "Deu velha!", "OK");
                Zerar(); // Zera o tabuleiro
            }

        } // Fechamento do método Button_Clicked



        // Verifica todas as 8 possibilidades de vitória
        bool VerificarVencedor()
        {
            // Pega o texto do jogador que acabou de jogar
            string jogadorVencedor = (turn == "X") ? "O" : "X";

            // Verificações Horizontais
            if (btn10.Text == jogadorVencedor && btn11.Text == jogadorVencedor && btn12.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);
            if (btn20.Text == jogadorVencedor && btn21.Text == jogadorVencedor && btn22.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);
            if (btn30.Text == jogadorVencedor && btn31.Text == jogadorVencedor && btn32.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);

            // Verificações Verticais
            if (btn10.Text == jogadorVencedor && btn20.Text == jogadorVencedor && btn30.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);
            if (btn11.Text == jogadorVencedor && btn21.Text == jogadorVencedor && btn31.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);
            if (btn12.Text == jogadorVencedor && btn22.Text == jogadorVencedor && btn32.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);

            // Verificações Diagonais
            if (btn10.Text == jogadorVencedor && btn21.Text == jogadorVencedor && btn32.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);
            if (btn12.Text == jogadorVencedor && btn21.Text == jogadorVencedor && btn30.Text == jogadorVencedor) return AnunciarVitoria(jogadorVencedor);

            return false; // Ninguém ganhou ainda
        }



        // Função de se Empate no jogo da velha
        bool VerificarVelha()
        {
            // Se 9 jogadas foram feitas e não houve vencedor, é empate.
            if (plays == 9)
            {
                return true;
            }
            return false;
        }



        // Anuncia o vencedor e retorna true
        bool AnunciarVitoria(string winner)
        {
            DisplayAlert("Parabéns!", $"O '{winner}' ganhou!", "OK");
            return true;
        }



        // Função de Zerar o jogo da velha
        void Zerar()
        {
            // Limpa o texto de todos os botões
            btn10.Text = ""; btn11.Text = ""; btn12.Text = "";
            btn20.Text = ""; btn21.Text = ""; btn22.Text = "";
            btn30.Text = ""; btn31.Text = ""; btn32.Text = "";

            btn10.IsEnabled = true; btn11.IsEnabled = true; btn12.IsEnabled = true;
            btn20.IsEnabled = true; btn21.IsEnabled = true; btn22.IsEnabled = true;
            btn30.IsEnabled = true; btn31.IsEnabled = true; btn32.IsEnabled = true;

            // Reinicia a variável de turno e o contador de jogadas
            turn = "X";
            plays = 0;
        }


    } // Fecha classe

} // Fecha namespace
