using ApexDrive.Models;
using ApexDrive.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApexDrive.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PropostasController : ControllerBase
{
    private readonly IPropostaService _service;

    public PropostasController(IPropostaService service)
    {
        _service = service;
    }

    // GET api/propostas -> 200
    [HttpGet]
    public async Task<ActionResult<List<PropostaVenda>>> GetPropostas()
    {
        var propostas = await _service.ListarAsync();
        return Ok(propostas);
    }

    // GET api/propostas/5 -> 200 ou 404
    [HttpGet("{id}")]
    public async Task<ActionResult<PropostaVenda>> GetProposta(int id)
    {
        var proposta = await _service.ObterPorIdAsync(id);

        if (proposta is null)
        {
            return NotFound("Proposta não encontrada.");
        }

        return Ok(proposta);
    }

    // POST api/propostas -> 201 ou 400
    [HttpPost]
    public async Task<ActionResult<PropostaVenda>> PostProposta(PropostaVenda proposta)
    {
        try
        {
            var criada = await _service.RegistrarAsync(proposta);
            return CreatedAtAction(nameof(GetProposta), new { id = criada.Id }, criada);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // POST api/propostas/5/aprovar -> 204, 404 ou 400
    [HttpPost("{id}/aprovar")]
    public async Task<IActionResult> AprovarProposta(int id)
    {
        try
        {
            var aprovada = await _service.AprovarAsync(id);

            if (!aprovada)
            {
                return NotFound("Proposta não encontrada.");
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}