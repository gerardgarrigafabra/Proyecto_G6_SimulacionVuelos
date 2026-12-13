using FlightLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace Interfaz
{
    public partial class SimulacionVuelos : Form
    {
        int tiempoCiclo;
        int distanciaSeguridad;
        FlightPlanList listaAviones = new FlightPlanList();

        // Guarda las posiciones de los aviones paso a paso (sirve para dibujar la estela de cada avión)
        Stack<List<Position>> historialposiciones = new Stack<List<Position>>();

        // ---------- Variables del radar (solo para dibujar) ----------
        const int TAMANO = 500;              // el radar es un cuadrado de 500 x 500
        const int ALTO = 540;                // el panel es más alto: debajo del radar hay una barra de información
        Bitmap buffer;                       // imagen donde se dibuja todo y luego se pasa al panel de golpe (evita parpadeos)
        System.Windows.Forms.Timer timerRadar;  // anima el barrido del radar y el parpadeo de la alarma
        int contadorRadar = 0;
        float anguloBarrido = 0;
        bool parpadeo = false;
        bool alarmaActiva = false;
        int numPasos = 0;                    // pasos de simulación realizados
        int avionBajoCursor = -1;            // posición en la lista del avión sobre el que está el ratón (-1 = ninguno)
        List<string> companias = new List<string>();   // companías distintas (cada una tiene su color)

        // ---------- Extras ----------
        Panel panelGrafica;                  // gráfica de la distancia mínima entre aviones
        ListBox listaRegistro;               // registro de eventos de la simulación
        Button botonSaltar;                  // botón "Saltar al conflicto"
        List<double> historialDistancia = new List<double>();   // distancia mínima entre aviones en cada paso
        List<string> llegadosAvisados = new List<string>();     // vuelos cuya llegada ya está en el registro

        // Predicción del conflicto (se calcula simulando el futuro con copias de los vuelos)
        bool prediccionPendiente = true;     // true = hay que volver a calcularla
        int pasosParaConflicto = -1;         // -1 = no se prevé conflicto
        int pasosPrediccionAnterior = -1;    // sirve para avisar con un pitido solo una vez
        float xPrediccion = 0;
        float yPrediccion = 0;
        string textoPrediccion = "";

        // Velocidad de la simulación automática
        int factorVelocidad = 1;             // 1, 2 o 5
        int intervaloAuto = 100;             // milisegundos entre pasos en el movimiento automático
        Button botonVelocidad;
        Button botonCaptura;
        Button botonSonido;

        Color[] coloresCompania = new Color[]
        {
            Color.FromArgb(0, 200, 255),     // cian
            Color.FromArgb(255, 170, 40),    // naranja
            Color.FromArgb(255, 90, 200),    // rosa
            Color.FromArgb(140, 255, 120),   // verde claro
            Color.FromArgb(255, 235, 90),    // amarillo
            Color.FromArgb(170, 130, 255)    // violeta
        };

        Font fuenteId = new Font("Consolas", 9, FontStyle.Bold);
        Font fuentePequena = new Font("Consolas", 8);
        Font fuenteCuadricula = new Font("Consolas", 7);
        Font fuenteGrande = new Font("Consolas", 11, FontStyle.Bold);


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

        // ============================================================
        //   CARGA DEL FORMULARIO
        // ============================================================
        private void SimulacionVuelos_Load(object sender, EventArgs e)
        {
            Panel.Dock = DockStyle.None;
            Panel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Panel.Size = new Size(TAMANO, ALTO);
            Panel.MinimumSize = new Size(TAMANO, ALTO);
            Panel.MaximumSize = new Size(TAMANO, ALTO);
            Panel.BackColor = Color.FromArgb(8, 18, 30);

            buffer = new Bitmap(TAMANO, ALTO);

            // Los números de los ejes ahora se dibujan dentro del radar
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;

            // Estilo de la alarma
            labelAlarma.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            labelAlarma.ForeColor = Color.FromArgb(255, 70, 70);
            labelAlarma.Padding = new Padding(8, 4, 8, 4);

            // Lista de compañías distintas, en el orden en que aparecen
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                string compania = listaAviones.GetFlightPlan(i).GetCompany();
                if (companias.Contains(compania) == false)
                {
                    companias.Add(compania);
                }
            }

            // Eventos del ratón sobre el radar (así se puede clicar en un avión)
            Panel.MouseMove += new MouseEventHandler(Panel_MouseMove);
            Panel.MouseClick += new MouseEventHandler(Panel_MouseClick);
            Panel.MouseLeave += new EventHandler(Panel_MouseLeave);
            this.FormClosed += new FormClosedEventHandler(SimulacionVuelos_FormClosed);

            CrearExtras();
            historialDistancia.Add(DistanciaMinimaActual());
            AnadirRegistro("Simulación lista. " + listaAviones.GetListSize() + " vuelos.");

            ActualizarAlarma(false);

            // Timer del radar: cada 50 ms gira el barrido y se redibuja
            timerRadar = new System.Windows.Forms.Timer(this.components);
            timerRadar.Interval = 50;
            timerRadar.Tick += new EventHandler(timerRadar_Tick);
            timerRadar.Start();
        }

        private void SimulacionVuelos_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerRadar.Stop();
            buffer.Dispose();
        }

        // Cada tick: gira el barrido, cambia el parpadeo y redibuja el radar
        private void timerRadar_Tick(object sender, EventArgs e)
        {
            contadorRadar++;

            if (prediccionPendiente == true)
            {
                CalcularPrediccion();
            }

            anguloBarrido = anguloBarrido + 3;
            if (anguloBarrido >= 360)
            {
                anguloBarrido = anguloBarrido - 360;
            }

            // El parpadeo cambia cada 8 ticks (0,4 segundos)
            parpadeo = (contadorRadar / 8) % 2 == 0;

            if (alarmaActiva == true)
            {
                if (parpadeo == true)
                {
                    labelAlarma.BackColor = Color.FromArgb(200, 30, 30);
                    labelAlarma.ForeColor = Color.White;
                }
                else
                {
                    labelAlarma.BackColor = Color.FromArgb(11, 20, 33);
                    labelAlarma.ForeColor = Color.FromArgb(255, 70, 70);
                }
            }

            Panel.Invalidate();
        }

        // ============================================================
        //   EXTRAS: botón saltar, gráfica y registro de eventos
        // ============================================================

        // Crea (con código) el botón "Saltar al conflicto", la gráfica y el registro.
        // Se colocan a la derecha del radar, así no se pisan con los demás controles.
        private void CrearExtras()
        {
            // El formulario se agranda si hace falta para que quepa todo
            int ancho = 340;
            int izquierda = Panel.Right + 12;
            if (this.ClientSize.Width < izquierda + ancho + 12)
            {
                this.ClientSize = new Size(izquierda + ancho + 12, this.ClientSize.Height);
            }
            if (this.ClientSize.Height < Panel.Bottom + 12)
            {
                this.ClientSize = new Size(this.ClientSize.Width, Panel.Bottom + 12);
            }

            // Botón: se coloca a la izquierda de "Corregir el conflicto", con su mismo tamaño
            botonSaltar = new Button();
            botonSaltar.Text = "Saltar al conflicto";
            botonSaltar.Size = corregirVelBtn.Size;
            botonSaltar.Location = new Point(corregirVelBtn.Left - corregirVelBtn.Width - 40, corregirVelBtn.Top);
            botonSaltar.Click += new EventHandler(botonSaltar_Click);
            this.Controls.Add(botonSaltar);
            TemaVisual.EstilizarBoton(botonSaltar);

            // Dos botones debajo del radar: velocidad de la simulación y captura de pantalla
            this.ClientSize = new Size(this.ClientSize.Width, Panel.Bottom + 12 + 56);

            botonVelocidad = new Button();
            botonVelocidad.Text = "Velocidad: x1";
            botonVelocidad.Size = new Size(240, 44);
            botonVelocidad.Location = new Point(Panel.Left, Panel.Bottom + 10);
            botonVelocidad.Click += new EventHandler(botonVelocidad_Click);
            this.Controls.Add(botonVelocidad);
            TemaVisual.EstilizarBoton(botonVelocidad);

            botonCaptura = new Button();
            botonCaptura.Text = "Captura del radar";
            botonCaptura.Size = new Size(240, 44);
            botonCaptura.Location = new Point(Panel.Left + 260, Panel.Bottom + 10);
            botonCaptura.Click += new EventHandler(botonCaptura_Click);
            this.Controls.Add(botonCaptura);
            TemaVisual.EstilizarBoton(botonCaptura);

            // Botón para silenciar / activar los sonidos (debajo del registro)
            botonSonido = new Button();
            botonSonido.Text = "Sonido: ON";
            botonSonido.Size = new Size(340, 44);
            botonSonido.Location = new Point(Panel.Right + 12, Panel.Bottom + 10);
            botonSonido.Click += new EventHandler(botonSonido_Click);
            this.Controls.Add(botonSonido);
            TemaVisual.EstilizarBoton(botonSonido);

            // Gráfica (arriba a la derecha del radar)
            panelGrafica = new Panel();
            panelGrafica.Location = new Point(izquierda, Panel.Top);
            panelGrafica.Size = new Size(ancho, 200);
            panelGrafica.BackColor = Color.FromArgb(8, 18, 30);
            panelGrafica.Paint += new PaintEventHandler(panelGrafica_Paint);
            this.Controls.Add(panelGrafica);

            // Registro de eventos (debajo de la gráfica)
            listaRegistro = new ListBox();
            listaRegistro.Location = new Point(izquierda, Panel.Top + 210);
            listaRegistro.Size = new Size(ancho, ALTO - 210);
            listaRegistro.BackColor = Color.FromArgb(8, 18, 30);
            listaRegistro.ForeColor = Color.FromArgb(190, 205, 225);
            listaRegistro.Font = new Font("Consolas", 9);
            listaRegistro.BorderStyle = BorderStyle.FixedSingle;
            listaRegistro.IntegralHeight = false;
            this.Controls.Add(listaRegistro);
        }

        // Añade una línea al registro y baja hasta la última
        private void AnadirRegistro(string texto)
        {
            if (listaRegistro == null)
            {
                return;
            }
            listaRegistro.Items.Add("[" + numPasos.ToString("D3") + "] " + texto);
            listaRegistro.TopIndex = listaRegistro.Items.Count - 1;
        }

        // Distancia más pequeña que hay ahora mismo entre dos aviones cualesquiera
        private double DistanciaMinimaActual()
        {
            double minima = 0;
            bool primera = true;

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                for (int j = i + 1; j < listaAviones.GetListSize(); j++)
                {
                    double d = listaAviones.GetFlightPlan(i).Distancia(listaAviones.GetFlightPlan(j));
                    if (primera == true || d < minima)
                    {
                        minima = d;
                        primera = false;
                    }
                }
            }
            return minima;
        }

        // Anota los vuelos que acaban de llegar a su destino
        private void RevisarLlegadas()
        {
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                FlightPlan vuelo = listaAviones.GetFlightPlan(i);
                if (vuelo.HasArrived() == true && llegadosAvisados.Contains(vuelo.GetId()) == false)
                {
                    llegadosAvisados.Add(vuelo.GetId());
                    AnadirRegistro("Vuelo " + vuelo.GetId() + " ha llegado a su destino");
                    TemaVisual.Sonido("llegada");
                }
            }
        }

        // Describe el primer par de aviones en conflicto, por ejemplo "IB123 y VY456 (dist 31.2)"
        private string TextoConflicto()
        {
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                for (int j = i + 1; j < listaAviones.GetListSize(); j++)
                {
                    FlightPlan a = listaAviones.GetFlightPlan(i);
                    FlightPlan b = listaAviones.GetFlightPlan(j);
                    if (a.Conflicto(b, distanciaSeguridad) == true)
                    {
                        return a.GetId() + " y " + b.GetId() + " (dist " + a.Distancia(b).ToString("F1") + ")";
                    }
                }
            }
            return "";
        }

        // Vuelve a empezar el registro y la gráfica (se usa al reiniciar la simulación)
        private void ReiniciarExtras(string motivo)
        {
            historialDistancia.Clear();
            historialDistancia.Add(DistanciaMinimaActual());
            llegadosAvisados.Clear();
            if (listaRegistro != null)
            {
                listaRegistro.Items.Clear();
            }
            AnadirRegistro(motivo);
            if (panelGrafica != null)
            {
                panelGrafica.Invalidate();
            }
        }

        // Dibuja la gráfica: distancia mínima entre aviones en cada paso y la línea de la distancia de seguridad
        private void panelGrafica_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            int ancho = panelGrafica.Width;
            int alto = panelGrafica.Height;
            int margenIzq = 34;
            int margenSup = 26;
            int margenInf = 18;
            int margenDer = 10;
            int areaAncho = ancho - margenIzq - margenDer;
            int areaAlto = alto - margenSup - margenInf;

            SolidBrush texto = new SolidBrush(Color.FromArgb(190, 205, 225));
            g.DrawString("DISTANCIA MÍNIMA ENTRE LOS AVIONES MAS CERCANOS", fuentePequena, texto, 8, 6);

            // Valor máximo del eje vertical
            double maximo = distanciaSeguridad * 1.5;
            for (int k = 0; k < historialDistancia.Count; k++)
            {
                if (historialDistancia[k] > maximo)
                {
                    maximo = historialDistancia[k];
                }
            }
            if (maximo <= 0)
            {
                maximo = 1;
            }

            // Marco de la gráfica
            Pen marco = new Pen(Color.FromArgb(70, 120, 170, 220));
            g.DrawRectangle(marco, margenIzq, margenSup, areaAncho, areaAlto);

            // Zona de peligro (por debajo de la distancia de seguridad)
            float ySeg = margenSup + areaAlto - (float)(distanciaSeguridad / maximo * areaAlto);
            SolidBrush zonaPeligro = new SolidBrush(Color.FromArgb(40, 255, 60, 60));
            g.FillRectangle(zonaPeligro, margenIzq, ySeg, areaAncho, margenSup + areaAlto - ySeg);

            // Línea de la distancia de seguridad
            Pen lineaSeg = new Pen(Color.FromArgb(220, 255, 90, 90), 1f);
            lineaSeg.DashStyle = DashStyle.Dash;
            g.DrawLine(lineaSeg, margenIzq, ySeg, margenIzq + areaAncho, ySeg);
            g.DrawString(distanciaSeguridad.ToString("F0"), fuenteCuadricula, texto, 2, ySeg - 6);
            g.DrawString(maximo.ToString("F0"), fuenteCuadricula, texto, 2, margenSup - 6);
            g.DrawString("0", fuenteCuadricula, texto, 18, margenSup + areaAlto - 6);
            g.DrawString("pasos", fuenteCuadricula, texto, margenIzq + areaAncho - 30, alto - 14);

            // Línea de la distancia: el eje horizontal son los pasos
            if (historialDistancia.Count >= 2)
            {
                int pasosEje = historialDistancia.Count - 1;
                if (pasosEje < 20)
                {
                    pasosEje = 20;
                }

                Pen linea = new Pen(Color.FromArgb(0, 200, 255), 2f);
                for (int k = 1; k < historialDistancia.Count; k++)
                {
                    float x1 = margenIzq + (float)(k - 1) / pasosEje * areaAncho;
                    float x2 = margenIzq + (float)k / pasosEje * areaAncho;
                    float y1 = margenSup + areaAlto - (float)(historialDistancia[k - 1] / maximo * areaAlto);
                    float y2 = margenSup + areaAlto - (float)(historialDistancia[k] / maximo * areaAlto);
                    g.DrawLine(linea, x1, y1, x2, y2);
                }

                // Punto del paso actual
                int ultimo = historialDistancia.Count - 1;
                float xu = margenIzq + (float)ultimo / pasosEje * areaAncho;
                float yu = margenSup + areaAlto - (float)(historialDistancia[ultimo] / maximo * areaAlto);
                SolidBrush punto = new SolidBrush(Color.White);
                g.FillEllipse(punto, xu - 3, yu - 3, 6, 6);
                punto.Dispose();
                linea.Dispose();
            }

            texto.Dispose();
            marco.Dispose();
            zonaPeligro.Dispose();
            lineaSeg.Dispose();
        }

        // Activa o silencia todos los sonidos
        private void botonSonido_Click(object sender, EventArgs e)
        {
            if (TemaVisual.SonidoActivado == true)
            {
                TemaVisual.SonidoActivado = false;
                botonSonido.Text = "Sonido: OFF";
            }
            else
            {
                TemaVisual.SonidoActivado = true;
                botonSonido.Text = "Sonido: ON";
            }
        }

        // Cambia la velocidad del movimiento automático: x1 -> x2 -> x5 -> x1
        private void botonVelocidad_Click(object sender, EventArgs e)
        {
            if (factorVelocidad == 1)
            {
                factorVelocidad = 2;
                intervaloAuto = 50;
            }
            else if (factorVelocidad == 2)
            {
                factorVelocidad = 5;
                intervaloAuto = 20;
            }
            else
            {
                factorVelocidad = 1;
                intervaloAuto = 100;
            }

            botonVelocidad.Text = "Velocidad: x" + factorVelocidad;
            timer1.Interval = intervaloAuto;
        }

        // Guarda el radar tal y como se ve ahora en una imagen PNG
        private void botonCaptura_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Imagen PNG|*.png";
            dialogo.Title = "Guardar captura del radar";
            dialogo.FileName = "radar_paso_" + numPasos + ".png";
            dialogo.ShowDialog();

            if (dialogo.FileName != "")
            {
                try
                {
                    buffer.Save(dialogo.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    AnadirRegistro("Captura guardada");
                    TemaVisual.Sonido("captura");
                    MessageBox.Show("Captura guardada");
                }
                catch (Exception)
                {
                    MessageBox.Show("ERROR: no se ha podido guardar la imagen");
                }
            }
        }

        // PREDICCIÓN: copia los vuelos en su posición actual y simula el futuro paso a paso.
        // Si en algún paso dos copias quedan a menos de la distancia de seguridad, guarda cuántos pasos faltan y dónde será.
        private void CalcularPrediccion()
        {
            prediccionPendiente = false;
            pasosParaConflicto = -1;

            if (alarmaActiva == true || listaAviones.TodosHanLlegado() == true)
            {
                pasosPrediccionAnterior = -1;
                return;
            }

            // Copias de los vuelos (el constructor las deja en la posición actual)
            List<FlightPlan> copias = new List<FlightPlan>();
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                FlightPlan v = listaAviones.GetFlightPlan(i);
                copias.Add(new FlightPlan(v.GetId(),
                    v.GetCurrentPosition().GetX(), v.GetCurrentPosition().GetY(),
                    v.GetFinalPosition().GetX(), v.GetFinalPosition().GetY(), v.GetVelocidad()));
            }

            int paso = 0;
            bool encontrado = false;
            bool todosLlegados = false;

            while (encontrado == false && todosLlegados == false && paso < 3000)
            {
                paso++;
                todosLlegados = true;

                for (int i = 0; i < copias.Count; i++)
                {
                    copias[i].Mover(tiempoCiclo);
                    if (copias[i].HasArrived() == false)
                    {
                        todosLlegados = false;
                    }
                }

                for (int i = 0; i < copias.Count && encontrado == false; i++)
                {
                    for (int j = i + 1; j < copias.Count && encontrado == false; j++)
                    {
                        if (copias[i].Conflicto(copias[j], distanciaSeguridad) == true)
                        {
                            encontrado = true;
                            pasosParaConflicto = paso;
                            xPrediccion = (float)(copias[i].GetCurrentPosition().GetX() + copias[j].GetCurrentPosition().GetX()) / 2f;
                            yPrediccion = (float)(copias[i].GetCurrentPosition().GetY() + copias[j].GetCurrentPosition().GetY()) / 2f;
                            textoPrediccion = copias[i].GetId() + " - " + copias[j].GetId();
                        }
                    }
                }
            }

            // Pitido de aviso cuando el conflicto previsto está a 10 pasos o menos (solo la primera vez)
            if (pasosParaConflicto >= 0 && pasosParaConflicto <= 10 &&
                (pasosPrediccionAnterior < 0 || pasosPrediccionAnterior > 10))
            {
                TemaVisual.Sonido("aviso");
            }
            pasosPrediccionAnterior = pasosParaConflicto;
        }

        // Dibuja el anillo ámbar que pulsa en el punto donde se producirá el conflicto
        private void DibujarPrediccion(Graphics g)
        {
            if (pasosParaConflicto < 0)
            {
                return;
            }

            // El radio crece y se encoge con el contador (efecto de latido)
            float latido = (contadorRadar % 20) / 20f;
            float radio = 14 + latido * 14;
            int alfa = 220 - (int)(latido * 170);

            Pen anillo = new Pen(Color.FromArgb(alfa, 255, 190, 40), 2f);
            g.DrawEllipse(anillo, xPrediccion - radio, yPrediccion - radio, radio * 2, radio * 2);
            Pen fijo = new Pen(Color.FromArgb(230, 255, 190, 40), 1.5f);
            g.DrawEllipse(fijo, xPrediccion - 8, yPrediccion - 8, 16, 16);
            g.DrawLine(fijo, xPrediccion - 12, yPrediccion, xPrediccion + 12, yPrediccion);
            g.DrawLine(fijo, xPrediccion, yPrediccion - 12, xPrediccion, yPrediccion + 12);

            // Texto con la cuenta atrás; se mueve si está cerca de un borde
            string texto = "CONFLICTO EN " + pasosParaConflicto + " PASOS";
            float xt = xPrediccion + 18;
            if (xt > TAMANO - 150)
            {
                xt = xPrediccion - 168;
            }
            float yt = yPrediccion + 16;
            if (yt > TAMANO - 40)
            {
                yt = yPrediccion - 36;
            }
            SolidBrush pincel = new SolidBrush(Color.FromArgb(255, 200, 60));
            g.DrawString(texto, fuenteId, pincel, xt, yt);
            g.DrawString(textoPrediccion, fuentePequena, pincel, xt, yt + 14);

            pincel.Dispose();
            anillo.Dispose();
            fijo.Dispose();
        }

        // Avanza la simulación paso a paso hasta que dos aviones entran en conflicto
        private void botonSaltar_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            AutoMov.Text = "Movimiento Automatico";

            if (alarmaActiva == true)
            {
                MessageBox.Show("Ya estás en un conflicto.");
                return;
            }
            if (listaAviones.HayConflictoFuturo(distanciaSeguridad) == false)
            {
                MessageBox.Show("No hay ningún conflicto futuro al que saltar.");
                return;
            }

            // Máximo de pasos, por seguridad, para no quedarnos en un bucle infinito
            int intentos = 0;
            while (alarmaActiva == false && listaAviones.TodosHanLlegado() == false && intentos < 10000)
            {
                PasoSimulacion(false);
                intentos++;
            }

            if (alarmaActiva == false)
            {
                MessageBox.Show("Los aviones no llegan a estar a menos de la distancia de seguridad en ningún paso.");
            }
            else
            {
                TemaVisual.Sonido("conflicto");
            }
        }

        // ============================================================
        //   DIBUJO DEL RADAR
        // ============================================================

        // Dibuja todo el radar en el buffer y después lo copia al panel
        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            if (buffer == null)
            {
                return;
            }

            Graphics g = Graphics.FromImage(buffer);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            g.Clear(Color.FromArgb(6, 13, 22));

            // Todo el radar se dibuja dentro del cuadrado de 500 x 500 (nada se sale a la barra de abajo)
            g.SetClip(new Rectangle(0, 0, TAMANO, TAMANO));
            DibujarFondo(g);
            DibujarRutas(g);
            DibujarEstelas(g);
            DibujarCirculos(g);
            DibujarConflictos(g);
            DibujarPrediccion(g);
            DibujarAviones(g);
            DibujarMarcoAlarma(g);
            DibujarTarjeta(g);
            g.ResetClip();

            DibujarBarra(g);

            g.Dispose();
            e.Graphics.DrawImage(buffer, 0, 0);
        }

        // Fondo oscuro, cuadrícula, anillos, números de los ejes y barrido del radar
        private void DibujarFondo(Graphics g)
        {
            SolidBrush fondo = new SolidBrush(Color.FromArgb(8, 18, 30));
            g.FillRectangle(fondo, 0, 0, TAMANO, TAMANO);
            fondo.Dispose();

            // Cuadrícula: línea fina cada 50 y más marcada cada 100
            Pen lineaFina = new Pen(Color.FromArgb(22, 120, 170, 220));
            Pen lineaGruesa = new Pen(Color.FromArgb(55, 120, 170, 220));
            SolidBrush textoEjes = new SolidBrush(Color.FromArgb(120, 140, 170, 200));

            for (int v = 0; v <= TAMANO; v = v + 50)
            {
                if (v % 100 == 0)
                {
                    g.DrawLine(lineaGruesa, v, 0, v, TAMANO);
                    g.DrawLine(lineaGruesa, 0, v, TAMANO, v);

                    // Números de los ejes
                    g.DrawString(v.ToString(), fuenteCuadricula, textoEjes, v + 2, 2);
                    if (v > 0)
                    {
                        g.DrawString(v.ToString(), fuenteCuadricula, textoEjes, 2, v + 2);
                    }
                }
                else
                {
                    g.DrawLine(lineaFina, v, 0, v, TAMANO);
                    g.DrawLine(lineaFina, 0, v, TAMANO, v);
                }
            }

            // Anillos concéntricos del radar (centro en 250, 250)
            Pen anillo = new Pen(Color.FromArgb(45, 60, 220, 140));
            for (int radio = 100; radio <= 300; radio = radio + 100)
            {
                g.DrawEllipse(anillo, 250 - radio, 250 - radio, radio * 2, radio * 2);
            }

            // Barrido: una cuña que se va apagando detrás de la línea
            for (int k = 0; k < 8; k++)
            {
                SolidBrush cuna = new SolidBrush(Color.FromArgb(34 - k * 4, 60, 220, 140));
                g.FillPie(cuna, 250 - 360, 250 - 360, 720, 720, anguloBarrido - 5 * (k + 1), 5);
                cuna.Dispose();
            }
            double radianes = anguloBarrido * Math.PI / 180.0;
            Pen lineaBarrido = new Pen(Color.FromArgb(110, 60, 220, 140), 1.5f);
            g.DrawLine(lineaBarrido, 250, 250,
                250 + (float)(360 * Math.Cos(radianes)), 250 + (float)(360 * Math.Sin(radianes)));

            lineaFina.Dispose();
            lineaGruesa.Dispose();
            textoEjes.Dispose();
            anillo.Dispose();
            lineaBarrido.Dispose();
        }

        // Dibuja la ruta de cada vuelo: lo recorrido (tenue), lo que falta (a trazos) y el destino
        private void DibujarRutas(Graphics g)
        {
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                FlightPlan vuelo = listaAviones.GetFlightPlan(i);
                Color color = ColorDeVuelo(vuelo);

                float x0 = (float)vuelo.GetInitialPosition().GetX();
                float y0 = (float)vuelo.GetInitialPosition().GetY();
                float xc = (float)vuelo.GetCurrentPosition().GetX();
                float yc = (float)vuelo.GetCurrentPosition().GetY();
                float xf = (float)vuelo.GetFinalPosition().GetX();
                float yf = (float)vuelo.GetFinalPosition().GetY();

                Pen recorrido = new Pen(Color.FromArgb(70, color), 1f);
                g.DrawLine(recorrido, x0, y0, xc, yc);

                Pen pendiente = new Pen(Color.FromArgb(160, color), 1.5f);
                pendiente.DashStyle = DashStyle.Dash;
                g.DrawLine(pendiente, xc, yc, xf, yf);

                // Destino: círculo con una cruz y el identificador
                Pen destino = new Pen(color, 1.5f);
                g.DrawEllipse(destino, xf - 6, yf - 6, 12, 12);
                g.DrawLine(destino, xf - 10, yf, xf + 10, yf);
                g.DrawLine(destino, xf, yf - 10, xf, yf + 10);

                SolidBrush pincel = new SolidBrush(color);
                // La etiqueta del destino se mueve si está cerca del borde, para que no se corte
                float etiquetaX = xf + 8;
                float etiquetaY = yf + 6;
                if (xf > TAMANO - 40)
                {
                    etiquetaX = xf - 24;
                }
                if (yf > TAMANO - 26)
                {
                    etiquetaY = yf - 22;
                }
                g.DrawString(vuelo.GetId(), fuentePequena, pincel, etiquetaX, etiquetaY);

                // Origen: un punto
                g.FillEllipse(pincel, x0 - 2.5f, y0 - 2.5f, 5, 5);

                recorrido.Dispose();
                pendiente.Dispose();
                destino.Dispose();
                pincel.Dispose();
            }
        }

        // Estela: puntos que se van apagando con las últimas posiciones de cada avión
        private void DibujarEstelas(Graphics g)
        {
            int paso = 0;

            // El Stack se recorre empezando por la posición más reciente
            foreach (List<Position> posiciones in historialposiciones)
            {
                if (paso >= 25)
                {
                    break;
                }

                int alfa = 150 - paso * 6;

                for (int i = 0; i < posiciones.Count && i < listaAviones.GetListSize(); i++)
                {
                    Color color = ColorDeVuelo(listaAviones.GetFlightPlan(i));
                    SolidBrush pincel = new SolidBrush(Color.FromArgb(alfa, color));
                    float x = (float)posiciones[i].GetX();
                    float y = (float)posiciones[i].GetY();
                    g.FillEllipse(pincel, x - 2f, y - 2f, 4, 4);
                    pincel.Dispose();
                }

                paso++;
            }
        }

        // Círculo de seguridad de cada avión: verde si todo va bien, rojo si está en conflicto
        private void DibujarCirculos(Graphics g)
        {
            float radio = distanciaSeguridad / 2f;

            if (radio <= 0)
            {
                return;
            }

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                float x = (float)listaAviones.GetFlightPlan(i).GetCurrentPosition().GetX();
                float y = (float)listaAviones.GetFlightPlan(i).GetCurrentPosition().GetY();

                SolidBrush relleno;
                Pen borde;

                if (listaAviones.VueloEnConflicto(i, distanciaSeguridad) == true)
                {
                    relleno = new SolidBrush(Color.FromArgb(70, 255, 50, 50));
                    borde = new Pen(Color.FromArgb(235, 255, 70, 70), 2f);
                }
                else
                {
                    relleno = new SolidBrush(Color.FromArgb(22, 60, 220, 140));
                    borde = new Pen(Color.FromArgb(120, 60, 220, 140), 1f);
                }

                g.FillEllipse(relleno, x - radio, y - radio, radio * 2, radio * 2);
                g.DrawEllipse(borde, x - radio, y - radio, radio * 2, radio * 2);

                relleno.Dispose();
                borde.Dispose();
            }
        }

        // Marca de conflicto: línea discontinua entre los dos aviones, una cruz en el punto medio y la distancia
        private void DibujarConflictos(Graphics g)
        {
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                for (int j = i + 1; j < listaAviones.GetListSize(); j++)
                {
                    FlightPlan a = listaAviones.GetFlightPlan(i);
                    FlightPlan b = listaAviones.GetFlightPlan(j);

                    if (a.Conflicto(b, distanciaSeguridad) == true)
                    {
                        float xa = (float)a.GetCurrentPosition().GetX();
                        float ya = (float)a.GetCurrentPosition().GetY();
                        float xb = (float)b.GetCurrentPosition().GetX();
                        float yb = (float)b.GetCurrentPosition().GetY();
                        float xm = (xa + xb) / 2f;
                        float ym = (ya + yb) / 2f;

                        Pen linea = new Pen(Color.FromArgb(230, 255, 70, 70), 1.5f);
                        linea.DashStyle = DashStyle.Dash;
                        g.DrawLine(linea, xa, ya, xb, yb);

                        Pen cruz = new Pen(Color.FromArgb(255, 255, 255, 255), 2.5f);
                        g.DrawLine(cruz, xm - 7, ym - 7, xm + 7, ym + 7);
                        g.DrawLine(cruz, xm - 7, ym + 7, xm + 7, ym - 7);

                        // Texto con la distancia; se pone a la derecha de la cruz, o a la izquierda si no cabe
                        string texto = a.Distancia(b).ToString("F1");
                        float xt = xm + 10;
                        if (xt > TAMANO - 50)
                        {
                            xt = xm - 50;
                        }
                        float yt = ym - 18;
                        if (yt < 2)
                        {
                            yt = ym + 6;
                        }
                        SolidBrush pincel = new SolidBrush(Color.FromArgb(255, 120, 120));
                        g.DrawString(texto, fuenteId, pincel, xt, yt);

                        pincel.Dispose();
                        linea.Dispose();
                        cruz.Dispose();
                    }
                }
            }
        }

        // Dibuja cada avión como una silueta girada hacia su destino, con su etiqueta
        private void DibujarAviones(Graphics g)
        {
            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                FlightPlan vuelo = listaAviones.GetFlightPlan(i);
                Color color = ColorDeVuelo(vuelo);
                bool llegado = vuelo.HasArrived();

                float px = (float)vuelo.GetCurrentPosition().GetX();
                float py = (float)vuelo.GetCurrentPosition().GetY();

                // Ángulo de la trayectoria (del origen al destino)
                double dx = vuelo.GetFinalPosition().GetX() - vuelo.GetInitialPosition().GetX();
                double dy = vuelo.GetFinalPosition().GetY() - vuelo.GetInitialPosition().GetY();
                double angulo = Math.Atan2(dy, dx);

                // Si ha llegado, el avión se apaga (gris) y no tiene brillo
                bool brillo = true;
                if (llegado == true)
                {
                    color = Color.FromArgb(140, 150, 165);
                    brillo = false;
                }

                TemaVisual.DibujarAvion(g, px, py, angulo, color, 1f, brillo);

                // Etiqueta: identificador y velocidad (o "LLEGADO")
                SolidBrush texto = new SolidBrush(Color.White);
                SolidBrush textoSuave = new SolidBrush(Color.FromArgb(200, color));
                // La etiqueta va a la derecha del avión, o a la izquierda / debajo si está cerca del borde
                float etiquetaX = px + 14;
                float etiquetaY = py - 22;
                if (px > TAMANO - 70)
                {
                    etiquetaX = px - 62;
                }
                if (py < 30)
                {
                    etiquetaY = py + 8;
                }

                g.DrawString(vuelo.GetId(), fuenteId, texto, etiquetaX, etiquetaY);
                if (llegado == true)
                {
                    g.DrawString("LLEGADO", fuentePequena, textoSuave, etiquetaX, etiquetaY + 13);
                }
                else
                {
                    g.DrawString("v " + vuelo.GetVelocidad().ToString("F0"), fuentePequena, textoSuave, etiquetaX, etiquetaY + 13);
                }

                texto.Dispose();
                textoSuave.Dispose();
            }
        }

        // Marco rojo parpadeante alrededor del radar cuando hay conflicto
        private void DibujarMarcoAlarma(Graphics g)
        {
            if (alarmaActiva == true && parpadeo == true)
            {
                Pen marco = new Pen(Color.FromArgb(220, 255, 50, 50), 4f);
                g.DrawRectangle(marco, 2, 2, TAMANO - 5, TAMANO - 5);
                marco.Dispose();
            }
        }

        // Barra de información debajo del radar: leyenda de compañías, parámetros y estado
        private void DibujarBarra(Graphics g)
        {
            SolidBrush texto = new SolidBrush(Color.FromArgb(190, 205, 225));

            // Línea de separación con el radar
            Pen separacion = new Pen(Color.FromArgb(120, 60, 120, 190), 1f);
            g.DrawLine(separacion, 0, TAMANO, TAMANO, TAMANO);
            separacion.Dispose();

            // Fila 1: leyenda de compañías (cuadro de color + nombre)
            float x = 8;
            for (int k = 0; k < companias.Count; k++)
            {
                SolidBrush cuadro = new SolidBrush(coloresCompania[k % coloresCompania.Length]);
                g.FillRectangle(cuadro, x, TAMANO + 10, 10, 10);
                g.DrawString(companias[k], fuentePequena, texto, x + 14, TAMANO + 7);
                x = x + 14 + g.MeasureString(companias[k], fuentePequena).Width + 14;
                cuadro.Dispose();
            }

            // Fila 2 a la izquierda: parámetros y pasos
            g.DrawString("CICLO " + tiempoCiclo + "  ·  D.SEG " + distanciaSeguridad + "  ·  PASOS " + numPasos,
                fuentePequena, texto, 8, TAMANO + 23);

            // Fila 2 a la derecha: estado de la simulación
            StringFormat derecha = new StringFormat();
            derecha.Alignment = StringAlignment.Far;
            RectangleF zonaEstado = new RectangleF(0, TAMANO + 21, TAMANO - 8, 16);

            if (alarmaActiva == true)
            {
                Color colorAlerta = Color.FromArgb(255, 80, 80);
                if (parpadeo == false)
                {
                    colorAlerta = Color.FromArgb(150, 60, 60);
                }
                SolidBrush rojo = new SolidBrush(colorAlerta);
                g.DrawString("¡CONFLICTO!", fuenteId, rojo, zonaEstado, derecha);
                rojo.Dispose();
            }
            else if (listaAviones.TodosHanLlegado() == true)
            {
                SolidBrush verde = new SolidBrush(Color.FromArgb(60, 220, 140));
                g.DrawString("SIMULACIÓN COMPLETADA", fuenteId, verde, zonaEstado, derecha);
                verde.Dispose();
            }
            else if (pasosParaConflicto >= 0)
            {
                SolidBrush ambar = new SolidBrush(Color.FromArgb(255, 190, 40));
                g.DrawString("CONFLICTO EN " + pasosParaConflicto + " PASOS", fuenteId, ambar, zonaEstado, derecha);
                ambar.Dispose();
            }
            else
            {
                SolidBrush verde = new SolidBrush(Color.FromArgb(60, 220, 140));
                g.DrawString("SIN CONFLICTOS", fuenteId, verde, zonaEstado, derecha);
                verde.Dispose();
            }

            texto.Dispose();
            derecha.Dispose();
        }

        // Tarjeta con los datos del avión sobre el que está el ratón
        private void DibujarTarjeta(Graphics g)
        {
            if (avionBajoCursor < 0 || avionBajoCursor >= listaAviones.GetListSize())
            {
                return;
            }

            FlightPlan vuelo = listaAviones.GetFlightPlan(avionBajoCursor);
            Color color = ColorDeVuelo(vuelo);

            string[] lineas = new string[]
            {
                vuelo.GetId() + "  ·  " + vuelo.GetCompany(),
                "Velocidad: " + vuelo.GetVelocidad().ToString("F1"),
                "Posición: (" + vuelo.GetCurrentPosition().GetX().ToString("F0") + ", " + vuelo.GetCurrentPosition().GetY().ToString("F0") + ")",
                "Destino: (" + vuelo.GetFinalPosition().GetX().ToString("F0") + ", " + vuelo.GetFinalPosition().GetY().ToString("F0") + ")"
            };

            float ancho = 170;
            float alto = 62;
            float x = (float)vuelo.GetCurrentPosition().GetX() + 20;
            float y = (float)vuelo.GetCurrentPosition().GetY() - 30;

            // Que la tarjeta no se salga del radar
            if (x + ancho > TAMANO)
            {
                x = (float)vuelo.GetCurrentPosition().GetX() - 20 - ancho;
            }
            if (y < 4)
            {
                y = 4;
            }
            if (y + alto > TAMANO)
            {
                y = TAMANO - alto - 4;
            }

            SolidBrush fondo = new SolidBrush(Color.FromArgb(225, 12, 25, 42));
            Pen borde = new Pen(color, 1.5f);
            g.FillRectangle(fondo, x, y, ancho, alto);
            g.DrawRectangle(borde, x, y, ancho, alto);

            SolidBrush texto = new SolidBrush(Color.White);
            for (int k = 0; k < lineas.Length; k++)
            {
                if (k == 0)
                {
                    g.DrawString(lineas[k], fuenteId, texto, x + 6, y + 4);
                }
                else
                {
                    g.DrawString(lineas[k], fuentePequena, texto, x + 6, y + 4 + 14 * k + 2);
                }
            }

            fondo.Dispose();
            borde.Dispose();
            texto.Dispose();
        }

        // Devuelve el color del vuelo según su compañía
        private Color ColorDeVuelo(FlightPlan vuelo)
        {
            int posicion = companias.IndexOf(vuelo.GetCompany());

            if (posicion < 0)
            {
                posicion = 0;
            }

            return coloresCompania[posicion % coloresCompania.Length];
        }

        // ============================================================
        //   RATÓN SOBRE EL RADAR
        // ============================================================

        // Devuelve la posición en la lista del avión que está cerca del punto (x, y), o -1 si no hay ninguno
        private int AvionEnPunto(int x, int y)
        {
            int encontrado = -1;
            double mejor = 16; // distancia máxima (en píxeles) para considerar que se está sobre el avión

            for (int i = 0; i < listaAviones.GetListSize(); i++)
            {
                Position p = listaAviones.GetFlightPlan(i).GetCurrentPosition();
                double dx = p.GetX() - x;
                double dy = p.GetY() - y;
                double distancia = Math.Sqrt(dx * dx + dy * dy);

                if (distancia < mejor)
                {
                    mejor = distancia;
                    encontrado = i;
                }
            }

            return encontrado;
        }

        // Al mover el ratón: se marca el avión de debajo y el cursor pasa a ser una mano
        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            avionBajoCursor = AvionEnPunto(e.X, e.Y);

            if (avionBajoCursor >= 0)
            {
                Panel.Cursor = Cursors.Hand;
            }
            else
            {
                Panel.Cursor = Cursors.Default;
            }
        }

        private void Panel_MouseLeave(object sender, EventArgs e)
        {
            avionBajoCursor = -1;
        }

        // Al hacer clic en un avión, se abre un formulario con la información del vuelo
        private void Panel_MouseClick(object sender, MouseEventArgs e)
        {
            int i = AvionEnPunto(e.X, e.Y);

            if (i >= 0)
            {
                InfoAvion form = new InfoAvion(listaAviones.GetFlightPlan(i));
                form.ShowDialog();
            }
        }

        // ============================================================
        //   ALARMA
        // ============================================================

        // Comprueba si hay conflicto y actualiza la alarma.
        // Parámetro: sonido = true si debe sonar un aviso cuando aparece un conflicto nuevo.
        private void ActualizarAlarma(bool sonido)
        {
            bool conflicto = listaAviones.HayConflicto(distanciaSeguridad);
            prediccionPendiente = true;     // la predicción hay que volver a calcularla

            if (conflicto == true && alarmaActiva == false)
            {
                if (sonido == true)
                {
                    TemaVisual.Sonido("conflicto");
                }
                AnadirRegistro("¡CONFLICTO! " + TextoConflicto());
            }
            if (conflicto == false && alarmaActiva == true)
            {
                AnadirRegistro("Conflicto terminado");
            }

            alarmaActiva = conflicto;
            labelAlarma.Visible = conflicto;

            if (conflicto == true)
            {
                labelAlarma.Text = "¡ALERTA! Vuelos En Conflicto";
            }
            else
            {
                labelAlarma.BackColor = Color.FromArgb(11, 20, 33);
            }
        }

        // ============================================================
        //   BOTONES
        // ============================================================

        // Mueve los aviones un paso y comprueba si hay conflicto (si lo hay, salta la alarma)
        private void Mover_Click(object sender, EventArgs e)
        {
            // Si todos han llegado no hay nada que mover: se para el movimiento automático
            if (listaAviones.TodosHanLlegado() == true)
            {
                timer1.Stop();
                AutoMov.Text = "Movimiento Automatico";
                return;
            }

            PasoSimulacion(true);

            // Cuando el último avión llega, se para el movimiento automático
            if (listaAviones.TodosHanLlegado() == true)
            {
                timer1.Stop();
                AutoMov.Text = "Movimiento Automatico";
            }
        }

        // Un paso de simulación: guarda el historial, mueve, actualiza alarma, gráfica y registro
        private void PasoSimulacion(bool sonido)
        {
            historialposiciones.Push(listaAviones.GuardarPosiciones());
            listaAviones.Mover(tiempoCiclo);
            numPasos++;

            historialDistancia.Add(DistanciaMinimaActual());
            panelGrafica.Invalidate();

            ActualizarAlarma(sonido);
            RevisarLlegadas();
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
                timer1.Interval = intervaloAuto;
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
                            encontrado = true;
                        }
                    }
                    if (encontrado == true)
                    {
                        // Al cambiar una velocidad se reinicia la simulación desde el principio
                        timer1.Stop();
                        AutoMov.Text = "Movimiento Automatico";
                        listaAviones.RestartList();
                        historialposiciones.Clear();
                        numPasos = 0;
                        alarmaActiva = false;
                        ReiniciarExtras("Velocidad de " + id + " cambiada a " + nuevaVel + ". Simulación reiniciada");
                        ActualizarAlarma(false);
                        MessageBox.Show("Velocidad del vuelo cambiada");
                    }
                    else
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

        private void deshacerBtn_Click(object sender, EventArgs e)
        {
            // Deshacemos el último movimiento de los aviones, si no hay movimientos para deshacer, mostramos un mensaje de error
            timer1.Stop();
            AutoMov.Text = "Movimiento Automatico";

            if (listaAviones.DeshacerPaso() == true)
            {
                // Quitamos también la última posición guardada para la estela
                if (historialposiciones.Count > 0)
                {
                    historialposiciones.Pop();
                }
                numPasos--;

                // Quitamos también el último punto de la gráfica
                if (historialDistancia.Count > 1)
                {
                    historialDistancia.RemoveAt(historialDistancia.Count - 1);
                }
                panelGrafica.Invalidate();
                AnadirRegistro("Paso deshecho");

                // volvemos a comprobar si hay conflicto despues de deshacer el paso
                ActualizarAlarma(false);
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

        // Resuelve el conflicto futuro cambiando velocidades y reinicia la simulación con las nuevas velocidades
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
            bool sigueHabiendoConflicto = listaAviones.ResolverConflictosLista(distanciaSeguridad);

            if (sigueHabiendoConflicto == true)
            {
                TemaVisual.Sonido("error");
                MessageBox.Show("No se ha podido resolver el conflicto cambiando la velocidad.");
                return;
            }

            // Aplicamos las nuevas velocidades desde las posiciones iniciales
            listaAviones.RestartList();
            historialposiciones.Clear();
            numPasos = 0;
            alarmaActiva = false;
            ReiniciarExtras("Conflicto resuelto cambiando velocidades. Simulación reiniciada");
            ActualizarAlarma(false);

            TemaVisual.Sonido("resuelto");
            MessageBox.Show("Conflicto resuelto. La simulación se ha reiniciado.");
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
            numPasos = 0;

            alarmaActiva = false;
            ReiniciarExtras("Simulación reiniciada");
            ActualizarAlarma(false);

            MessageBox.Show("Todos los vuelos han vuelto a su posición inicial.");
        }
    }
}
