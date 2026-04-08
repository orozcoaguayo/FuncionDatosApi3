using System.Text.Json;
using System.Linq;
using FuncionDatosApi3.Models;
using FuncionDatosApi3.Services;

namespace FuncionDatosApi3.Services
{
    // Servicio que maneja la lógica de negocio y persistencia simple en JSON.
    public class FusionService : IFusionService
    {
        // Lista en memoria que contiene los elementos.
        private readonly List<DataItem> _items = new();
        private int _nextId = 1;

        public List<DataItem> GetAll()
        {
            // Devolver una copia para evitar modificaciones directas desde fuera.
            return _items.Select(i => new DataItem(i)).ToList();
        }

        public DataItem GetById(int id)
        {
            var found = _items.FirstOrDefault(x => x.Id == id);
            return found == null ? null : new DataItem(found);
        }

        public void Add(DataItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            // Asignar Id automáticamente si no está presente o es 0
            if (item.Id <= 0)
            {
                item.Id = _nextId++;
            }
            else
            {
                // Asegurar que _nextId siempre sea mayor que cualquier Id existente
                _nextId = Math.Max(_nextId, item.Id + 1);
            }

            // Añadir una copia para evitar aliasing
            _items.Add(new DataItem(item));
        }

        public bool Update(DataItem item)
        {
            if (item == null)
                return false;

            var existing = _items.FirstOrDefault(x => x.Id == item.Id);
            if (existing == null)
                return false;

            // Actualizar campos permitidos
            existing.Name = item.Name;
            existing.Category = item.Category;
            existing.Value = item.Value;

            return true;
        }

        public bool Delete(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return false;

            _items.Remove(item);
            return true;
        }

        // Guardar la colección en un archivo JSON.
        public bool GuardarArchivo(string ruta)
        {
            try
            {
                var opciones = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_items, opciones);
                File.WriteAllText(ruta, json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Cargar la colección desde un archivo JSON. Reemplaza los datos en memoria.
        public bool CargarArchivo(string ruta)
        {
            try
            {
                if (!File.Exists(ruta))
                    return false;

                var contenido = File.ReadAllText(ruta);
                var lista = JsonSerializer.Deserialize<List<DataItem>>(contenido);
                if (lista == null)
                    return false;

                _items.Clear();
                _items.AddRange(lista.Select(i => new DataItem(i)));

                // Actualizar el siguiente Id
                _nextId = _items.Any() ? _items.Max(x => x.Id) + 1 : 1;

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
