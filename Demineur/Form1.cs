namespace Demineur
{
    public partial class Form1 : Form
    {
        enum EtatCase
        {
            Cachee,
            Revelee,
            Drapeau
        }

        int score = 0;

        EtatCase[,] etats = new EtatCase[10, 10];

        bool[,] mines = new bool[10, 10];

        PictureBox[,] casesPictureBox = new PictureBox[10, 10];
        Random random = new Random();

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
                    int num = random.Next(0, 5);
                    PictureBox nouvelleCase = new PictureBox();

                    nouvelleCase.Width = 40;
                    nouvelleCase.Height = 40;

                    nouvelleCase.Left = colonne * 40;
                    nouvelleCase.Top = ligne * 40;

                    nouvelleCase.BorderStyle = BorderStyle.FixedSingle;
                    nouvelleCase.SizeMode = PictureBoxSizeMode.StretchImage;
                    nouvelleCase.Click += new EventHandler(ClicCase);
                    nouvelleCase.Image = imageList1.Images[8]; 
                    nouvelleCase.Tag = ligne + "," + colonne;
                    if (num == 0)
                    {
                        nouvelleCase.Tag = "mine"; 
                    }
                    else if (num == 1)
                    {
                        nouvelleCase.Tag = "vide"; 
                    }
                    grillePanel.Controls.Add(nouvelleCase);

                    casesPictureBox[ligne, colonne] = nouvelleCase;
                }
            }
        }

        private void ClicCase(Object sender, EventArgs e)
        {
            PictureBox caseClickee = (PictureBox)sender;
            if (caseClickee.Tag.ToString() == "mine")
            {
                caseClickee.Image = imageList1.Images[11];
                MessageBox.Show("Vous avez perdu ! Ton Score: " + score.ToString());

            }
            else if (caseClickee.Tag.ToString() == "vide")
            {
                caseClickee.Image = imageList1.Images[12];
                score += 1;
                label2.Text = "Score: " + score.ToString();
            }
            string[] coordonnees = caseClickee.Tag.ToString().Split(',');
            label1.Text = caseClickee.Tag.ToString();
        }
    }
}


