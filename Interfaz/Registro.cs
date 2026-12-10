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
    public partial class Registro : Form
    {

        UsuarioList usuarios; 

        public Registro(UsuarioList usuarios)
        {
            InitializeComponent();
            this.usuarios = usuarios;
            TemaVisual.Aplicar(this);
            TemaVisual.AplicarCabecera(this, "NUEVO USUARIO", "Crea tu cuenta para acceder al simulador");
            this.Text = "Flight Control · Registro";

            // Enter = Registrar, Escape = Cancelar
            this.AcceptButton = buttonRegistrar;
            this.CancelButton = buttonCancelar;
        }

        private void buttonRegistrar_Click(object sender, EventArgs e)
        {
            //en caso que no exista el usuario, se registrara y se volvera al formulario de login
            string nombre = textBoxUsuario.Text;
            string contrasena = textBoxPassword.Text;

            if (nombre == "" || contrasena == "")
            {
                MessageBox.Show("Rellena el usuario y la contraseña");
            }
            
            else if (nombre.Contains(";") || contrasena.Contains(";"))
            {
                MessageBox.Show("No se puede usar el carácter ;");
            }
            
            else if (contrasena != textBoxPassword2.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden");
            }
            
            else if (usuarios.Registrar(nombre, contrasena) == false)
            {
                MessageBox.Show("Ese usuario ya existe");
            }
            else
            {
                MessageBox.Show("Usuario registrado correctamente");
                Close();
            }
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
