namespace FuncionDatosApi3.Models
{
    public class DataItem
    {
        // Identificador único del elemento
        public int Id { get; set; }

        // Nombre del elemento
        public string Name { get; set; } = string.Empty;

        // Categoría del elemento
        public string Category { get; set; } = string.Empty;

        // Valor numérico asociado
        public double Value { get; set; }

        // Constructor vacío
        public DataItem() { }

        // Constructor copia para evitar aliasing
        public DataItem(DataItem other)
        {
            if (other == null) return;
            Id = other.Id;
            Name = other.Name;
            Category = other.Category;
            Value = other.Value;
        }
    }
}
