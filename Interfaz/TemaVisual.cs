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
    // Tema visual "radar de control aéreo" para TODOS los formularios de la aplicación.
    // Uso: al final del constructor de cada formulario se llama TemaVisual.Aplicar(this);
    public class TemaVisual
    {
        // ============================================================
        //   SONIDOS (se generan con código, no hacen falta ficheros de audio)
        // ============================================================

        public static bool SonidoActivado = true;      // false = todo en silencio
        static Dictionary<string, SoundPlayer> sonidos = new Dictionary<string, SoundPlayer>();

        // Reproduce un sonido: "clic", "conflicto", "aviso", "resuelto", "llegada", "captura", "ok" o "error"
        public static void Sonido(string nombre)
        {
            if (SonidoActivado == false)
            {
                return;
            }

            try
            {
                // La primera vez que se pide un sonido se crea y se guarda para las siguientes
                if (sonidos.ContainsKey(nombre) == false)
                {
                    byte[] datos = CrearWav(nombre);
                    if (datos == null)
                    {
                        return;
                    }
                    sonidos.Add(nombre, new SoundPlayer(new MemoryStream(datos)));
                }
                sonidos[nombre].Play();     // Play() suena en segundo plano, no bloquea el programa
            }
            catch (Exception)
            {
                // Si el ordenador no tiene sonido, el programa sigue funcionando igual
            }
        }

        // Se ejecuta al pulsar cualquier botón con el tema aplicado
        private static void SonidoBoton(object sender, MouseEventArgs e)
        {
            Sonido("clic");
        }

        // Cada sonido es una lista de notas: frecuencia (Hz) y duración (ms).
        // Frecuencia 0 = silencio, frecuencia -1 = ruido (sirve para el "click" de la cámara).
        private static byte[] CrearWav(string nombre)
        {
            double[] frecuencias;
            int[] duraciones;
            double volumen = 0.5;

            if (nombre == "clic")
            {
                frecuencias = new double[] { 900 };
                duraciones = new int[] { 35 };
                volumen = 0.3;
            }
            else if (nombre == "conflicto")
            {
                // Sirena: alterna dos notas
                frecuencias = new double[] { 880, 660, 880, 660, 880, 660 };
                duraciones = new int[] { 140, 140, 140, 140, 140, 140 };
                volumen = 0.6;
            }
            else if (nombre == "aviso")
            {
                // Dos pitidos cortos
                frecuencias = new double[] { 1100, 0, 1100 };
                duraciones = new int[] { 70, 60, 70 };
                volumen = 0.4;
            }
            else if (nombre == "resuelto")
            {
                // Acorde ascendente
                frecuencias = new double[] { 523, 659, 784, 1047 };
                duraciones = new int[] { 100, 100, 100, 220 };
                volumen = 0.5;
            }
            else if (nombre == "llegada")
            {
                frecuencias = new double[] { 1047, 1319 };
                duraciones = new int[] { 110, 200 };
                volumen = 0.4;
            }
            else if (nombre == "captura")
            {
                frecuencias = new double[] { -1, 0, 1500 };
                duraciones = new int[] { 70, 40, 50 };
                volumen = 0.4;
            }
            else if (nombre == "ok")
            {
                frecuencias = new double[] { 660, 880 };
                duraciones = new int[] { 90, 160 };
                volumen = 0.4;
            }
            else if (nombre == "error")
            {
                frecuencias = new double[] { 180, 130 };
                duraciones = new int[] { 150, 220 };
                volumen = 0.5;
            }
            else
            {
                return null;
            }

            int frecuenciaMuestreo = 22050;
            MemoryStream memoria = new MemoryStream();
            BinaryWriter escritor = new BinaryWriter(memoria);
            Random azar = new Random(1);

            // Primero se calcula cuántas muestras tiene en total
            int total = 0;
            for (int n = 0; n < duraciones.Length; n++)
            {
                total = total + frecuenciaMuestreo * duraciones[n] / 1000;
            }

            // Cabecera del fichero WAV (formato estándar: 16 bits, mono)
            escritor.Write(new char[] { 'R', 'I', 'F', 'F' });
            escritor.Write(36 + total * 2);
            escritor.Write(new char[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            escritor.Write(16);
            escritor.Write((short)1);
            escritor.Write((short)1);
            escritor.Write(frecuenciaMuestreo);
            escritor.Write(frecuenciaMuestreo * 2);
            escritor.Write((short)2);
            escritor.Write((short)16);
            escritor.Write(new char[] { 'd', 'a', 't', 'a' });
            escritor.Write(total * 2);

            // Muestras: onda senoidal con subida y bajada suaves para que no haga "clic" al empezar y acabar
            for (int n = 0; n < frecuencias.Length; n++)
            {
                int muestras = frecuenciaMuestreo * duraciones[n] / 1000;
                for (int k = 0; k < muestras; k++)
                {
                    double envolvente = 1;
                    int borde = muestras / 6;
                    if (borde > 0 && k < borde)
                    {
                        envolvente = (double)k / borde;
                    }
                    if (borde > 0 && k > muestras - borde)
                    {
                        envolvente = (double)(muestras - k) / borde;
                    }

                    double valor = 0;
                    if (frecuencias[n] > 0)
                    {
                        valor = Math.Sin(2 * Math.PI * frecuencias[n] * k / frecuenciaMuestreo);
                    }
                    else if (frecuencias[n] < 0)
                    {
                        valor = azar.NextDouble() * 2 - 1;
                    }

                    escritor.Write((short)(valor * envolvente * volumen * 32000));
                }
            }

            escritor.Flush();
            return memoria.ToArray();
        }

        // ---------- Paleta de colores (se usa en toda la aplicación) ----------
        public static Color ColorFondo = Color.FromArgb(8, 18, 32);
        public static Color ColorPanel = Color.FromArgb(18, 34, 56);
        public static Color ColorBorde = Color.FromArgb(45, 100, 160);
        public static Color ColorTexto = Color.FromArgb(215, 225, 240);
        public static Color ColorTextoSuave = Color.FromArgb(150, 170, 195);
        public static Color ColorAcento = Color.FromArgb(0, 190, 255);
        public static Color ColorVerde = Color.FromArgb(60, 220, 140);
        public static Color ColorRojo = Color.FromArgb(255, 80, 80);

        // Forma del avión (mirando hacia la derecha). Solo se da la mitad y luego se espeja.
        static float[] formaX = new float[] { 13f, 4f, -4f, -6f, -3.5f, -9f, -11f, -12.5f };
        static float[] formaY = new float[] { 0f, 2.5f, 11f, 11f, 3f, 2f, 5.5f, 5.5f };

        // ============================================================
        //   APLICAR EL TEMA A UN FORMULARIO
        // ============================================================

        // Pone los colores del tema a un formulario y a todos sus controles, y le dibuja el fondo radar.
        // Parámetro: formulario = el formulario al que se aplica el tema.
        public static void Aplicar(Form formulario)
        {
            formulario.BackColor = ColorFondo;
            formulario.ForeColor = ColorTexto;
            formulario.Font = new Font("Segoe UI", 10);
            formulario.StartPosition = FormStartPosition.CenterScreen;

            // El fondo (degradado, cuadrícula y anillos) se dibuja cada vez que el formulario se pinta
            formulario.Paint += new PaintEventHandler(PintarFondo);
            formulario.Resize += new EventHandler(RedibujarFondo);

            AplicarAControles(formulario.Controls);
        }

        // Recorre todos los controles (y los controles que hay dentro de otros) y les aplica su estilo
        private static void AplicarAControles(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is Button)
                {
                    EstilizarBoton((Button)control);
                }
                else if (control is TextBox)
                {
                    TextBox caja = (TextBox)control;

                    caja.BackColor = Color.FromArgb(14, 28, 48);
                    caja.ForeColor = Color.White;
                    caja.BorderStyle = BorderStyle.FixedSingle;
                    caja.Font = new Font("Segoe UI", caja.Font.Size, caja.Font.Style);
                }
                else if (control is Label)
                {
                    control.BackColor = Color.Transparent;
                    control.ForeColor = ColorTexto;
                    control.Font = new Font("Segoe UI", control.Font.Size, control.Font.Style);
                }
                else if (control is DataGridView)
                {
                    EstilizarTabla((DataGridView)control);
                }
                else if (control is MenuStrip)
                {
                    EstilizarMenu((MenuStrip)control);
                }
                else if (control is StatusStrip)
                {
                    control.BackColor = Color.FromArgb(6, 14, 26);
                    control.ForeColor = ColorTexto;
                }

                if (control.HasChildren)
                {
                    AplicarAControles(control.Controls);
                }
            }
        }

        // ============================================================
        //   ESTILOS DE CADA TIPO DE CONTROL
        // ============================================================

        // Botón plano con borde. Los botones de acción principal son azules y los de cerrar/cancelar rojizos.
        public static void EstilizarBoton(Button boton)
        {
            Color fondo = Color.FromArgb(20, 44, 74);
            Color borde = ColorBorde;
            Color encima = Color.FromArgb(32, 78, 125);

            // Botones de acción principal
            if (boton.Text == "Entrar" || boton.Text == "Registrar" || boton.Text == "Insertar datos" ||
                boton.Text == "Cargar" || boton.Text == "Mover Vuelos" || boton.Text == "Insertar" || boton.Text == "Cargar fichero con Flight Plans")
            {
                fondo = Color.FromArgb(0, 110, 190);
                borde = ColorAcento;
                encima = Color.FromArgb(0, 140, 225);
            }
            // Botones para salir
            else if (boton.Text == "Cerrar" || boton.Text == "Cancelar" || boton.Text == "Eliminar")
            {
                fondo = Color.FromArgb(70, 28, 40);
                borde = Color.FromArgb(170, 70, 85);
                encima = Color.FromArgb(110, 40, 55);
            }

            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 1;
            boton.FlatAppearance.BorderColor = borde;
            boton.FlatAppearance.MouseOverBackColor = encima;
            boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(10, 25, 45);
            boton.BackColor = fondo;
            boton.ForeColor = Color.White;
            boton.Font = new Font("Segoe UI", boton.Font.Size, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;

            // Sonido al pulsar (se quita antes por si el botón ya lo tenía, para que no suene dos veces)
            boton.MouseDown -= SonidoBoton;
            boton.MouseDown += SonidoBoton;
        }

        // Tabla oscura con cabecera azul, filas alternadas y sin fila vacía para añadir
        public static void EstilizarTabla(DataGridView tabla)
        {
            tabla.BackgroundColor = Color.FromArgb(10, 22, 38);
            tabla.BorderStyle = BorderStyle.None;
            tabla.GridColor = Color.FromArgb(35, 65, 100);
            tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabla.EnableHeadersVisualStyles = false;
            tabla.RowHeadersVisible = false;
            tabla.AllowUserToAddRows = false;
            tabla.ReadOnly = true;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 80, 140);
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 80, 140);
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = 34;

            tabla.DefaultCellStyle.BackColor = Color.FromArgb(14, 28, 48);
            tabla.DefaultCellStyle.ForeColor = ColorTexto;
            tabla.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 190);
            tabla.DefaultCellStyle.SelectionForeColor = Color.White;
            tabla.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 38, 62);
            tabla.RowTemplate.Height = 30;
        }

        // Menú oscuro con el elemento seleccionado en azul
        public static void EstilizarMenu(MenuStrip menu)
        {
            menu.Renderer = new ToolStripProfessionalRenderer(new ColoresMenuOscuro());
            menu.BackColor = Color.FromArgb(6, 14, 26);
            menu.ForeColor = Color.White;
            menu.Font = new Font("Segoe UI", 10);

            PonerColoresMenu(menu.Items);
        }

        // Pone los colores a todos los elementos del menú y de sus submenús
        private static void PonerColoresMenu(ToolStripItemCollection elementos)
        {
            foreach (ToolStripItem elemento in elementos)
            {
                elemento.ForeColor = Color.White;
                elemento.BackColor = Color.FromArgb(12, 24, 42);

                if (elemento is ToolStripMenuItem)
                {
                    ToolStripMenuItem opcion = (ToolStripMenuItem)elemento;
                    PonerColoresMenu(opcion.DropDownItems);
                }
            }
        }

        // ============================================================
        //   FONDO RADAR DE LOS FORMULARIOS
        // ============================================================

        private static void RedibujarFondo(object sender, EventArgs e)
        {
            ((Form)sender).Invalidate();
        }

        // Dibuja el fondo: degradado azul oscuro, cuadrícula, anillos de radar en la esquina y una línea de color arriba
        private static void PintarFondo(object sender, PaintEventArgs e)
        {
            Form formulario = (Form)sender;
            Rectangle zona = formulario.ClientRectangle;

            if (zona.Width <= 0 || zona.Height <= 0)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            LinearGradientBrush degradado = new LinearGradientBrush(zona, Color.FromArgb(6, 14, 26), Color.FromArgb(14, 30, 54), 90f);
            g.FillRectangle(degradado, zona);
            degradado.Dispose();

            // Cuadrícula muy suave
            Pen cuadricula = new Pen(Color.FromArgb(14, 120, 170, 220));
            for (int x = 0; x < zona.Width; x = x + 50)
            {
                g.DrawLine(cuadricula, x, 0, x, zona.Height);
            }
            for (int y = 0; y < zona.Height; y = y + 50)
            {
                g.DrawLine(cuadricula, 0, y, zona.Width, y);
            }
            cuadricula.Dispose();

            // Anillos de radar centrados en la esquina inferior derecha
            Pen anillo = new Pen(Color.FromArgb(28, 60, 220, 140));
            for (int radio = 120; radio <= 840; radio = radio + 120)
            {
                g.DrawEllipse(anillo, zona.Width - radio, zona.Height - radio, radio * 2, radio * 2);
            }
            anillo.Dispose();

            // Línea de color en la parte de arriba
            LinearGradientBrush linea = new LinearGradientBrush(new Rectangle(0, 0, zona.Width, 3), ColorAcento, Color.FromArgb(0, ColorAcento), 0f);
            g.FillRectangle(linea, 0, 0, zona.Width, 3);
            linea.Dispose();
        }

        // ============================================================
        //   AVIÓN (se usa en la simulación, en la pantalla principal y en las cabeceras)
        // ============================================================

        // Dibuja la silueta de un avión.
        // Parámetros: g = donde dibujar, x e y = centro del avión, angulo = dirección en radianes (0 = hacia la derecha),
        // color = color del avión, escala = tamaño (1 = 26 píxeles de largo), brillo = true para dibujarle un halo.
        public static void DibujarAvion(Graphics g, float x, float y, double angulo, Color color, float escala, bool brillo)
        {
            float coseno = (float)Math.Cos(angulo);
            float seno = (float)Math.Sin(angulo);

            if (brillo == true)
            {
                SolidBrush halo = new SolidBrush(Color.FromArgb(40, color));
                g.FillEllipse(halo, x - 16 * escala, y - 16 * escala, 32 * escala, 32 * escala);
                halo.Dispose();
            }

            // Puntos del contorno: primero el lado derecho y luego el izquierdo (espejo, en orden inverso)
            int n = formaX.Length;
            PointF[] puntos = new PointF[n * 2];
            for (int k = 0; k < n; k++)
            {
                float lx = formaX[k] * escala;
                float ly = formaY[k] * escala;
                puntos[k] = new PointF(x + lx * coseno - ly * seno, y + lx * seno + ly * coseno);
                puntos[n * 2 - 1 - k] = new PointF(x + lx * coseno + ly * seno, y + lx * seno - ly * coseno);
            }

            SolidBrush relleno = new SolidBrush(color);
            Pen contorno = new Pen(Color.White, 1f);
            g.FillPolygon(relleno, puntos);
            g.DrawPolygon(contorno, puntos);
            relleno.Dispose();
            contorno.Dispose();
        }

        // ============================================================
        //   CABECERA CON TÍTULO (para Login y Registro)
        // ============================================================

        // Añade arriba del formulario una cabecera con un avión, un título y un subtítulo.
        // Parámetros: formulario = formulario donde se añade, titulo y subtitulo = los textos.
        public static void AplicarCabecera(Form formulario, string titulo, string subtitulo)
        {
            // La cabecera mide como máximo 100 píxeles, pero nunca tapa el control que esté más arriba
            int alturaMinima = formulario.ClientSize.Height;
            foreach (Control control in formulario.Controls)
            {
                if (control.Top < alturaMinima)
                {
                    alturaMinima = control.Top;
                }
            }
            int altura = alturaMinima - 6;
            if (altura > 100)
            {
                altura = 100;
            }
            if (altura < 50)
            {
                altura = 50;
            }

            CabeceraRadar cabecera = new CabeceraRadar(titulo, subtitulo, altura);
            cabecera.Location = new Point(0, 0);
            cabecera.Size = new Size(formulario.ClientSize.Width, altura);
            cabecera.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            formulario.Controls.Add(cabecera);
            cabecera.SendToBack();
        }
    }

    // Control que dibuja la cabecera de los formularios de entrada (avión + título + subtítulo)
    public class CabeceraRadar : Control
    {
        string titulo;
        string subtitulo;
        float escala;      // la cabecera se diseñó para 100 píxeles de alto; si es más baja, se encoge
        Font fuenteTitulo = new Font("Segoe UI", 22, FontStyle.Bold);
        Font fuenteSubtitulo = new Font("Segoe UI", 10);

        public CabeceraRadar(string titulo, string subtitulo, int altura)
        {
            this.titulo = titulo;
            this.subtitulo = subtitulo;
            this.escala = altura / 100f;

            // Fondo transparente para que se vea el fondo radar del formulario
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.ScaleTransform(escala, escala);

            TemaVisual.DibujarAvion(g, 56, 48, -0.4, TemaVisual.ColorAcento, 1.8f, true);

            SolidBrush blanco = new SolidBrush(Color.White);
            SolidBrush suave = new SolidBrush(TemaVisual.ColorTextoSuave);
            g.DrawString(titulo, fuenteTitulo, blanco, 100, 14);
            g.DrawString(subtitulo, fuenteSubtitulo, suave, 103, 58);
            blanco.Dispose();
            suave.Dispose();

            float ancho = this.Width / escala;
            if (ancho > 60)
            {
                LinearGradientBrush linea = new LinearGradientBrush(new RectangleF(30, 92, ancho - 60, 2),
                    TemaVisual.ColorAcento, Color.FromArgb(0, TemaVisual.ColorAcento), 0f);
                g.FillRectangle(linea, 30, 92, ancho - 60, 2);
                linea.Dispose();
            }
        }
    }

    // Colores del menú oscuro (se usa en TemaVisual.EstilizarMenu)
    public class ColoresMenuOscuro : ProfessionalColorTable
    {
        public override Color MenuItemSelected { get { return Color.FromArgb(0, 100, 170); } }
        public override Color MenuItemSelectedGradientBegin { get { return Color.FromArgb(0, 100, 170); } }
        public override Color MenuItemSelectedGradientEnd { get { return Color.FromArgb(0, 100, 170); } }
        public override Color MenuItemBorder { get { return Color.FromArgb(0, 190, 255); } }
        public override Color MenuBorder { get { return Color.FromArgb(45, 100, 160); } }
        public override Color MenuItemPressedGradientBegin { get { return Color.FromArgb(12, 24, 42); } }
        public override Color MenuItemPressedGradientMiddle { get { return Color.FromArgb(12, 24, 42); } }
        public override Color MenuItemPressedGradientEnd { get { return Color.FromArgb(12, 24, 42); } }
        public override Color ToolStripDropDownBackground { get { return Color.FromArgb(12, 24, 42); } }
        public override Color ImageMarginGradientBegin { get { return Color.FromArgb(12, 24, 42); } }
        public override Color ImageMarginGradientMiddle { get { return Color.FromArgb(12, 24, 42); } }
        public override Color ImageMarginGradientEnd { get { return Color.FromArgb(12, 24, 42); } }
        public override Color MenuStripGradientBegin { get { return Color.FromArgb(6, 14, 26); } }
        public override Color MenuStripGradientEnd { get { return Color.FromArgb(6, 14, 26); } }
        public override Color SeparatorDark { get { return Color.FromArgb(45, 100, 160); } }
    }
}
