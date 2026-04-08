using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FuncionDatosWinForms.Models;

namespace FuncionDatosWinForms
{
    // Cliente simple para consumir la API desde Windows Forms.
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiClient(string baseUrl)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<List<DataItem>> ObtenerTodosAsync()
        {
            var resp = await _httpClient.GetAsync(_baseUrl);
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Error {resp.StatusCode}: {await ObtenerMensajeError(resp)}");

            var lista = await resp.Content.ReadFromJsonAsync<List<DataItem>>();
            return lista ?? new List<DataItem>();
        }

        public async Task<DataItem> AgregarAsync(DataItem item)
        {
            var resp = await _httpClient.PostAsJsonAsync(_baseUrl, item);
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Error {resp.StatusCode}: {await ObtenerMensajeError(resp)}");

            var creado = await resp.Content.ReadFromJsonAsync<DataItem>();
            return creado!;
        }

        public async Task<bool> ActualizarAsync(DataItem item)
        {
            var resp = await _httpClient.PutAsJsonAsync($"{_baseUrl}/{item.Id}", item);
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Error {resp.StatusCode}: {await ObtenerMensajeError(resp)}");

            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var resp = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Error {resp.StatusCode}: {await ObtenerMensajeError(resp)}");

            return true;
        }

        private static async Task<string> ObtenerMensajeError(HttpResponseMessage resp)
        {
            try
            {
                var texto = await resp.Content.ReadAsStringAsync();
                return string.IsNullOrWhiteSpace(texto) ? resp.ReasonPhrase ?? string.Empty : texto;
            }
            catch
            {
                return resp.ReasonPhrase ?? string.Empty;
            }
        }

        /// <summary>
        /// Verifica la conectividad con la API realizando una petición GET ligera.
        /// Devuelve una tupla (success, message). En caso de success=true, message es null.
        /// </summary>
        public async Task<(bool success, string? message)> CheckConnectionAsync()
        {
            try
            {
                // Hacemos una petición solo para comprobar disponibilidad.
                using var request = new HttpRequestMessage(HttpMethod.Get, _baseUrl);
                using var resp = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                if (resp.IsSuccessStatusCode)
                    return (true, null);

                var msg = await ObtenerMensajeError(resp);
                return (false, $"Respuesta {resp.StatusCode}: {msg}");
            }
            catch (Exception ex)
            {
                // Capturamos excepciones de red y las devolvemos como mensaje.
                return (false, ex.Message);
            }
        }
    }
}