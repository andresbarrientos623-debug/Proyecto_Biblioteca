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
    public partial class FormPrestamosVigentes : Form
    {
        public FormPrestamosVigentes()
        {
            InitializeComponent();
        }

        private void FormPrestamosVigentes_Load(object sender, EventArgs e)
        {
            Prestamo p = new Prestamo();
            dataGridView1.DataSource = p.ObtenerPrestamosVigentes();
        }
    }
}
