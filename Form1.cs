using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Pr13_2
{
    public partial class Form1 : Form
    {
        private Button[] cells = new Button[9];
        private char currentPlayer = 'X';
        private Label lblInfo;

        public Form1()
        {
            InitializeComponent();
            CreateBoard();
            this.ClientSize = new Size(350, 500);
        }

        private void CreateBoard()
        {
            int size = 100;
            int margin = 5;

            // 9 кнопок
            for (int i = 0; i < 9; i++)
            {
                Button b = new Button();
                b.Font = new Font("Arial", 26, FontStyle.Bold);
                b.Size = new Size(size, size);

                int r = i / 3;
                int c = i % 3;

                b.Location = new Point(10 + c * (size + margin),
                                       10 + r * (size + margin));

                b.Tag = i;
                b.Click += Cell_Click;
                Controls.Add(b);
                cells[i] = b;
            }

            // Надпись
            lblInfo = new Label();
            lblInfo.Text = "Ход: X";
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(10, 350);
            Controls.Add(lblInfo);
        }

        private void Cell_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (b.Text != "") return;      // занято

            b.Text = currentPlayer.ToString();
            b.Enabled = false;

            if (CheckWin(currentPlayer))
            {
                lblInfo.Text = $"{currentPlayer} победил!";
                DisableAll();
                return;
            }

            if (cells.All(c => c.Text != ""))
            {
                lblInfo.Text = "Ничья!";
                DisableAll();
                return;
            }

            if (currentPlayer == 'X')
            {
                currentPlayer = 'O';
            }
            else
            {
                currentPlayer = 'X';
            }

            lblInfo.Text = $"Ход: {currentPlayer}";
        }

        private bool CheckWin(char p)
        {
            int[][] win =
            {
                new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8},
                new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
                new[]{0,4,8}, new[]{2,4,6}
            };

            return win.Any(line =>
                cells[line[0]].Text == p.ToString() &&
                cells[line[1]].Text == p.ToString() &&
                cells[line[2]].Text == p.ToString()
            );
        }

        private void DisableAll()
        {
            foreach (var c in cells)
                c.Enabled = false;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

    }
}