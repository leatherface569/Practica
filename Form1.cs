using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Datos personales
            if (txb1.Text == "")
            {
                MessageBox.Show("Te faltó escribir el nombre");
                txb1.Focus();
                return;
            }

            if (txb2.Text == "")
            {
                MessageBox.Show("Te faltó el apellido paterno");
                txb2.Focus();
                return;
            }

            if (txb3.Text == "")
            {
                MessageBox.Show("Te faltó el apellido materno");
                txb3.Focus();
                return;
            }

            // Validar intereses
            if (!ckb1.Checked && !ckb2.Checked && !ckb3.Checked &&
                !ckb4.Checked && !ckb5.Checked && !ckb6.Checked)
            {
                MessageBox.Show("Te faltó seleccionar al menos un interés");
                return;
            }

            // Validar deporte
            if (!rb1.Checked && !rb2.Checked && !rb3.Checked)
            {
                MessageBox.Show("Te faltó seleccionar un deporte");
                return;
            }

            // Validar nivel
            if (!rb4.Checked && !rb5.Checked && !rb5.Checked)
            {
                MessageBox.Show("Te faltó seleccionar un nivel");
                return;
            }

            string nombre = txb1.Text;
            string apP = txb2.Text;
            string apM = txb3.Text;

            // Intereses
            string intereses = "";

            if (ckb1.Checked) intereses += "Correr, ";
            if (ckb2.Checked) intereses += "Nadar, ";
            if (ckb3.Checked) intereses += "Jugar, ";
            if (ckb4.Checked) intereses += "Estudiar, ";
            if (ckb5.Checked) intereses += "Dormir, ";
            if (ckb6.Checked) intereses += "Nada, ";

            intereses = intereses.TrimEnd(',', ' ');

            // Deporte
            string deporte = "";

            if (rb1.Checked) deporte = "Natación";
            else if (rb2.Checked) deporte = "Fútbol";
            else if (rb3.Checked) deporte = "Basketball";

            // Nivel
            string nivel = "";

            if (rb4.Checked) nivel = "Básico";
            else if (rb5.Checked) nivel = "Medio";
            else if (rb6.Checked) nivel = "Avanzado";

            // Mostrar resumen
            MessageBox.Show(
                "Nombre: " + nombre + " " + apP + " " + apM +
                "\nIntereses: " + intereses +
                "\nDeporte: " + deporte +
                "\nNivel: " + nivel,
                "Resumen"
            );
        }
    }
}
