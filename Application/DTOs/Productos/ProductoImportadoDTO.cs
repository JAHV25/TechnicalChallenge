using System.Collections.Generic;

namespace Application.DTOs.Productos
{
    public class RespuestaProductosImportadosDTO
    {
        public string Mensaje { get; set; } = "Carga completada.";
        public int TotalRegistrosLeidos { get; set; }
        public int TotalRegistrosInsertados { get; set; }
        public int TotalRegistrosActualizados { get; set; }
        public int ErroresEncontrados { get; set; }

        public DetalleCargaDto Detalle { get; set; } = new DetalleCargaDto();
    }

    public class DetalleCargaDto
    {
        public Dictionary<string, int> InsertadosPorColor { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> InsertadosPorModelo { get; set; } = new Dictionary<string, int>();
    }
    public class ProductoImportadoDTO
    {
        public int Id { get; set; }
        public string NombreProducto { get; set; }
        public int CategoriaId { get; set; }
        public int Cantidad { get; set; }
        public string Color { get; set; }
        public string Talla { get; set; }
        public string Modelo { get; set; }
        public bool Activo { get; set; }
    }
}