using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2FACTURARENSO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // // 1. Validar que los campos no estén vacíos
            if (string.IsNullOrEmpty(txtNumFact.Text) || string.IsNullOrEmpty(txtMontoFact.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            // 2. Capturar y convertir datos
            int num = int.Parse(txtNumFact.Text);
            DateTime fecha = DateTime.Parse(txtFechaFact.Text);
            double monto = double.Parse(txtMontoFact.Text);

            // 3. Crear el objeto Factura
            Factura objF = new Factura(num, fecha, monto);

            // 4. Agregar a la lista (ListView)
            ListViewItem fila = new ListViewItem(objF.numFactura.ToString());
            fila.SubItems.Add(objF.fechaFact.ToShortDateString());
            fila.SubItems.Add(objF.montoFact.ToString("C")); // Formato moneda
            lvFacturas.Items.Add(fila);

            // 5. Mostrar los totales en los Labels
            lblTotalFact.Text = objF.totalFacturas().ToString();
            lblTotalSub.Text = objF.calculaTotalSubtotal().ToString("C");
            lblComision.Text = objF.calculaComision().ToString("C");
        }
        

        private void lblComision_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalSub_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalFact_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }

        private void txtFechaFact_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMontoFact_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumFact_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lvFacturas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblFecha_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configurar ListView para que muestre subitems (modo Details) y columnas
            lvFacturas.View = View.Details;
            lvFacturas.FullRowSelect = true;
            lvFacturas.Columns.Clear();
            lvFacturas.Columns.Add("N° Factura", 100);
            lvFacturas.Columns.Add("Fecha", 150);
            lvFacturas.Columns.Add("Monto", 100);

            // Mostrar fecha actual
            lblFecha.Text = DateTime.Now.ToString();
        }
    }
}
