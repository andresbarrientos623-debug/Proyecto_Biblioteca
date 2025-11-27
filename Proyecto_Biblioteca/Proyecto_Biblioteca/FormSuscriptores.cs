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
    public partial class FormSuscriptores : Form
    {
        public FormSuscriptores()
        {
            InitializeComponent();
        }

        private void FormSuscriptores_Load(object sender, EventArgs e)
        {
            Suscriptor sus = new Suscriptor();
            dataGridView1.DataSource = sus.ObtenerSuscriptores();
        }
    }
}
