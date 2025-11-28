using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        [Required]
        public string NombreProducto { get; set; }
        public int CategoriaId { get; set; }
        public int Cantidad { get; set; }
        public string Color { get; set; }
        public string Talla { get; set; }
        public string Modelo { get; set; }
        public bool Activo { get; set; } = true;
        public virtual Categoria Categoria { get; set; }
    }
}
