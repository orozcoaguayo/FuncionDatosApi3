using FuncionDatosApi3.Models;

namespace FuncionDatosApi3.Services
{
    public interface IFusionService
    {
        List<DataItem> GetAll();
        DataItem GetById(int id);
        void Add(DataItem item);

        bool Update(DataItem item);
        bool Delete(int id);

        // Persistencia en archivo JSON
        bool GuardarArchivo(string ruta);
        bool CargarArchivo(string ruta);
    }
}
