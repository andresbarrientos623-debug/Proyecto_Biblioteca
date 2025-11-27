using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Biblioteca
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void librosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLibros f = new FormLibros();
            f.Show();
        }

        private void suscriptoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSuscriptores f = new FormSuscriptores();
            f.Show();
        }

        private void préstamosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPrestamos f = new FormPrestamos();
            f.Show();
        }

        private void préstamosVigentesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPrestamosVigentes f = new FormPrestamosVigentes();
            f.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
