using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace lesMauvaisJoueurDemoAcceuil
{
    public partial class FormAge : Form
    {

        public DateTime Texte
        {
            get => DateBirth.Value;

        }


        public FormAge()
        {
            InitializeComponent();

        }

        private void FormAge_Load(object sender, EventArgs e)
        {


        }
        private void BtncloseAge_Click(object sender, EventArgs e)
        {
            this.Close(); // Ferme le formulaire lorsque l'utilisateur clique sur "OK"
        }

    }
}
