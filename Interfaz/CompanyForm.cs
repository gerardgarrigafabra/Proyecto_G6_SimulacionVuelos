using FlightLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Interfaz
{
    // Formulario creado por código: ver, insertar y eliminar compañías
    public class CompanyForm : Form
    {
        CompanyList companias = new CompanyList();
        DataGridView tabla = new DataGridView();
        TextBox txtNombre = new TextBox();
        TextBox txtTelefono = new TextBox();
        TextBox txtEmail = new TextBox();

        public CompanyForm()
        {
            this.Text = "Compañías";
            this.ClientSize = new Size(700, 460);

            tabla.Location = new Point(20, 20);
            tabla.Size = new Size(660, 250);
            tabla.ReadOnly = true;
            tabla.AllowUserToAddRows = false;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.Columns.Add("ColNombre", "Nombre");
            tabla.Columns.Add("ColTelefono", "Teléfono");
            tabla.Columns.Add("ColEmail", "Email");
            tabla.CellClick += new DataGridViewCellEventHandler(this.tabla_CellClick);
            this.Controls.Add(tabla);

            AñadirCampo("Nombre", txtNombre, 290);
            AñadirCampo("Teléfono", txtTelefono, 330);
            AñadirCampo("Email", txtEmail, 370);

            Button insertar = new Button();
            insertar.Text = "Insertar";
            insertar.Location = new Point(520, 290);
            insertar.Size = new Size(160, 40);
            insertar.Click += new EventHandler(this.insertar_Click);
            this.Controls.Add(insertar);

            Button eliminar = new Button();
            eliminar.Text = "Eliminar";
            eliminar.Location = new Point(520, 345);
            eliminar.Size = new Size(160, 40);
            eliminar.Click += new EventHandler(this.eliminar_Click);
            this.Controls.Add(eliminar);

            TemaVisual.Aplicar(this);
            MostrarCompañias();
        }

        private void AñadirCampo(string texto, TextBox caja, int y)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Location = new Point(20, y);
            this.Controls.Add(etiqueta);
            caja.Location = new Point(130, y);
            caja.Width = 360;
            this.Controls.Add(caja);
        }

        private void MostrarCompañias()
        {
            tabla.Rows.Clear();
            List<Company> lista = companias.ObtenerTodas();
            for (int i = 0; i < lista.Count; i++)
            {
                tabla.Rows.Add(lista[i].GetNombre(), lista[i].GetTelefono(), lista[i].GetEmail());
            }
        }

        // Al pulsar una fila se copian sus datos en las cajas
        private void tabla_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombre.Text = tabla.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTelefono.Text = tabla.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtEmail.Text = tabla.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        }

        private void insertar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtTelefono.Text == "" || txtEmail.Text == "")
                MessageBox.Show("Rellena nombre, teléfono y email");
            else if (txtNombre.Text.Contains(" "))
                MessageBox.Show("El nombre no puede tener espacios");
            else if (txtEmail.Text.Contains("@") == false)
                MessageBox.Show("El email no es válido");
            else if (companias.Insertar(txtNombre.Text, txtTelefono.Text, txtEmail.Text) == false)
                MessageBox.Show("Esa compañía ya existe");
            else
                MostrarCompañias();
        }

        private void eliminar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Eliminar la compañía " + txtNombre.Text + "?",
                "Eliminar", MessageBoxButtons.YesNo);

            if (respuesta == DialogResult.Yes)
            {
                if (companias.Eliminar(txtNombre.Text) == false)
                    MessageBox.Show("No existe ninguna compañía con ese nombre");
                else
                    MostrarCompañias();
            }
        }
    }
}
