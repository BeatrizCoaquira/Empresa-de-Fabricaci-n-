using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using S5Fabrica.DTOs;
using S5Fabrica.Models;
using S5Fabrica.Repositories.Interfaces;

namespace S5Fabrica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductoController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductos()
        {
            var productos = await _unitOfWork.Productos.GetAllAsync();
            var productosDto = _mapper.Map<IEnumerable<ProductoDto>>(productos);
            return Ok(productosDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDto>> GetProducto(int id)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            var productoDto = _mapper.Map<ProductoDto>(producto);
            return Ok(productoDto);
        }

        [HttpPost]
        public async Task<ActionResult<ProductoDto>> CreateProducto(CreateProductoDto createProductoDto)
        {
            var producto = _mapper.Map<Producto>(createProductoDto);
            await _unitOfWork.Productos.AddAsync(producto);
            await _unitOfWork.SaveChangesAsync();

            var productoDto = _mapper.Map<ProductoDto>(producto);
            return CreatedAtAction(nameof(GetProducto), new { id = producto.IdProducto }, productoDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProducto(int id, UpdateProductoDto updateProductoDto)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            _mapper.Map(updateProductoDto, producto);
            await _unitOfWork.Productos.UpdateAsync(producto);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            await _unitOfWork.Productos.DeleteAsync(producto);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
