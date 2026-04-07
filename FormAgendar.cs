using System;
using System.Windows.Forms;
using System.ComponentModel;

namespace consultorio_dental
{
    public partial class FormAgendar : Form
    {
        // Propiedad que el Form1 leerá para obtener los datos
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Resultado { get; set; }

        public FormAgendar()
        {
            InitializeComponent();
        }

        // 1. CARGAR SERVICIOS AL ABRIR LA VENTANA
        private void FormAgendar_Load(object sender, EventArgs e)
        {
            // Agregamos las opciones al ComboBox
            cmbServicio.Items.Clear();
            cmbServicio.Items.Add("Limpieza Dental");
            cmbServicio.Items.Add("Extracción");
            cmbServicio.Items.Add("Ortodoncia (Brackets)");
            cmbServicio.Items.Add("Blanqueamiento");
            cmbServicio.Items.Add("Consulta General");

            // Seleccionamos el primero por defecto para que no esté vacío
            if (cmbServicio.Items.Count > 0)
            {
                cmbServicio.SelectedIndex = 0;
            }
        }

        // 2. BOTÓN GUARDAR: Valida, guarda y cierra
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Verificamos que el nombre no esté vacío
            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                // Guardamos Nombre + Servicio en la propiedad Resultado
                string servicioSeleccionado = cmbServicio.SelectedItem.ToString();
                this.Resultado = "Paciente: " + txtNombre.Text + " | Servicio: " + servicioSeleccionado;

                // Mostramos mensaje de éxito
                MessageBox.Show("¡La cita se ha agendado correctamente!", "Sistema Dental", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Avisamos al Form1 que todo salió bien (OK) y cerramos
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Si falta el nombre, avisamos y no cerramos
                MessageBox.Show("Por favor, ingresa el nombre del paciente antes de guardar.", "Datos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
            }
        }

        // 3. BOTÓN CANCELAR: Solo cierra sin hacer nada
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Eventos adicionales (puedes dejarlos vacíos)
        private void cmbServicio_HelpRequested(object sender, HelpEventArgs hlpevent) { }
        private void DropDownList(object sender, EventArgs e) { }
    }
}