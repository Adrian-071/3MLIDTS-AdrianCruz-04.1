using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellidos.Text.Trim();
            string edad = txtEdad.Text.Trim();
            string estatura = txtEstatura.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string genero = "";

            if (rbMasculino.Checked) genero = "Masculino";
            else if (rbFemenino.Checked) genero = "Femenino";
            else if (rbNoDefinido.Checked) genero = "No definido";

            
            string errores = "";

           
            if (string.IsNullOrEmpty(nombre) || !Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$") || nombre.Length < 2 || nombre.Length > 50)
                errores += "Nombre inválido (solo letras, 2-50 caracteres)\n";

            if (string.IsNullOrEmpty(apellido) || !Regex.IsMatch(apellido, @"^[a-zA-Z\s]+$") || apellido.Length < 2 || apellido.Length > 50)
                errores += "Apellido inválido (solo letras, 2-50 caracteres)\n";

            if (!int.TryParse(edad, out int edadNum) || edadNum <= 0 || edadNum > 120)
                errores += "Edad inválida (1-120)\n";

            if (!double.TryParse(estatura, out double estaturaNum) || estaturaNum < 0.5 || estaturaNum > 2.5)
                errores += "Estatura inválida (0.5-2.5 metros)\n";

            if (!Regex.IsMatch(telefono, @"^[1-9]\d{9}$") || Regex.IsMatch(telefono, @"^(\d)\1{9}$"))
                errores += "Teléfono inválido (10 dígitos válidos, no repetidos)\n";

            if (string.IsNullOrEmpty(genero))
                errores += "Debe seleccionar un género\n";

           
            if (!string.IsNullOrEmpty(errores))
            {
                MessageBox.Show(errores, "Errores en el formulario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           
            string datos = $"Nombres: {nombre}\r\n" +
                           $"Apellidos: {apellido}\r\n" +
                           $"Edad: {edad}\r\n" +
                           $"Estatura: {estatura}\r\n" +
                           $"Teléfono: {telefono}\r\n" +
                           $"Género: {genero}";

            string rutaArchivo = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "DatosRegistro.csv"
            );

            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {
                escritor.WriteLine($"{nombre},{apellido},{edad},{estatura},{telefono},{genero}");
            }

            MessageBox.Show("Datos guardados correctamente:\r\n\r\n" + datos,
                "Información - Actividad 04", MessageBoxButtons.OK, MessageBoxIcon.Information);

         
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            rbMasculino.Checked = rbFemenino.Checked = rbNoDefinido.Checked = false;
        }

        

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            rbMasculino.Checked = rbFemenino.Checked = rbNoDefinido.Checked = false;

        }
    }


}

