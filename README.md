
//logan fortin et nathaniel nadeau 03/12/2026 


namespace Demineur



{

    public partial class Form1 : Form
    {
        int score = 0;
        Random random = new Random();


        bool[,] mines = new bool[10, 10];
        bool[,] drapeaux = new bool[10, 10];
        bool[,] revelees = new bool[10, 10];

        PictureBox[,] cases = new PictureBox[10, 10];

        int nombreMines = 15;

        public Form1()
        {
            InitializeComponent();
            CreerGrille();
        }

        private void CreerGrille()
        {

            for (int ligne = 0; ligne < 10; ligne++)
            {
                for (int colonne = 0; colonne < 10; colonne++)
                {
                    PictureBox nouvelleCase = new PictureBox();

                    nouvelleCase.Width = 40;
                    nouvelleCase.Height = 40;

                    nouvelleCase.Left = colonne * 40;
                    nouvelleCase.Top = ligne * 40;

                    nouvelleCase.BorderStyle = BorderStyle.FixedSingle;
                    nouvelleCase.SizeMode = PictureBoxSizeMode.StretchImage;

                    nouvelleCase.Image = imageList1.Images[8];

                    nouvelleCase.Tag = ligne + "," + colonne;

                    nouvelleCase.MouseClick += ClicCase;

                    grillePanel.Controls.Add(nouvelleCase);

                    cases[ligne, colonne] = nouvelleCase;
                }
            }


            int compteur = 0;

            while (compteur < nombreMines)
            {
                int ligne = random.Next(0, 10);
                int colonne = random.Next(0, 10);

                if (mines[ligne, colonne] == false)
                {
                    mines[ligne, colonne] = true;
                    compteur++;
                }
            }
        }

        private void ClicCase(object sender, MouseEventArgs e)
        {
            PictureBox caseCliquee = (PictureBox)sender;

            string[] coordonnees = caseCliquee.Tag.ToString().Split(',');

            int ligne = int.Parse(coordonnees[0]);
            int colonne = int.Parse(coordonnees[1]);


            if (e.Button == MouseButtons.Right)
            {
                if (revelees[ligne, colonne] == false)
                {
                    if (drapeaux[ligne, colonne] == false)
                    {
                        drapeaux[ligne, colonne] = true;

                        caseCliquee.Image = imageList1.Images[9];
                    }
                    else
                    {
                        drapeaux[ligne, colonne] = false;

                        caseCliquee.Image = imageList1.Images[8];
                    }
                }
            }


            else if (e.Button == MouseButtons.Left)
            {
                if (revelees[ligne, colonne] == false &&
                    drapeaux[ligne, colonne] == false)
                {
                    if (mines[ligne, colonne] == true)
                    {
                        caseCliquee.Image = imageList1.Images[11];

                        DialogResult ans;

                        ans = MessageBox.Show(
                            "Vous avez perdu ! Ton Score: " + score.ToString() +
                            "\n Rejouer?",
                            "Game over",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (ans == DialogResult.Yes)
                        {
                            Application.Restart();
                        }
                        else
                        {
                            Application.Exit();
                        }
                    }
                    else
                    {
                        revelees[ligne, colonne] = true;

                        int nombre = CompterMines(ligne, colonne);

                        if (nombre == 0)
                        {
                            caseCliquee.Image = imageList1.Images[12];
                        }
                        else
                        {
                            caseCliquee.Image = imageList1.Images[nombre - 1];
                        }

                        score++;

                        label2.Text = "Score: " + score.ToString();
                    }
                }
            }
        }


        private int CompterMines(int ligne, int colonne)
        {
            int compteur = 0;

            for (int i = ligne - 1; i <= ligne + 1; i++)
            {
                for (int j = colonne - 1; j <= colonne + 1; j++)
                {
                    if (i >= 0 && i < 10 &&
                        j >= 0 && j < 10)
                    {
                        if (mines[i, j] == true)
                        {
                            compteur++;
                        }
                    }
                }
            }

            return compteur;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
