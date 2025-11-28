using Application.DTOs.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Productos
{
    public interface IProductService
    {
        Task<RespuestaProductosImportadosDTO> SubirExcel(Stream fileStream);
    }
}
