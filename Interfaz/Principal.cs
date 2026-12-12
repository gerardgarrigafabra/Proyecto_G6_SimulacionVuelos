using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace Interfaz
{
    public partial class Principal : Form
    {
        FlightPlanList listaAviones = new FlightPlanList();
        FlightPlan F1;
        FlightPlan F2;

        int tiempoCiclo;
        int distSeguridad;

        // ---------- Elementos visuales de la pantalla principal ----------
        Button botonPaso1;
        Button botonPaso2;
        Button botonPaso3;
        Button botonCompanias;
        ToolStripStatusLabel estado;

        // Radar animado del fondo (solo es decoración con aviones de demostración)
        System.Windows.Forms.Timer timerAnimacion;
        float anguloBarrido = 0;
        int contadorAnimacion = 0;

        // Rutas de los aviones de demostración (valores entre -1 y 1, relativos al radio del radar)
        float[] rutaX0 = new float[] { -0.8f, 0.8f, -0.2f, 0.5f };
        float[] rutaY0 = new float[] { -0.45f, -0.5f, 0.85f, 0.75f };
        float[] rutaX1 = new float[] { 0.8f, -0.8f, 0.3f, -0.7f };
        float[] rutaY1 = new float[] { 0.4f, 0.45f, -0.85f, -0.5f };
        int[] periodoRuta = new int[] { 260, 300, 220, 340 };   // ticks que tarda cada avión en hacer su ruta
        int[] desfaseRuta = new int[] { 0, 80, 40, 150 };
        Color[] coloresDemo = new Color[]
        {
            Color.FromArgb(0, 200, 255),
            Color.FromArgb(255, 170, 40),
            Color.FromArgb(255, 90, 200),
            Color.FromArgb(140, 255, 120)
        };

        public Principal()
        {
            InitializeComponent();

            // Tabla de compañías de la base de datos y su opción en el menú
            new CompanyList().CrearTabla();
            ToolStripMenuItem menuCompañias = new ToolStripMenuItem("Gestión de compañías");
            menuCompañias.Click += new EventHandler(this.menuCompañias_Click);
            menúSimulacionToolStripMenuItem.DropDownItems.Add(menuCompañias);

            // Quitamos la imagen de fondo antigua: ahora el fondo es un radar dibujado
            this.BackgroundImage = null;
            this.DoubleBuffered = true;
            this.Text = "Flight Control Simulator";
            this.Size = new Size(1100, 700);

            TemaVisual.Aplicar(this);
            CrearInterfaz();
            CrearBarraEstado();
            ActualizarPasos();

            // El radar se dibuja encima del fondo del tema
            this.Paint += new PaintEventHandler(Principal_Paint);

            timerAnimacion = new System.Windows.Forms.Timer();
            timerAnimacion.Interval = 40;
            timerAnimacion.Tick += new EventHandler(timerAnimacion_Tick);
            timerAnimacion.Start();

            this.FormClosed += new FormClosedEventHandler(Principal_FormClosed);
        }

        private void Principal_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerAnimacion.Stop();
        }

        // Cada tick gira el barrido del radar y avanza los aviones de demostración
        private void timerAnimacion_Tick(object sender, EventArgs e)
        {
            contadorAnimacion++;

            anguloBarrido = anguloBarrido + 2.5f;
            if (anguloBarrido >= 360)
            {
                anguloBarrido = anguloBarrido - 360;
            }

            Invalidate();
        }

        // Títulos y botones de los tres pasos
        private void CrearInterfaz()
        {
            Label titulo = new Label();
            titulo.Text = "FLIGHT CONTROL";
            titulo.Font = new Font("Segoe UI", 34, FontStyle.Bold);
            titulo.ForeColor = Color.White;
            titulo.BackColor = Color.Transparent;
            titulo.Location = new Point(46, 62);
            titulo.AutoSize = true;

            Label subtitulo = new Label();
            subtitulo.Text = "Deconflicting tool · Simulador de tráfico aéreo";
            subtitulo.Font = new Font("Segoe UI", 14);
            subtitulo.ForeColor = TemaVisual.ColorAcento;
            subtitulo.BackColor = Color.Transparent;
            subtitulo.Location = new Point(54, 138);
            subtitulo.AutoSize = true;

            Label grupo = new Label();
            grupo.Text = "Grupo 6 · Guillem Zapater, Pau Tondo, Gerard Garriga, Luca Romero";
            grupo.Font = new Font("Segoe UI", 10);
            grupo.ForeColor = TemaVisual.ColorTextoSuave;
            grupo.BackColor = Color.Transparent;
            grupo.Location = new Point(56, 172);
            grupo.AutoSize = true;

            Label pasos = new Label();
            pasos.Text = "EMPIEZA AQUÍ";
            pasos.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            pasos.ForeColor = TemaVisual.ColorTextoSuave;
            pasos.BackColor = Color.Transparent;
            pasos.Location = new Point(56, 250);
            pasos.AutoSize = true;

            botonPaso1 = CrearBotonPaso(280);
            botonPaso1.Click += new EventHandler(introducciónDeDatosToolStripMenuItem_Click);

            botonPaso2 = CrearBotonPaso(358);
            botonPaso2.Click += new EventHandler(distanciasDeSeguridadYTiemposDeCicloToolStripMenuItem_Click);

            botonPaso3 = CrearBotonPaso(436);
            botonPaso3.Click += new EventHandler(simulaciónDeVuelosToolStripMenuItem_Click);

            botonCompanias = CrearBotonPaso(530);
            botonCompanias.Text = "+     Gestión de compañías";
            botonCompanias.Click += new EventHandler(this.menuCompañias_Click);

            this.Controls.Add(botonCompanias);
            this.Controls.Add(titulo);
            this.Controls.Add(subtitulo);
            this.Controls.Add(grupo);
            this.Controls.Add(pasos);
            this.Controls.Add(botonPaso1);
            this.Controls.Add(botonPaso2);
            this.Controls.Add(botonPaso3);
        }

        // Crea un botón grande de paso, colocado en la altura y indicada
        private Button CrearBotonPaso(int y)
        {
            Button boton = new Button();
            boton.Location = new Point(54, y);
            boton.Size = new Size(430, 64);
            boton.TextAlign = ContentAlignment.MiddleLeft;
            boton.Padding = new Padding(18, 0, 0, 0);

            TemaVisual.EstilizarBoton(boton);
            boton.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            return boton;
        }

        // Barra de estado de la parte de abajo
        private void CrearBarraEstado()
        {
            StatusStrip barra = new StatusStrip();

            barra.BackColor = Color.FromArgb(6, 14, 26);
            barra.ForeColor = Color.White;
            barra.SizingGrip = false;

            ToolStripStatusLabel nombre = new ToolStripStatusLabel();
            nombre.Text = "FLIGHT CONTROL SIMULATOR";
            nombre.ForeColor = Color.White;
            nombre.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            estado = new ToolStripStatusLabel();
            estado.ForeColor = TemaVisual.ColorVerde;
            estado.Spring = true;
            estado.TextAlign = ContentAlignment.MiddleRight;

            barra.Items.Add(nombre);
            barra.Items.Add(estado);

            this.Controls.Add(barra);
        }

        // Pone en cada botón de paso si ya está hecho (✓) y cambia el estado de la barra de abajo
        private void ActualizarPasos()
        {
            bool datosListos = listaAviones.GetListSize() >= 2;
            bool parametrosListos = tiempoCiclo != 0;

            botonPaso1.Text = "1     Introducir planes de vuelo";
            botonPaso2.Text = "2     Distancia de seguridad y tiempo de ciclo";
            botonPaso3.Text = "3     Iniciar la simulación";

            if (datosListos == true)
            {
                botonPaso1.Text = botonPaso1.Text + "     ✓";
                botonPaso1.FlatAppearance.BorderColor = TemaVisual.ColorVerde;
            }
            if (parametrosListos == true)
            {
                botonPaso2.Text = botonPaso2.Text + "     ✓";
                botonPaso2.FlatAppearance.BorderColor = TemaVisual.ColorVerde;
            }

            // El paso 3 se ilumina cuando ya se puede simular
            if (datosListos == true && parametrosListos == true)
            {
                botonPaso3.BackColor = Color.FromArgb(0, 110, 190);
                botonPaso3.FlatAppearance.BorderColor = TemaVisual.ColorAcento;
                estado.Text = "Listo para simular";
                estado.ForeColor = TemaVisual.ColorVerde;
            }
            else
            {
                botonPaso3.BackColor = Color.FromArgb(20, 44, 74);
                botonPaso3.FlatAppearance.BorderColor = TemaVisual.ColorBorde;
                estado.Text = "Faltan datos para simular";
                estado.ForeColor = Color.FromArgb(255, 190, 80);
            }
        }

        // ============================================================
        //   RADAR ANIMADO DEL FONDO
        // ============================================================

        private void Principal_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            // Centro y radio del radar: en la parte derecha de la ventana
            float alto = this.ClientSize.Height;
            float ancho = this.ClientSize.Width;
            float radio = alto * 0.36f;
            float cx = ancho * 0.72f;
            float cy = alto * 0.52f;

            // Anillos y cruz del radar
            Pen anillo = new Pen(Color.FromArgb(70, 60, 220, 140), 1.2f);
            for (int k = 1; k <= 3; k++)
            {
                g.DrawEllipse(anillo, cx - radio * k / 3, cy - radio * k / 3, radio * 2 * k / 3, radio * 2 * k / 3);
            }
            Pen cruz = new Pen(Color.FromArgb(40, 60, 220, 140), 1f);
            g.DrawLine(cruz, cx - radio, cy, cx + radio, cy);
            g.DrawLine(cruz, cx, cy - radio, cx, cy + radio);
            anillo.Dispose();
            cruz.Dispose();

            // Barrido: cuña que se apaga detrás de la línea
            for (int k = 0; k < 10; k++)
            {
                SolidBrush cuna = new SolidBrush(Color.FromArgb(46 - k * 4, 60, 220, 140));
                g.FillPie(cuna, cx - radio, cy - radio, radio * 2, radio * 2, anguloBarrido - 5 * (k + 1), 5);
                cuna.Dispose();
            }
            double radianes = anguloBarrido * Math.PI / 180.0;
            Pen lineaBarrido = new Pen(Color.FromArgb(150, 60, 220, 140), 1.5f);
            g.DrawLine(lineaBarrido, cx, cy, cx + radio * (float)Math.Cos(radianes), cy + radio * (float)Math.Sin(radianes));
            lineaBarrido.Dispose();

            // Aviones de demostración: posiciones calculadas a partir del contador
            int n = rutaX0.Length;
            float[] px = new float[n];
            float[] py = new float[n];

            for (int i = 0; i < n; i++)
            {
                // t va de 0 a 1 a lo largo de la ruta y vuelve a empezar
                float t = (float)((contadorAnimacion + desfaseRuta[i]) % periodoRuta[i]) / periodoRuta[i];

                px[i] = cx + radio * (rutaX0[i] + (rutaX1[i] - rutaX0[i]) * t);
                py[i] = cy + radio * (rutaY0[i] + (rutaY1[i] - rutaY0[i]) * t);
            }

            // Si dos aviones se acercan demasiado, se marcan en rojo (como en la simulación real)
            for (int i = 0; i < n; i++)
            {
                bool enConflicto = false;
                for (int j = 0; j < n; j++)
                {
                    float dx = px[i] - px[j];
                    float dy = py[i] - py[j];
                    if (i != j && Math.Sqrt(dx * dx + dy * dy) < radio * 0.22)
                    {
                        enConflicto = true;
                    }
                }

                // Los aviones se dibujan de dos en dos en cada pasada: primero el círculo de seguridad
                SolidBrush relleno;
                Pen borde;
                if (enConflicto == true)
                {
                    relleno = new SolidBrush(Color.FromArgb(60, 255, 50, 50));
                    borde = new Pen(Color.FromArgb(230, 255, 70, 70), 2f);
                }
                else
                {
                    relleno = new SolidBrush(Color.FromArgb(18, 60, 220, 140));
                    borde = new Pen(Color.FromArgb(90, 60, 220, 140), 1f);
                }
                float rs = radio * 0.11f;
                g.FillEllipse(relleno, px[i] - rs, py[i] - rs, rs * 2, rs * 2);
                g.DrawEllipse(borde, px[i] - rs, py[i] - rs, rs * 2, rs * 2);
                relleno.Dispose();
                borde.Dispose();
            }

            for (int i = 0; i < n; i++)
            {
                double angulo = Math.Atan2(rutaY1[i] - rutaY0[i], rutaX1[i] - rutaX0[i]);
                TemaVisual.DibujarAvion(g, px[i], py[i], angulo, coloresDemo[i], 1.1f, true);
            }
        }

        // ============================================================
        //   MENÚ Y BOTONES
        // ============================================================

        //Dependiendo de el boton, abrimos uno o otro formulario y nos pasamos la informacion
        private void introducciónDeDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Data1 form = new Data1();

            form.ShowDialog();

            listaAviones = form.GetFlightPlans();

            if (listaAviones.GetListSize() >= 2)
            {
                F1 = listaAviones.GetFlightPlan(0);
                F2 = listaAviones.GetFlightPlan(1);
            }
            else
            {
                MessageBox.Show("Por favor, introduzca los datos de los dos vuelos.");
            }

            ActualizarPasos();
        }

        private void menuCompañias_Click(object sender, EventArgs e)
        {
            CompanyForm form = new CompanyForm();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void distanciasDeSeguridadYTiemposDeCicloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Data2 form = new Data2();
            form.ShowDialog();
            tiempoCiclo = form.GetTiempoCiclo();
            distSeguridad = form.GetDistanciaSeguridad();

            ActualizarPasos();
        }

        //Simulamos los vuelos y comprobamos si hay conflicto, si lo hay, preguntamos si queremos resolverlo automaticamente
        private void simulaciónDeVuelosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (F1 != null && F2 != null && tiempoCiclo != 0)
            {
                bool conflicto = listaAviones.HayConflictoFuturo(distSeguridad);

                if (conflicto == true)
                {
                    string respuesta = MessageBox.Show("Los vuelos entrarán en conflicto. ¿Quieres resolverlo automáticamente?",
                        "Conflicto", MessageBoxButtons.YesNo).ToString();

                    if (respuesta == "Yes")
                    {
                        conflicto = listaAviones.ResolverConflictosLista(distSeguridad);

                        if (conflicto == false)
                        {
                            MessageBox.Show("Conflicto resuelto.");
                        }
                        else
                        {
                            MessageBox.Show("No se ha podido resolver el conflicto cambiando la velocidad.");
                        }
                    }
                }
                //Si no hay conflicto, se haya resuelto o no, abrimos el formulario de simulación
                SimulacionVuelos form = new SimulacionVuelos(listaAviones, tiempoCiclo, distSeguridad);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Por favor, introduzca los datos de los vuelos antes de iniciar la simulación.");
            }
        }
    }
}
