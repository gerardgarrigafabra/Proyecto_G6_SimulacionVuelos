using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Interfaz
{
    public partial class SimulacionVuelos : Form
    {
     
        int tiempoCiclo;
        List<PictureBox> listaPictureBoxes = new List<PictureBox>(); // Llista de pictureboxes

        Stack<List<Position>> historialposiciones = new Stack<List<Position>>(); // Guarda las posiciones de los aviones durante el recorrido
        FlightPlanList listaAviones = new FlightPlanList();
        int distanciaSeguridad;


        public SimulacionVuelos(FlightPlanList listaAviones, int tiempoCiclo, int distSeguridad)
        {
            InitializeComponent();

            Button informe = new Button();
            informe.Text = "Informe cambios";
            informe.Size = buttonGuardar.Size;
            informe.Location = new Point(buttonGuardar.Left - buttonGuardar.Width - 10, buttonGuardar.Top);
            informe.Click += new EventHandler(this.informe_Click);
            this.Controls.Add(informe);

            TemaVisual.Aplicar(this);

            this.listaAviones = listaAviones;
            this.tiempoCiclo = tiempoCiclo;
            this.distanciaSeguridad = distSeguridad;

        }

        //Dibujamos las lineas de los vuelos y los circulos de seguridad
        private void Panel_Paint(object sender, PaintEventArgs e)
        {   
            for ( int i = 0; i < listaAviones.GetListSize(); i++ )
            {
                Pen myPen = new Pen(Color.Blue);
                e.Graphics.DrawLine(myPen,
                    (float)listaAviones.GetFlightPlan(i).GetInitialPosition().GetX(), (float)listaAviones.GetFlightPlan(i).GetInitialPosition().GetY(),
                    (float)listaAviones.GetFlightPlan(i).GetFinalPosition().GetX(), (float)listaAviones.GetFlightPlan(i).GetFinalPosition().GetY());

                myPen.Dispose();
                
                using (Graphics g = Panel.CreateGraphics())
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    int radio = distanciaSeguridad/2;
                    int diametro = radio * 2;

                    g.DrawEllipse(
                        pen,
                        (float)listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX() - radio,
                        (float)listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY() - radio,
                        diametro,
                        diametro);

                }
            }
        }

        //Movemos los aviones y comprobamos si hay conflicto, en caso de que lo haya, mostramos un mensaje de alerta
        private void Mover_Click(object sender, EventArgs e)
        {
            // Comprobamos si queda algún vuelo que no haya llegado
            bool quedanEnMovimiento = false;
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                if (listaAviones.GetFlightPlan(i).HasArrived() == false)
                {
                    quedanEnMovimiento = true;
                }
            }

            // Si todos han llegado, paramos el movimiento automático y no hacemos nada más
            if (quedanEnMovimiento == false)
            {
                timer1.Stop();
                AutoMov.Text = "Movimiento Automatico";
                return;
            }

            historialposiciones.Push(listaAviones.GuardarPosiciones());
            listaAviones.Mover(tiempoCiclo);
            Panel.Refresh();

            historialposiciones.Push(listaAviones.GuardarPosiciones());
            listaAviones.Mover(tiempoCiclo);
            Panel.Refresh();

            for (int i = 0; i<listaAviones.GetListSize(); i++)
            {
                listaPictureBoxes[i].Location = new Point(
                    Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX()) - 10,
                    Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY()) - 10);
            }

            if (listaAviones.HayConflicto(distanciaSeguridad) == true)
            {
                labelAlarma.Text = ("¡ALERTA! Vuelos En Conflicto");
                labelAlarma.Visible = true;
            }
            else
            {
                labelAlarma.Visible = false;
            }
        }

        // informa de si los vuelos entraran en conflicto o no
        private void buttonConflicto_Click(object sender, EventArgs e)
        {
            bool conflicto = listaAviones.HayConflictoFuturo(distanciaSeguridad);

            if (conflicto == true)
                MessageBox.Show("Los vuelos entrarán en conflicto.");
            else
                MessageBox.Show("Los vuelos no entrarán en conflicto.");
        }

        // Movimiento automatico de los aviones, cada 100 milisegundos se mueve un paso
        private void MovAuto_Click(object sender, EventArgs e)
        {
            if (AutoMov.Text == "Movimiento Automatico")
            {
                timer1.Interval = 100;
                timer1.Start();

                AutoMov.Text = "PARAR";
            }
            else
            {
                timer1.Stop();
                AutoMov.Text = "Movimiento Automatico";
            }
        }

        private void MostarVuelosBtn_Click(object sender, EventArgs e)
        {
            // Abrimos un formulario que muestra los vuelos en una tabla
            DataGridForm form = new DataGridForm(listaAviones);
            form.ShowDialog();
        }

        private void CambiarVelocidadBtn_Click(object sender, EventArgs e)
        {
            // Cambiamos la velocidad de un vuelo, si no existe el vuelo con esa ID, mostramos un mensaje de error
            try
            {
                int nuevaVel = Convert.ToInt32(textBoxNuevaVelocidad.Text);
                string id = textBoxID.Text;
                if (nuevaVel > 0)
                {
                    bool encontrado = false;
                    for (int i = 0; i < listaAviones.GetListSize(); i++)
                    {
                        if (id == listaAviones.GetFlightPlan(i).GetId())
                        {
                            listaAviones.GetFlightPlan(i).SetVelocidad(nuevaVel);
                            listaAviones.RestartList();
                            historialposiciones.Clear();
                            MessageBox.Show("Velocidad del vuelo cambiada");
                            encontrado = true;
                        }
                    }
                    if (encontrado == false)
                    {
                        MessageBox.Show("No existe ningún vuelo con esa ID");
                    }

                }
                else
                {
                    MessageBox.Show("Introduce un numero entero positivo");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Introduce un numero entero");
            }
        }

        private void SimulacionVuelos_Load(object sender, EventArgs e)
        {
            Panel.Dock = DockStyle.None;
            Panel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Panel.Size = new Size(500, 500);
            Panel.MinimumSize = new Size(500, 500);
            Panel.MaximumSize = new Size(500, 500);

            // primer PictureBox

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                PictureBox avion = new PictureBox();

                avion.Size = new Size(20, 20);
                avion.SizeMode = PictureBoxSizeMode.StretchImage;
                avion.Image = new Bitmap("Avion.gif");

                avion.Location = new Point(
                    Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX()) - 10,
                    Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY()) - 10);

                avion.Tag = listaAviones.GetFlightPlan(i); 
                avion.Click += new System.EventHandler(this.evento);
                listaPictureBoxes.Add(avion);
                Panel.Controls.Add(avion);
            }
        }

        private void evento(object sender, EventArgs e)
        {
            // Al hacer clic en un avión, se abre un formulario con la información del vuelo
            PictureBox p = (PictureBox)sender;
            FlightPlan avionEscogido = (FlightPlan)p.Tag;

            InfoAvion form = new InfoAvion(avionEscogido);
            form.ShowDialog();
        }

        private void deshacerBtn_Click(object sender, EventArgs e)
        {
            // Deshacemos el último movimiento de los aviones, si no hay movimientos para deshacer, mostramos un mensaje de error
            timer1.Stop();
            AutoMov.Text= "Movimiento Automatico";
            if (listaAviones.DeshacerPaso()==true)
            {
                Panel.Refresh();

                for (int i = 0; i < listaAviones.GetListSize(); i++)
                {
                    listaPictureBoxes[i].Location = new Point(
                        Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX()) - 10,
                        Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY()) - 10);
                }
                if (listaAviones.HayConflicto(distanciaSeguridad) == true) //volvemos a comprobar si hay conflicto despues de deshacer el paso
                {
                    labelAlarma.Text = ("¡ALERTA! Vuelos En Conflicto");
                    labelAlarma.Visible = true;
                }
                else
                {
                    labelAlarma.Visible = false;
                }
            }
            else
            {
                MessageBox.Show("No hay movimientos para deshacer");
            }
        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            // Guardamos los planes de vuelo en un fichero de texto, si no se puede guardar, mostramos un mensaje de error
            timer1.Stop();
            AutoMov.Text = "Movimiento Automatico";

            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Ficheros de texto|*.txt";
            dialogo.DefaultExt = "txt";
            dialogo.Title = "Guardar los planes de vuelo";
            dialogo.ShowDialog();

            if (dialogo.FileName != "")
            {
                try
                {
                    listaAviones.guardarFichero(dialogo.FileName);
                    MessageBox.Show("Planes de vuelo guardados");
                }
                catch (IOException)
                {
                    MessageBox.Show("ERROR: no se ha podido guardar el fichero");
                }
            }
        }

        private void informe_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            AutoMov.Text = "Movimiento Automatico";

            if (listaAviones.HayCambiosVelocidad() == false)
            {
                MessageBox.Show("No hay cambios de velocidad que informar");
            }
            else
            {
                SaveFileDialog dialogo = new SaveFileDialog();
                dialogo.Filter = "Ficheros de texto|*.txt";
                dialogo.Title = "Guardar el informe de cambios";
                dialogo.ShowDialog();

                if (dialogo.FileName != "")
                {
                    try
                    {
                        listaAviones.GuardarInforme(dialogo.FileName, distanciaSeguridad, new CompanyList());
                        MessageBox.Show("Informe guardado");
                    }
                    catch (IOException)
                    {
                        MessageBox.Show("ERROR: no se ha podido guardar el fichero");
                    }
                }
            }
        }

        private void buttonCerrar_Click(object sender, EventArgs e)

        { 
            timer1.Stop();
            Close();
        }

        private void reiniciarBtn_Click(object sender, EventArgs e)
        {
            // Reiniciamos la simulación, los aviones vuelven a su posición inicial y se borra el historial de movimientos
            timer1.Stop();
            AutoMov.Text = "Movimiento Automatico";

            listaAviones.RestartList();

            historialposiciones.Clear();

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                listaPictureBoxes[i].Location = new Point(
                    Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX()) - 10,
                    Convert.ToInt32(listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY()) - 10);
            }

            Panel.Refresh();
            labelAlarma.Visible = false;

            MessageBox.Show("Todos los vuelos han vuelto a su posición inicial.");
        }

        private void corregirVelBtn_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            AutoMov.Text = "Movimiento Automatico";

            if (listaAviones.HayConflictoFuturo(distanciaSeguridad) == false)
            {
                MessageBox.Show("No hay ningún conflicto futuro que resolver.");
                return;
            }

            // El método devuelve false cuando consigue resolver el conflicto.
            bool sigueHabiendoConflicto =
                listaAviones.ResolverConflictosLista(distanciaSeguridad);

            if (sigueHabiendoConflicto)
            {
                MessageBox.Show(
                    "No se ha podido resolver el conflicto cambiando la velocidad.");
                return;
            }

            // Aplicamos las nuevas velocidades desde las posiciones iniciales.
            listaAviones.RestartList();
            historialposiciones.Clear();

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                listaPictureBoxes[i].Location = new Point(
                    Convert.ToInt32(
                        listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX()) - 10,
                    Convert.ToInt32(
                        listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY()) - 10);
            }

            Panel.Refresh();
            labelAlarma.Visible = false;

            MessageBox.Show("Conflicto resuelto. La simulación se ha reiniciado.");
        }

    }
    
}
