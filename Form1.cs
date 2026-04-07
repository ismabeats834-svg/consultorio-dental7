using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace consultorio_dental
{
    public partial class Form1 : Form
    {
        // Lista global para guardar las citas en memoria
        List<string> listaCitas = new List<string>();
        // Nombre del archivo para guardar los datos
        string nombreArchivo = "citas_dentales.txt";

        public Form1()
        {
            InitializeComponent();
        }

        // 1. BOTÓN: AGENDAR (Abre FormAgendar y recibe el nombre)
        private void button1_Click(object sender, EventArgs e)
        {
            // CAMBIO AQUÍ: Usamos FormAgendar (tu nombre real)
            FormAgendar pantallaAgendar = new FormAgendar();

            // Abrimos la ventana y esperamos el OK del botón Guardar
            if (pantallaAgendar.ShowDialog() == DialogResult.OK)
            {
                // Leemos la variable Resultado que creamos en la Pantalla 2
                string nombrePaciente = pantallaAgendar.Resultado;

                // Lo agregamos a la lista con la fecha de hoy
                listaCitas.Add("Paciente: " + nombrePaciente + " - " + DateTime.Now.ToShortDateString());

                MessageBox.Show("Cita de " + nombrePaciente + " agendada con éxito.", "Sistema Dental");
            }
        }

        // 2. BOTÓN: ELIMINAR (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            if (listaCitas.Count > 0)
            {
                listaCitas.RemoveAt(listaCitas.Count - 1);
                MessageBox.Show("La última cita ha sido eliminada correctamente.", "Sistema Dental");
            }
            else
            {
                MessageBox.Show("No hay citas para eliminar.", "Aviso");
            }
        }

        // 3. BOTÓN: ACTUALIZAR (button3)
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(nombreArchivo))
                {
                    listaCitas = File.ReadAllLines(nombreArchivo).ToList();
                    MessageBox.Show("Sincronización completada.", "Actualizar");
                }
                else
                {
                    MessageBox.Show("Aún no hay un archivo guardado.", "Aviso");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        // 4. BOTÓN: EXPORTA (button4)
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                File.WriteAllLines(nombreArchivo, listaCitas);
                MessageBox.Show("Datos guardados exitosamente.", "Exportar");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // 5. BOTÓN: MOSTRAR SITAS (button5)
        private void button5_Click(object sender, EventArgs e)
        {
            if (listaCitas.Count == 0)
            {
                MessageBox.Show("No hay citas registradas todavía.", "Consultorio Dental");
                return;
            }

            string mensaje = "Citas Agendadas:\n\n" + string.Join("\n", listaCitas);
            MessageBox.Show(mensaje, "Historial Reciente");
        }

        // 6. BOTÓN: SALIR (button6)
        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Deseas cerrar el sistema?", "Confirmar Salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
    }
}