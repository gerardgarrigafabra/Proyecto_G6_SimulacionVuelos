using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class DataGridForm : Form
    {
        FlightPlan F1, F2;
        FlightPlanList listaAviones;

        public DataGridForm(FlightPlanList listaAviones)
        {
            InitializeComponent();
            this.listaAviones = listaAviones;
            F1 = listaAviones.GetFlightPlan(0);
            F2 = listaAviones.GetFlightPlan(1);
            TemaVisual.Aplicar(this);
            this.Text = "Flight Control · Vuelos en el espacio aéreo";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //nos quedamos con la fila seleccionada y abrimos el formulario PlaneDistance con los datos del avión seleccionado
            int fila = e.RowIndex;

            // Si se hace clic en la cabecera o fuera de las filas no hay que abrir nada
            if (fila >= 0 && fila < listaAviones.GetListSize())
            {
                PlaneDistance form = new PlaneDistance(listaAviones, fila);
                form.ShowDialog();
            }
        }

        private void DataGridForm_Load(object sender, EventArgs e)
        {
            //BLO2
            dataGridView1.Columns.Add("Col1", "ID");
            dataGridView1.Columns.Add("ColCompany", "Compañía");
            dataGridView1.Columns.Add("ColTelefono", "Teléfono");
            dataGridView1.Columns.Add("ColEmail", "Email");
            dataGridView1.Columns.Add("Col2", "Velocidad");
            dataGridView1.Columns.Add("Col3", "Posicion");
            dataGridView1.Columns.Add("Col4", "Destino");

            CompanyList companias = new CompanyList();
            this.ClientSize = new Size(1100, 450);
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                FlightPlan F = listaAviones.GetFlightPlan(i);
                string posicion = F.GetCurrentPosition().GetX().ToString("F2") + ", " + F.GetCurrentPosition().GetY().ToString("F2");
                string destino = F.GetFinalPosition().GetX().ToString("F2") + ", " + F.GetFinalPosition().GetY().ToString("F2");

               
                Company c = companias.Buscar(F.GetCompany());
                dataGridView1.Rows.Add(F.GetId(), F.GetCompany(), c.GetTelefono(), c.GetEmail(), F.GetVelocidad(), posicion, destino);
            }
        }

    }
}
