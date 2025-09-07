using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace _3OLIDTS_FerminPalacios_04._1_IAc
{
    public partial class Form1 : Form
    {
        private Dictionary<string, TextBox> campos = new Dictionary<string, TextBox>();
        private RadioButton rbtnMasculino;
        private RadioButton rbtnFemenino;
        private Button btnGuardar;
        private Button btnLimpiar;

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            this.Text = "Registro de Cliente";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Beige;

            Font fuente = new Font("Segoe UI", 10, FontStyle.Regular);
            string[] etiquetas = { "Nombre", "Apellido", "Edad", "Estatura", "Peso", "Teléfono" };

            for (int i = 0; i < etiquetas.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = etiquetas[i] + ":";
                lbl.Location = new Point(30, 30 + i * 40);
                lbl.Size = new Size(100, 25);
                lbl.Font = fuente;
                this.Controls.Add(lbl);

                TextBox tbx = new TextBox();
                tbx.Location = new Point(140, 30 + i * 40);
                tbx.Size = new Size(200, 25);
                tbx.Font = fuente;
                this.Controls.Add(tbx);

                campos[etiquetas[i]] = tbx;
            }

            Label lblGenero = new Label();
            lblGenero.Text = "Género:";
            lblGenero.Location = new Point(30, 30 + etiquetas.Length * 40);
            lblGenero.Size = new Size(100, 25);
            lblGenero.Font = fuente;
            this.Controls.Add(lblGenero);

            rbtnMasculino = new RadioButton();
            rbtnMasculino.Text = "Masculino";
            rbtnMasculino.Location = new Point(140, 30 + etiquetas.Length * 40);
            rbtnMasculino.Font = fuente;
            this.Controls.Add(rbtnMasculino);

            rbtnFemenino = new RadioButton();
            rbtnFemenino.Text = "Femenino";
            rbtnFemenino.Location = new Point(240, 30 + etiquetas.Length * 40);
            rbtnFemenino.Font = fuente;
            this.Controls.Add(rbtnFemenino);

            btnGuardar = new Button();
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(80, 320);
            btnGuardar.Size = new Size(100, 35);
            btnGuardar.Font = fuente;
            btnGuardar.BackColor = Color.LightGreen;
            btnGuardar.Click += GuardarDatos;
            this.Controls.Add(btnGuardar);

            btnLimpiar = new Button();
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(200, 320);
            btnLimpiar.Size = new Size(100, 35);
            btnLimpiar.Font = fuente;
            btnLimpiar.BackColor = Color.LightCoral;
            btnLimpiar.Click += LimpiarCampos;
            this.Controls.Add(btnLimpiar);
        }

        private void GuardarDatos(object sender, EventArgs e)
        {
            Dictionary<string, string> datos = new Dictionary<string, string>();

            foreach (var par in campos)
            {
                string valor = par.Value.Text.Trim();
                if (string.IsNullOrEmpty(valor))
                {
                    MessageBox.Show($"Por favor llena el campo: {par.Key}", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                datos[par.Key] = valor;
            }

            string genero = rbtnMasculino.Checked ? "Masculino" :
                            rbtnFemenino.Checked ? "Femenino" : "No especificado";
            datos["Género"] = genero;

            string texto = "";
            foreach (var par in datos)
            {
                texto += $"{par.Key}: {par.Value}\r\n";
            }

            MessageBox.Show(texto, "Datos ingresados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            string ruta = @"C:\Guardados\3OLIDTS2025.txt";
            Directory.CreateDirectory(Path.GetDirectoryName(ruta));

            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                writer.WriteLine(texto);
                writer.WriteLine();
            }
        }

        private void LimpiarCampos(object sender, EventArgs e)
        {
            foreach (var campo in campos.Values)
            {
                campo.Clear();
            }
            rbtnMasculino.Checked = false;
            rbtnFemenino.Checked = false;
        }
    }
}

