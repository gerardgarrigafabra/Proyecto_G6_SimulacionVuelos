using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class Data1 : Form
    {
        public Data1()
        {
            InitializeComponent();
        }
        FlightPlanList listaAviones = new FlightPlanList();
        private void buttonInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                FlightPlan F1 = new FlightPlan(
                    id1.Text,
                    Convert.ToDouble(initialPositionX1.Text),
                    Convert.ToDouble(initialPositionY1.Text),
                    Convert.ToDouble(finalPositionX1.Text),
                    Convert.ToDouble(finalPositionY1.Text),
                    Convert.ToDouble(velocidad1.Text)
                );

                FlightPlan F2 = new FlightPlan(
                    id2.Text,
                    Convert.ToDouble(initialPositionX2.Text),
                    Convert.ToDouble(initialPositionY2.Text),
                    Convert.ToDouble(finalPositionX2.Text),
                    Convert.ToDouble(finalPositionY2.Text),
                    Convert.ToDouble(velocidad2.Text)
                );

                //Comprovem que les dades siguin correctes
                if (F1.GetVelocidad() < 0 || F2.GetVelocidad() < 0)
                {
                    MessageBox.Show("ERROR: La velocidad no puede ser negativa");
                    return;
                }
                
                if (id1.Text == "" || id2.Text == "" || company1.Text == "" || company2.Text == "" ||
                    id1.Text.Contains(" ") || id2.Text.Contains(" ") || company1.Text.Contains(" ") || company2.Text.Contains(" "))
                {
                    MessageBox.Show("ERROR: el ID y la compañía no pueden estar vacíos ni tener espacios");
                    return;
                }

                F1.SetCompany(company1.Text);
                F2.SetCompany(company2.Text);

                listaAviones.AddFlightPlan(F1);
                listaAviones.AddFlightPlan(F2);

                MessageBox.Show("Datos cargados correctamente");
            }
            catch (FormatException)
            {
                MessageBox.Show("ERROR: formato incorrecto");
            }
        }

        private void buttonCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void buttonAutomatico_Click(object sender, EventArgs e)
        {
            //Valors per defecte
            id1.Text = "A";
            initialPositionX1.Text = "20";
            initialPositionY1.Text = "20";
            finalPositionX1.Text = "480";
            finalPositionY1.Text = "480";
            velocidad1.Text = "10";
            company1.Text = "Iberia";


            id2.Text = "B";
            initialPositionX2.Text = "480";
            initialPositionY2.Text = "20";
            finalPositionX2.Text = "20";
            finalPositionY2.Text = "480";
            velocidad2.Text = "10";
            company2.Text = "Vueling";
        }

        public FlightPlanList GetFlightPlans()
        {
            return listaAviones;
        }

        private void CargarFichero_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Ficheros de texto|*.txt";
            dialogo.Title = "Selecciona el fichero con los planes de vuelo";
            dialogo.ShowDialog();

            // Si el usuario cancela, FileName se queda vacío
            if (dialogo.FileName != "")
            {
                try
                {
                    nombreFichero.Text = dialogo.FileName; // muestro cuál se ha elegido
                    listaAviones = new FlightPlanList();
                    bool cargaCorrecta = listaAviones.leerFichero(dialogo.FileName);

                    if (cargaCorrecta == false)
                    {
                        MessageBox.Show("ERROR: el fichero contiene datos incorrectos");
                        listaAviones = new FlightPlanList();
                        return;
                    }
                    if (listaAviones.GetListSize() < 2) //Comprovem que hi hagi almenys 2 vols
                    {
                        MessageBox.Show("ERROR: el fichero debe contener al menos 2 vuelos");
                        listaAviones = new FlightPlanList();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Datos cargados correctamente: " + listaAviones.GetListSize() + " vuelos");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("ERROR: formato incorrecto");
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("ERROR: fichero no encontrado");
                }
            }
        }

        private void Data1_Load(object sender, EventArgs e)
        {
            //Amb tots els forms, apliquem el tema visual.
            TemaVisual.Aplicar(this);
            this.Text = "Flight Control · Planes de vuelo";
        }
    }
}
