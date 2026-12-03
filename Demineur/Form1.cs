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

        EtatCase[,] etats = new EtatCase[10, 10];

        bool[,] mines = new bool[10, 10];

        PictureBox[,] casesPictureBox = new PictureBox[10, 10];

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
                    nouvelleCase.Click += new EventHandler(ClicCase);
                    nouvelleCase.Tag = ligne + "," + colonne;

                    grillePanel.Controls.Add(nouvelleCase);

                    casesPictureBox[ligne, colonne] = nouvelleCase;
                }
            }
        }

        private void ClicCase(Object sender, EventArgs e)
        {
            PictureBox caseClickee = (PictureBox)sender;
            string[] coordonnees = caseClickee.Tag.ToString().Split(',');
            int ligne = int.Parse(coordonnees[0]);
            int colonne = int.Parse(coordonnees[1]);
            label1.Text = $"Clic sur la case : ({ligne}, {colonne})";
            // Logique pour gérer le clic sur une case
        }
    }
}


