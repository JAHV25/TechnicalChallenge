using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        [Required]
        public string NombreCategoria { get; set; }
        public bool Activo { get; set; } = true;
    }
}
