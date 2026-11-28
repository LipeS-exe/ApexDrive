using ApexDrive.models;
using ApexDrive.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApexDrive.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarcaController : ControllerBase
    {
        private readonly IMarcaService _service;

        public MarcaController(IMarcaService service)
        {
            _service =service;
        }
    
    [HttpGet] 
    public ActionResult<List<Marca>> Listar()
        {
            return Ok(_service.ListarMarcas());
        }

    [HttpGet("{id}")]
    public ActionResult<Marca> ObterPorId(int id)
        {
            var marca = _service.ObterPorId(id);
            if (marca is null)
                return NotFound("Marca não encontrada.");
            return Ok(marca);
        }
    
    [HttpPost]
    public ActionResult Adicionar(Marca novaMarca)
        {
            var existente = _service.BuscarPorNome(novaMarca.Nome);

            if( existente is not null)
                return BadRequest("Já existe uma marca cadastrada com esse nome");

                _service.Adicionar(novaMarca);
                return CreatedAtAction(nameof(ObterPorId), new {id = novaMarca.Id}, novaMarca);
        }
        [HttpPut("{id}")]
        public ActionResult Atualizar( int id, Marca marcaAtualizada)
        {
            var existente = _service.ObterPorId(id);
            if(existente is null)
                return NotFound("Marca não encontrada");
            
            marcaAtualizada.Id = id;
            _service.Atualizar(marcaAtualizada);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Remover(int id)
        {
            var removido = _service.RemoverPorId(id);
            if(!removido)
                return NotFound("Marca não encontrada");
            return NoContent();
        }
}
}
