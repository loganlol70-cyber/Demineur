namespace Demineur
{
    public partial class Form1 : Form
    {
        int score = 0;
        Random random = new Random();
        public Form1()
        {
            InitializeComponent();
            UpdateTimer_Tick();
            CreerGrille();
        }
        private void CreerGrille()
        {
            for (int ligne = 0; ligne < 10; ligne++)
            {
                for (int colonne = 0; colonne < 10; colonne++)
                {
                    int num = random.Next(0, 2);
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
                }
            }
        }

        private void UpdateTimer_Tick()
        {
            label3.Text = "Temps écoulé : " + timer1.Interval / 1000 + " secondes";
        }

        private void ClicCase(Object sender, EventArgs e)
        {
            PictureBox caseClickee = (PictureBox)sender;
            DialogResult ans;
            if (caseClickee.Tag.ToString() != "revelee")
            {
                if (caseClickee.Tag.ToString() == "mine")
                {
                    caseClickee.Image = imageList1.Images[11];
                    label1.Text = caseClickee.Tag.ToString();
                    ans = MessageBox.Show("Vous avez perdu ! Ton Score: " + score.ToString() + "\n Rejouer?", "Game over", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (ans == DialogResult.Yes)
                    {
                        Application.Restart();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
                else if (caseClickee.Tag.ToString() == "vide")
                {
                    caseClickee.Image = imageList1.Images[12];
                    caseClickee.Tag = "revelee";
                    score += 1;
                    label2.Text = "Score: " + score.ToString();
                }
                string[] coordonnees = caseClickee.Tag.ToString().Split(',');
                label1.Text = caseClickee.Tag.ToString();
            }
            
        }

    }
}


