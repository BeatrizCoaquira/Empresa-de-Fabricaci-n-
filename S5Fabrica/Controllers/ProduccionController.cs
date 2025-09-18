using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using S5Fabrica.DTOs;
using S5Fabrica.Models;
using S5Fabrica.Repositories.Interfaces;

namespace S5Fabrica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProduccionController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProduccionController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProduccionDto>>> GetProducciones()
        {
            var producciones = await _unitOfWork.Producciones.GetAllAsync();
            var produccionesDto = _mapper.Map<IEnumerable<ProduccionDto>>(producciones);
            return Ok(produccionesDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProduccionDto>> GetProduccion(int id)
        {
            var produccion = await _unitOfWork.Producciones.GetByIdAsync(id);
            if (produccion == null)
            {
                return NotFound();
            }

            var produccionDto = _mapper.Map<ProduccionDto>(produccion);
            return Ok(produccionDto);
        }

        [HttpPost]
        public async Task<ActionResult<ProduccionDto>> CreateProduccion(CreateProduccionDto createProduccionDto)
        {
            // Verificar que el producto existe
            var producto = await _unitOfWork.Productos.GetByIdAsync(createProduccionDto.IdProducto);
            if (producto == null)
            {
                return BadRequest("El producto especificado no existe.");
            }

            var produccion = _mapper.Map<Produccion>(createProduccionDto);
            await _unitOfWork.Producciones.AddAsync(produccion);
            await _unitOfWork.SaveChangesAsync();

            var produccionDto = _mapper.Map<ProduccionDto>(produccion);
            return CreatedAtAction(nameof(GetProduccion), new { id = produccion.IdProduccion }, produccionDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduccion(int id, UpdateProduccionDto updateProduccionDto)
        {
            var produccion = await _unitOfWork.Producciones.GetByIdAsync(id);
            if (produccion == null)
            {
                return NotFound();
            }

            // Verificar que el producto existe
            var producto = await _unitOfWork.Productos.GetByIdAsync(updateProduccionDto.IdProducto);
            if (producto == null)
            {
                return BadRequest("El producto especificado no existe.");
            }

            _mapper.Map(updateProduccionDto, produccion);
            await _unitOfWork.Producciones.UpdateAsync(produccion);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduccion(int id)
        {
            var produccion = await _unitOfWork.Producciones.GetByIdAsync(id);
            if (produccion == null)
            {
                return NotFound();
            }

            await _unitOfWork.Producciones.DeleteAsync(produccion);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("estado/{estado}")]
        public async Task<ActionResult<IEnumerable<ProduccionDto>>> GetProduccionesByEstado(string estado)
        {
            var producciones = await _unitOfWork.Producciones.FindAsync(p => p.Estado == estado);
            var produccionesDto = _mapper.Map<IEnumerable<ProduccionDto>>(producciones);
            return Ok(produccionesDto);
        }
    }
}
