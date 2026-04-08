using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using FuncionDatosWinForms.Models;

namespace FuncionDatosWinForms
{
    public partial class MainForm : Form
    {
        private readonly ApiClient _apiClient;

        public MainForm(string baseUrl)
        {
            InitializeComponent();
            _apiClient = new ApiClient(baseUrl);
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            // Verificar conexión con la API antes de intentar cargar datos
            try
            {
                var (success, message) = await _apiClient.CheckConnectionAsync();
                if (!success)
                {
                    MessageBox.Show($"No es posible conectar con la API: {message}", "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ConfigurarEstadoConexion(false);
                    return;
                }

                ConfigurarEstadoConexion(true);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar la conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ConfigurarEstadoConexion(false);
            }
        }

        /// <summary>
        /// Habilita o deshabilita controles según exista conexión con la API.
        /// </summary>
        /// <param name="habilitar">true para habilitar operaciones, false para deshabilitarlas</param>
        private void ConfigurarEstadoConexion(bool habilitar)
        {
            btnAgregar.Enabled = habilitar;
            btnEditar.Enabled = habilitar;
            btnEliminar.Enabled = habilitar;
            // El botón de reintento solo debe estar habilitado cuando NO hay conexión
            btnReintentarConexion.Enabled = !habilitar;

            if (!habilitar)
            {
                // Limpiar la vista para evitar operaciones con datos obsoletos
                dataGridView1.DataSource = null;
            }

            // Actualizar indicador visual en la barra de estado
            EstablecerEstadoConexionVisual(habilitar);
        }

        private async void btnReintentarConexion_Click(object sender, EventArgs e)
        {
            // Deshabilitar el botón temporalmente para evitar múltiples clics
            btnReintentarConexion.Enabled = false;
            try
            {
                // Mostrar estado intermedio
                statusLabel.Text = "Intentando conectar...";
                statusLabel.ForeColor = Color.Orange;

                var (success, message) = await _apiClient.CheckConnectionAsync();
                if (!success)
                {
                    MessageBox.Show($"No es posible conectar con la API: {message}", "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ConfigurarEstadoConexion(false);
                    // Detalle en la barra de estado
                    EstablecerEstadoConexionVisual(false, message);
                    return;
                }

                // Conexión restablecida: habilitar controles y recargar datos
                ConfigurarEstadoConexion(true);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al reintentar la conexión: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ConfigurarEstadoConexion(false);
                EstablecerEstadoConexionVisual(false, ex.Message);
            }
            finally
            {
                // Asegurar estado correcto del botón tras el intento
                btnReintentarConexion.Enabled = !btnAgregar.Enabled;
            }
        }

        /// <summary>
        /// Actualiza el texto y color del indicador de estado en la barra de estado.
        /// </summary>
        private void EstablecerEstadoConexionVisual(bool conectado, string? detalle = null)
        {
            if (statusLabel == null)
                return;

            if (conectado)
            {
                statusLabel.Text = "Conectado a la API";
                statusLabel.ForeColor = Color.Green;
            }
            else
            {
                statusLabel.Text = string.IsNullOrWhiteSpace(detalle) ? "Sin conexión a la API" : $"Sin conexión: {detalle}";
                statusLabel.ForeColor = Color.Red;
            }
        }

        private async Task CargarDatosAsync()
        {
            try
            {
                var lista = await _apiClient.ObtenerTodosAsync();
                dataGridView1.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new EditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    await _apiClient.AgregarAsync(form.Item);
                    await CargarDatosAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private DataItem ObtenerSeleccionado()
        {
            return dataGridView1.CurrentRow?.DataBoundItem as DataItem;
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerSeleccionado();
            if (seleccionado == null) return;

            var form = new EditForm(seleccionado);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    await _apiClient.ActualizarAsync(form.Item);
                    await CargarDatosAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            var seleccionado = ObtenerSeleccionado();
            if (seleccionado == null) return;

            if (MessageBox.Show("¿Eliminar elemento seleccionado?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    await _apiClient.EliminarAsync(seleccionado.Id);
                    await CargarDatosAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}