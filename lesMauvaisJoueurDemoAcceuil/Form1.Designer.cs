namespace lesMauvaisJoueurDemoAcceuil
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Head = new Panel();
            BtnLeft = new Button();
            Titre = new Label();
            Logo = new PictureBox();
            videoView = new LibVLCSharp.WinForms.VideoView();
            Head.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)videoView).BeginInit();
            SuspendLayout();
            // 
            // Head
            // 
            Head.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Head.BackColor = Color.AntiqueWhite;
            Head.Controls.Add(BtnLeft);
            Head.Controls.Add(Titre);
            Head.Controls.Add(Logo);
            Head.Location = new Point(0, 0);
            Head.Margin = new Padding(0);
            Head.Name = "Head";
            Head.Size = new Size(1489, 118);
            Head.TabIndex = 0;
            Head.Paint += panel1_Paint;
            // 
            // BtnLeft
            // 
            BtnLeft.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnLeft.FlatAppearance.BorderColor = Color.White;
            BtnLeft.FlatAppearance.BorderSize = 0;
            BtnLeft.FlatStyle = FlatStyle.Flat;
            BtnLeft.Location = new Point(1354, 46);
            BtnLeft.Name = "BtnLeft";
            BtnLeft.Size = new Size(132, 23);
            BtnLeft.TabIndex = 2;
            BtnLeft.Text = "Quitter";
            BtnLeft.UseVisualStyleBackColor = true;
            BtnLeft.Click += BtnLeft_Click;
            // 
            // Titre
            // 
            Titre.AutoSize = true;
            Titre.Font = new Font("MV Boli", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Titre.Location = new Point(515, 25);
            Titre.Name = "Titre";
            Titre.Size = new Size(494, 63);
            Titre.TabIndex = 1;
            Titre.Text = "Les Mauvais Joueurs";
            Titre.Click += label1_Click;
            // 
            // Logo
            // 
            Logo.Image = (Image)resources.GetObject("Logo.Image");
            Logo.Location = new Point(0, -3);
            Logo.Name = "Logo";
            Logo.Size = new Size(154, 118);
            Logo.SizeMode = PictureBoxSizeMode.Zoom;
            Logo.TabIndex = 0;
            Logo.TabStop = false;
            Logo.Click += Logo_Click;
            // 
            // videoView
            // 
            videoView.BackColor = Color.Black;
            videoView.Dock = DockStyle.Bottom;
            videoView.Location = new Point(0, 224);
            videoView.MediaPlayer = null;
            videoView.Name = "videoView";
            videoView.Size = new Size(1489, 273);
            videoView.TabIndex = 1;
            videoView.Text = "videoView1";
            videoView.Click += videoView1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1489, 497);
            Controls.Add(videoView);
            Controls.Add(Head);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "Les mauvaus joueurs";
            WindowState = FormWindowState.Maximized;
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            Head.ResumeLayout(false);
            Head.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            ((System.ComponentModel.ISupportInitialize)videoView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel Head;
        private PictureBox Logo;
        private Label Titre;
        private Button BtnLeft;
        private LibVLCSharp.WinForms.VideoView videoView;
    }
}
