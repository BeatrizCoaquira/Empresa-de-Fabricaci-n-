using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using S5Fabrica.DTOs;
using S5Fabrica.Models;
using S5Fabrica.Repositories.Interfaces;

namespace S5Fabrica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProveedorController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProveedorDto>>> GetProveedores()
        {
            var proveedores = await _unitOfWork.Proveedores.GetAllAsync();
            var proveedoresDto = _mapper.Map<IEnumerable<ProveedorDto>>(proveedores);
            return Ok(proveedoresDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProveedorDto>> GetProveedor(int id)
        {
            var proveedor = await _unitOfWork.Proveedores.GetByIdAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            var proveedorDto = _mapper.Map<ProveedorDto>(proveedor);
            return Ok(proveedorDto);
        }

        [HttpPost]
        public async Task<ActionResult<ProveedorDto>> CreateProveedor(CreateProveedorDto createProveedorDto)
        {
            var proveedor = _mapper.Map<Proveedor>(createProveedorDto);
            await _unitOfWork.Proveedores.AddAsync(proveedor);
            await _unitOfWork.SaveChangesAsync();

            var proveedorDto = _mapper.Map<ProveedorDto>(proveedor);
            return CreatedAtAction(nameof(GetProveedor), new { id = proveedor.IdProveedor }, proveedorDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProveedor(int id, UpdateProveedorDto updateProveedorDto)
        {
            var proveedor = await _unitOfWork.Proveedores.GetByIdAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            _mapper.Map(updateProveedorDto, proveedor);
            await _unitOfWork.Proveedores.UpdateAsync(proveedor);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            var proveedor = await _unitOfWork.Proveedores.GetByIdAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }

            await _unitOfWork.Proveedores.DeleteAsync(proveedor);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}
