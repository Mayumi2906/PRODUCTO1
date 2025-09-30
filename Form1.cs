using PRODUCTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRODUCTO1
{
    public partial class Form1 : Form
    {
        private Repositorio<Estudiante> _repositorio = new Repositorio<Estudiante>();
        public Form1()
        {
            InitializeComponent();
            ActualizarDisplay();
        }
        private Estudiante BuscarEstudianteRecursivo(int idBuscar, int indiceActual, int limite)
        {

            if (indiceActual >= limite)
            {
                return null;
            }

            Estudiante estudiante = _repositorio.GetItem(indiceActual);

            if (estudiante.Id == idBuscar)
            {
                return estudiante;
            }

            return BuscarEstudianteRecursivo(idBuscar, indiceActual + 1, limite);
        }

        private void ActualizarDisplay()
        {

            lstEstudiantes.Items.Clear();

            if (_repositorio.Count == 0)
            {
                lstEstudiantes.Items.Add("Lista vacía. Máx: 10 estudiantes.");
                return;
            }

            for (int i = 0; i < _repositorio.Count; i++)
            {
                lstEstudiantes.Items.Add($"[{i}] - {_repositorio.GetItem(i).ToString()}");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_repositorio.Count == 0)
            {
                lblMensaje.Text = "No hay estudiantes para calcular el promedio.";
                lblMensaje.ForeColor = Color.Orange;
                return;
            }

            try
            {
                double promedio = _repositorio.CalcularPromedioCalificaciones();
                lblMensaje.Text = $"PROMEDIO GENERAL DE CALIFICACIONES: {promedio:F2}";
                lblMensaje.ForeColor = Color.Blue;
            }
            catch (InvalidOperationException ex)
            {
                lblMensaje.Text = "Error de operación: " + ex.Message;
                lblMensaje.ForeColor = Color.Red;
            }
        }

        private void btnEliminar_Click_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIndiceElimar.Text, out int indice))
            {
                lblMensaje.Text = "ERROR: Ingrese el índice numérico a eliminar en el último campo.";
                lblMensaje.ForeColor = Color.Red;
                return;
            }

            if (_repositorio.Eliminar(indice))
            {
                lblMensaje.Text = $"Elemento en el índice {indice} eliminado.";
                lblMensaje.ForeColor = Color.DarkGray;
            }
            else
            {
                lblMensaje.Text = "ERROR: Índice fuera de rango o lista vacía.";
                lblMensaje.ForeColor = Color.Red;
            }
            txtIndiceElimar.Clear();
            ActualizarDisplay();
        }

        private void btnRegistrar_Click_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !int.TryParse(txtEdad.Text, out int edad) ||
                !double.TryParse(txtCalificacion.Text, out double calificacion))
            {

                lblMensaje.Text = "ERROR: Complete todos los campos con datos válidos.";
                lblMensaje.ForeColor = Color.Red;
                return;
            }

            Estudiante nuevo = new Estudiante
            {
                Id = id,
                Nombre = txtNombre.Text,
                Edad = edad,
                Calificacion = calificacion
            };

            if (_repositorio.Agregar(nuevo))
            {
                lblMensaje.Text = $"Estudiante '{nuevo.Nombre}' registrado. Total: {_repositorio.Count}";
                lblMensaje.ForeColor = Color.Green;

                txtId.Clear(); txtNombre.Clear(); txtEdad.Clear(); txtCalificacion.Clear();
            }
            else
            {
                lblMensaje.Text = "ERROR: El arreglo está lleno (Máx. 10).";
                lblMensaje.ForeColor = Color.Red;
            }
            ActualizarDisplay();
        }

        private void btnBuscar_Click_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIndiceElimar.Text, out int idBuscar))
            {
                lblMensaje.Text = "ERROR: Ingrese un ID válido para buscar en el último campo.";
                lblMensaje.ForeColor = Color.Red;
                return;
            }

            Estudiante encontrado = BuscarEstudianteRecursivo(idBuscar, 0, _repositorio.Count);

            if (encontrado != null)
            {
                lblMensaje.Text = $"ENCONTRADO: {encontrado.Nombre} (Calificación: {encontrado.Calificacion:F2})";
                lblMensaje.ForeColor = Color.Blue;

                for (int i = 0; i < _repositorio.Count; i++)
                {
                    if (_repositorio.GetItem(i).Id == idBuscar)
                    {
                        lstEstudiantes.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                lblMensaje.Text = $"ID {idBuscar} NO encontrado.";
                lblMensaje.ForeColor = Color.Orange;
                lstEstudiantes.ClearSelected();
            }
            txtIndiceElimar.Clear();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

    }
}
