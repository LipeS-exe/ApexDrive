using ApexDrive.Models;
using ApexDrive.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApexDrive.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    // Injeção de dependência: o ASP.NET entrega o Service pronto
    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    // GET api/clientes -> 200
    [HttpGet]
    public async Task<ActionResult<List<Cliente>>> GetClientes()
    {
        var clientes = await _service.ListarAsync();
        return Ok(clientes);
    }

    // GET api/clientes/5 -> 200 ou 404 (traz também o histórico de propostas - RF04)
    [HttpGet("{id}")]
    public async Task<ActionResult<Cliente>> GetCliente(int id)
    {
        var cliente = await _service.ObterPorIdAsync(id);

        if (cliente is null)
        {
            return NotFound("Cliente não encontrado.");
        }

        return Ok(cliente);
    }

    // POST api/clientes -> 201 ou 400
    [HttpPost]
    public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
    {
        try
        {
            var criado = await _service.CriarAsync(cliente);
            return CreatedAtAction(nameof(GetCliente), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // PUT api/clientes/5 -> 204, 404 ou 400
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCliente(int id, Cliente cliente)
    {
        try
        {
            var atualizado = await _service.AtualizarAsync(id, cliente);

            if (!atualizado)
            {
                return NotFound("Cliente não encontrado.");
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE api/clientes/5 -> 204, 404 ou 400
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCliente(int id)
    {
        try
        {
            var removido = await _service.RemoverAsync(id);

            if (!removido)
            {
                return NotFound("Cliente não encontrado.");
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
