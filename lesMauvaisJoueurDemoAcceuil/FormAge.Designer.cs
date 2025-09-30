namespace lesMauvaisJoueurDemoAcceuil
{
    partial class FormAge
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DateBirth = new DateTimePicker();
            TitreDate = new Label();
            BtncloseAge = new Button();
            SuspendLayout();
            // 
            // DateBirth
            // 
            DateBirth.Location = new Point(232, 48);
            DateBirth.Name = "DateBirth";
            DateBirth.Size = new Size(202, 23);
            DateBirth.TabIndex = 1;
            // 
            // TitreDate
            // 
            TitreDate.Location = new Point(24, 48);
            TitreDate.Name = "TitreDate";
            TitreDate.Size = new Size(202, 28);
            TitreDate.TabIndex = 2;
            TitreDate.Text = "Quelle est votre date de naissance ?";
            // 
            // BtncloseAge
            // 
            BtncloseAge.Location = new Point(166, 83);
            BtncloseAge.Name = "BtncloseAge";
            BtncloseAge.Size = new Size(75, 23);
            BtncloseAge.TabIndex = 3;
            BtncloseAge.Text = "OK";
            BtncloseAge.UseVisualStyleBackColor = true;
            BtncloseAge.Click += BtncloseAge_Click;
            // 
            // FormAge
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 114);
            Controls.Add(BtncloseAge);
            Controls.Add(TitreDate);
            Controls.Add(DateBirth);
            Name = "FormAge";
            Text = "Vérification de l'age";
            Load += FormAge_Load;
            ResumeLayout(false);
        }

        #endregion
        private DateTimePicker DateBirth;
        private Label TitreDate;
        private Button BtncloseAge;
    }
}