using System;
using System.Linq;
using System.Windows.Forms;

namespace gatosol
{
    public partial class Form1 : Form
    {
        private char[,] board = new char[3, 3]; // 'X', 'O', or '\0'
        private char currentPlayer = 'X';
        private bool gameOver = false;

        public Form1()
        {
            InitializeComponent();
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            // Clear board model
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    board[r, c] = '\0';

            // Clear button texts (buttons were added in Designer)
            foreach (Control ctrl in tableLayoutPanel1.Controls)
            {
                Button b = ctrl as Button;
                if (b != null)
                {
                    b.Text = "";
                    b.Enabled = true;
                }
            }

            currentPlayer = 'X';
            gameOver = false;
            labelStatus.Text = "Turno: " + currentPlayer;
        }

        private void Cell_Click(object sender, EventArgs e)
        {
            if (gameOver) return;
            Button btn = sender as Button;
            if (btn == null) return;

            var parts = btn.Tag.ToString().Split(',');
            int r = int.Parse(parts[0]);
            int c = int.Parse(parts[1]);

            if (board[r, c] != '\0') return;

            MakeMove(r, c, currentPlayer);
            btn.Text = currentPlayer.ToString();

            var winner = CheckWinner(board);
            if (winner != '\0')
            {
                EndGame(winner);
                return;
            }
            if (IsBoardFull(board))
            {
                EndGame('\0'); // tie
                return;
            }

            SwitchPlayer();

            // If IA and it's O's turn (we make AI play as 'O')
            if (!gameOver && comboBoxMode.SelectedIndex == 1 && currentPlayer == 'O')
            {
                AIMove();
            }
        }

        private void MakeMove(int r, int c, char player)
        {
            board[r, c] = player;
            // update UI button
            foreach (Control ctrl in tableLayoutPanel1.Controls)
            {
                Button b = ctrl as Button;
                if (b != null && b.Tag.ToString() == r + "," + c)
                {
                    b.Text = player.ToString();
                    b.Enabled = false;
                    break;
                }
            }
        }

        private void SwitchPlayer()
        {
            currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
            labelStatus.Text = "Turno: " + currentPlayer;
        }

        private void EndGame(char winner)
        {
            gameOver = true;
            if (winner == '\0')
            {
                labelStatus.Text = "Empate";
                MessageBox.Show("Empate", "Fin de juego", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                labelStatus.Text = "Gana: " + winner;
                MessageBox.Show("Gana: " + winner, "Fin de juego", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Disable remaining buttons
            foreach (Control ctrl in tableLayoutPanel1.Controls)
            {
                Button b = ctrl as Button;
                if (b != null) b.Enabled = false;
            }
        }

        private bool IsBoardFull(char[,] b)
        {
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    if (b[r, c] == '\0') return false;
            return true;
        }

        private char CheckWinner(char[,] b)
        {
            // Rows & Columns
            for (int i = 0; i < 3; i++)
            {
                if (b[i,0] != '\0' && b[i,0] == b[i,1] && b[i,1] == b[i,2]) return b[i,0];
                if (b[0,i] != '\0' && b[0,i] == b[1,i] && b[1,i] == b[2,i]) return b[0,i];
            }
            // Diagonals
            if (b[0,0] != '\0' && b[0,0] == b[1,1] && b[1,1] == b[2,2]) return b[0,0];
            if (b[0,2] != '\0' && b[0,2] == b[1,1] && b[1,1] == b[2,0]) return b[0,2];

            return '\0';
        }

        private void AIMove()
        {
            // Minimax to choose best move for 'O'
            int bestScore = int.MinValue;
            int bestR = -1, bestC = -1;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (board[r, c] == '\0')
                    {
                        board[r, c] = 'O';
                        int score = Minimax(board, false, 0);
                        board[r, c] = '\0';
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestR = r;
                            bestC = c;
                        }
                    }
                }
            }

            if (bestR != -1)
            {
                MakeMove(bestR, bestC, 'O');
                var winner = CheckWinner(board);
                if (winner != '\0')
                {
                    EndGame(winner);
                    return;
                }
                if (IsBoardFull(board))
                {
                    EndGame('\0');
                    return;
                }
                SwitchPlayer();
            }
        }

        private int Minimax(char[,] b, bool isMaximizing, int depth)
        {
            char winner = CheckWinner(b);
            if (winner == 'O') return 10 - depth;
            if (winner == 'X') return depth - 10;
            if (IsBoardFull(b)) return 0;

            if (isMaximizing)
            {
                int best = int.MinValue;
                for (int r = 0; r < 3; r++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        if (b[r, c] == '\0')
                        {
                            b[r, c] = 'O';
                            int val = Minimax(b, false, depth + 1);
                            b[r, c] = '\0';
                            best = Math.Max(best, val);
                        }
                    }
                }
                return best;
            }
            else
            {
                int best = int.MaxValue;
                for (int r = 0; r < 3; r++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        if (b[r, c] == '\0')
                        {
                            b[r, c] = 'X';
                            int val = Minimax(b, true, depth + 1);
                            b[r, c] = '\0';
                            best = Math.Min(best, val);
                        }
                    }
                }
                return best;
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            InitializeBoard();
        }

        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            InitializeBoard();
            // If IA starts as 'O' but we want IA to play first (optional): leave as is (X starts).
        }
    }
}
