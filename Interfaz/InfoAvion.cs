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

            // Dos filas nuevas debajo de la compañía
            Company c = new CompanyList().Buscar(avionEscogido.GetCompany());
            int paso = txtCompany.Top - txtDestino.Top;
            AñadirFila("Teléfono", c.GetTelefono(), paso);
            AñadirFila("Email", c.GetEmail(), 2 * paso);
            button1.Top = button1.Top + 2 * paso;
            this.ClientSize = new Size(this.ClientSize.Width, this.ClientSize.Height + 2 * paso);
            TemaVisual.Aplicar(this);
        }

        private void AñadirFila(string titulo, string valor, int desplazamiento)
        {
            Label etiqueta = new Label();
            etiqueta.Text = titulo;
            etiqueta.AutoSize = true;
            etiqueta.Location = new Point(label6.Left, label6.Top + desplazamiento);
            this.Controls.Add(etiqueta);

            TextBox caja = new TextBox();
            caja.Text = valor;
            caja.ReadOnly = true;
            caja.Location = new Point(txtCompany.Left, txtCompany.Top + desplazamiento);
            caja.Width = txtCompany.Width;
            this.Controls.Add(caja);
        }

        private void InfoAvion_Load(object sender, EventArgs e)
        {
            //Cargamos la ibformación del avión escogido en los textboxes
            txtId.Text = avionEscogido.GetId();
            txtVelocidad.Text = avionEscogido.GetVelocidad().ToString();
            txtPosicion.Text = avionEscogido.GetCurrentPosition().GetX().ToString() + ", " + avionEscogido.GetCurrentPosition().GetY().ToString();
            txtDestino.Text= avionEscogido.GetFinalPosition().GetX().ToString() + ", " + avionEscogido.GetFinalPosition().GetY().ToString();
            txtCompany.Text = avionEscogido.GetCompany();
            if (avionEscogido.HasArrived())
            {
                txtEstado.Text = "Ha llegado al destino";
                txtEstado.ForeColor = TemaVisual.ColorVerde;
            }
            else
            {
                txtEstado.Text = "En route";
                txtEstado.ForeColor = TemaVisual.ColorAcento;
            }
                
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
