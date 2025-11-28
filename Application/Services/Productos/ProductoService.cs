using Application.DTOs.Productos;
using Application.Services.Productos;
using ClosedXML.Excel;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Services
{
    public class ProductoService : IProductService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public List<ProductoImportadoDTO> ProcesarArchivoExcel(Stream fileStream)
        {
            var listaProductos = new List<ProductoImportadoDTO>();

            using (var workbook = new XLWorkbook(fileStream))
            {
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RangeUsed().RowsUsed();

                foreach (var row in rows.Skip(1))
                {
                    try
                    {
                        if (row.Cell(1).IsEmpty()) continue;

                        var producto = new ProductoImportadoDTO
                        {
                            Id = row.Cell(1).GetValue<int>(),
                            NombreProducto = row.Cell(2).GetValue<string>(),
                            CategoriaId = row.Cell(3).GetValue<int>(),
                            Cantidad = row.Cell(4).GetValue<int>(),
                            Color = row.Cell(5).GetValue<string>(),
                            Talla = row.Cell(6).GetValue<string>(),
                            Modelo = row.Cell(7).GetValue<string>(),
                            Activo = row.Cell(8).GetValue<bool>()
                        };

                        listaProductos.Add(producto);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error de lectura en fila {row.RowNumber()}: {ex.Message}");
                    }
                }
            }

            return listaProductos;
        }

        public async Task<RespuestaProductosImportadosDTO> SubirExcel(Stream fileStream)
        {
            var listaLeida = ProcesarArchivoExcel(fileStream);

            var respuesta = new RespuestaProductosImportadosDTO
            {
                TotalRegistrosLeidos = listaLeida.Count
            };

            foreach (var dto in listaLeida)
            {
                try
                {
                    var productoExistente = await _productoRepository.GetByIdAsync(dto.Id);

                    if (productoExistente != null)
                    {
                        productoExistente.NombreProducto = dto.NombreProducto;
                        productoExistente.Cantidad = dto.Cantidad;
                        productoExistente.Color = dto.Color;
                        productoExistente.Talla = dto.Talla;
                        productoExistente.Modelo = dto.Modelo;
                        productoExistente.CategoriaId = dto.CategoriaId;
                        productoExistente.Activo = dto.Activo;

                        await _productoRepository.UpdateAsync(productoExistente);
                        respuesta.TotalRegistrosActualizados++;
                    }
                    else
                    {
                        var nuevoProducto = new Producto
                        {
                            NombreProducto = dto.NombreProducto,
                            CategoriaId = dto.CategoriaId,
                            Cantidad = dto.Cantidad,
                            Color = dto.Color,
                            Talla = dto.Talla,
                            Modelo = dto.Modelo,
                            Activo=dto.Activo
                        };

                        await _productoRepository.AddAsync(nuevoProducto);
                        respuesta.TotalRegistrosInsertados++;

                        AgregarAlDetalle(respuesta.Detalle.InsertadosPorColor, dto.Color);
                        AgregarAlDetalle(respuesta.Detalle.InsertadosPorModelo, dto.Modelo);
                    }
                }
                catch (Exception)
                {
                    respuesta.ErroresEncontrados++;
                }
            }

            return respuesta;
        }

        private void AgregarAlDetalle(Dictionary<string, int> diccionario, string clave)
        {
            if (string.IsNullOrWhiteSpace(clave)) return;

            if (diccionario.ContainsKey(clave))
            {
                diccionario[clave]++;
            }
            else
            {
                diccionario.Add(clave, 1);
            }
        }
    }
}