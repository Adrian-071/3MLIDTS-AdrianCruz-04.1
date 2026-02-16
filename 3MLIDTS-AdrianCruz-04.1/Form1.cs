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

namespace _3MLIDTS_AdrianCruz_04._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string apellido = txtApellidos.Text;
            string edad = txtEdad.Text;
            string estatura = txtEstatura.Text;
            string telefono = txtTelefono.Text;
            string genero = "";

            if (rbMasculino.Checked)
            {
                genero = "Masculino";
            }
            else if (rbFemenino.Checked)
            {
                genero = "Femenino";
            }
            else if (rbNoDefinido.Checked)
            {
                genero = "No definido";      
            }

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
            {
                MessageBox.Show("Por favor, complete bien los campos de nombre y apellido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(edad, out int edadNum))
            {
                MessageBox.Show("La edad debe ser un número válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(estatura, out double estaturaNum))
            {
                MessageBox.Show("La estatura debe ser un número válido.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string datos = ConstruirDatos(nombre, apellido, edad, estatura, telefono, genero);

 
            string rutaArchivo = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "datos.txt"
            );

            try
            {
                bool archivoExiste = File.Exists(rutaArchivo);

                using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
                {
                    if (archivoExiste)
                    {
                        escritor.WriteLine();
                    }
                    escritor.WriteLine(datos);
                }

                MessageBox.Show("Datos guardados correctamente:\r\n" + datos,
                    "Información - Actividad 04", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                System.Diagnostics.Process.Start("notepad.exe", rutaArchivo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar los datos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ConstruirDatos(string nombre, string apellido, string edad, string estatura, string telefono, string genero)
        {
            return $"Nombres: {nombre}\r\n" +
                   $"Apellidos: {apellido}\r\n" +
                   $"Edad: {edad}\r\n" +
                   $"Estatura: {estatura}\r\n" +
                   $"Teléfono: {telefono}\r\n" +
                   $"Género: {genero}";
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear(); 
            txtApellidos.Clear();
            txtEdad.Clear(); txtEstatura.Clear();
            txtTelefono.Clear(); 
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }
    }


}

