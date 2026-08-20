using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PantallaEnBlanco
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Valida los campos y muestra el mensaje de bienvenida.
        /// </summary>
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombreUsuario = TxtNombre.Text.Trim();
            string apellidoUsuario = TxtApellido.Text.Trim();

            if (string.IsNullOrEmpty(nombreUsuario))
            {
                MessageBox.Show("Por favor, ingresa tu nombre.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtNombre.Focus();
                return;
            }

            if (string.IsNullOrEmpty(apellidoUsuario))
            {
                MessageBox.Show("Por favor, ingresa tu apellido.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtApellido.Focus();
                return;
            }

            MessageBox.Show($"Bienvenido: {nombreUsuario} {apellidoUsuario}", "Mensaje del Sistema",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Limpia los campos del formulario (antes este botón no tenía ninguna acción).
        /// </summary>
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            TxtNombre.Clear();
            TxtApellido.Clear();
            TxtNombre.Focus();
        }
    }
}