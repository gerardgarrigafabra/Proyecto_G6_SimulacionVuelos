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
    public partial class InfoAvion : Form
    {
        FlightPlan avionEscogido;
        public InfoAvion(FlightPlan avionEscogido)
        {
            InitializeComponent();
            this.Text = "Flight Control · Información del vuelo";
            this.avionEscogido = avionEscogido;
            TemaVisual.Aplicar(this);
        }


        private void InfoAvion_Load(object sender, EventArgs e)
        {
            //Cargamos el DataGridView con la información del avión seleccionado
            dgvInfo.Columns.Add("Col1", "ID");
            dgvInfo.Columns.Add("ColCompany", "Compañía");
            dgvInfo.Columns.Add("ColTelefono", "Teléfono");
            dgvInfo.Columns.Add("ColEmail", "Email");
            dgvInfo.Columns.Add("Col2", "Velocidad");
            dgvInfo.Columns.Add("Col3", "Posicion");
            dgvInfo.Columns.Add("Col4", "Destino");
            dgvInfo.Columns.Add("ColEstado", "Estado");

            dgvInfo.Dock = DockStyle.Fill;
            dgvInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarFila();

        }

        private void CargarFila()
        {
            dgvInfo.Rows.Clear();
            //Cargamos los datos del avión seleccionado en el DataGridView
            CompanyList companias = new CompanyList();
            Company c = companias.Buscar(avionEscogido.GetCompany());

            string posicion = avionEscogido.GetCurrentPosition().GetX().ToString("F2") + ", " + avionEscogido.GetCurrentPosition().GetY().ToString("F2");
            string destino = avionEscogido.GetFinalPosition().GetX().ToString("F2") + ", " + avionEscogido.GetFinalPosition().GetY().ToString("F2");

            string estado;
            //Miramos si el avión ha llegado al destino o no
            if (avionEscogido.HasArrived())
                estado = "Ha llegado al destino";
            else
                estado = "En ruta";

            dgvInfo.Rows.Add(avionEscogido.GetId(), avionEscogido.GetCompany(), c.GetTelefono(), c.GetEmail(), avionEscogido.GetVelocidad(), posicion, destino, estado);

            // Dejamos la velocidad actual escrita en el textbox
            velocidadNueva.Text = avionEscogido.GetVelocidad().ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void velocidadBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double nuevaVelocidad = Convert.ToDouble(velocidadNueva.Text);

                if (nuevaVelocidad > 0)
                {
                    avionEscogido.SetVelocidad(nuevaVelocidad);
                    CargarFila(); // refrescamos la tabla con la nueva velocidad
                    Close();
                }
                else
                {
                    MessageBox.Show("La velocidad debe ser mayor que 0.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Escribe un número válido.");
            }

        }

    }
}
