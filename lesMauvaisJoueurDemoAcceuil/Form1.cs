using LibVLCSharp.WinForms;
using LibVLCSharp.Shared;

namespace lesMauvaisJoueurDemoAcceuil
{
    public partial class Form1 : Form
    {
        private MediaPlayer mediaPlayer;
        private LibVLC libvlc;

        public Form1()
        {
            InitializeComponent();
            Core.Initialize();
            libvlc = new LibVLC();
            mediaPlayer = new MediaPlayer(libvlc);
            videoView.MediaPlayer = mediaPlayer;
        }

        private void Logo_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnLeft_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {

            e.Cancel = true;
            DialogResult reponse = MessageBox.Show("Voulez vous vraiment quitter ?", "Fermeture", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (reponse == DialogResult.Yes)
            {
                e.Cancel = false;

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mediaPlayer.Play(new Media(libvlc, @"C:\Users\cda10aubu\Documents\dossier_fil_rouge\site_.net\lesMauvaisJoueurDemoAcceuil\lesMauvaisJoueurDemoAcceuil\Images\video-acceuil.mp4", FromType.FromPath));
            using FormAge formAge = new();
            formAge.ShowDialog();
            TimeSpan diff = DateTime.Now - formAge.Texte;
            if (diff.Days < 6570)
            {
                MessageBox.Show("Vous n'avez pas l'age requis pour accéder à cette application", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
            
        }

        private void fileSystemWatcher1_Changed(object sender, FileSystemEventArgs e)
        {

        }

        private void videoView1_Click(object sender, EventArgs e)
        {

        }
    }
}
