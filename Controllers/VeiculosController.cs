using LocadoraApi.Models;
using LocadoraApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoRepository _repository;

    public VeiculosController(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        var lista = _repository.ObterTodos().Select(v => new
        {
            v.Id,
            tipo = v.GetType().Name,
            v.Placa,
            v.Modelo,
            anofabricacao = v.AnoFabricacao,
            descricao = v.Descricao(),
            diaria = v.CalcularDiaria()
        });

        return Ok(lista);
    }

    [HttpPost("carro")]
    public IActionResult CadastrarCarro([FromBody] Carro carro)
    {
        if (string.IsNullOrWhiteSpace(carro.Placa))
            return BadRequest("Informe a placa do carro.");

        if (string.IsNullOrWhiteSpace(carro.Modelo))
            return BadRequest("Informe o modelo do carro.");

        int anoLimite = DateTime.Today.Year + 1;
        if (carro.AnoFabricacao < 1900 || carro.AnoFabricacao > anoLimite)
            return BadRequest($"O ano de fabricação deve estar entre 1900 e {anoLimite}.");

        if (carro.NumeroPortas < 2 || carro.NumeroPortas > 5)
            return BadRequest("O carro deve ter entre 2 e 5 portas.");

        _repository.Adicionar(carro);
        return CreatedAtAction(nameof(Listar), carro);
    }

    [HttpGet("{id}/valor")]
    public IActionResult ObterValor(int id)
    {
        var veiculo = _repository.ObterPorId(id);
        if (veiculo == null)
            return NotFound("Veículo não encontrado.");

        var hoje = DateTime.Today;
        decimal diaria = veiculo.CalcularDiaria();
        int diasLocados = 0;
        if (veiculo.DataLocacao.HasValue)
        {
            var inicio = veiculo.DataLocacao.Value.Date;
            diasLocados = Math.Max(0, (hoje - inicio).Days);
        }

        return Ok(new
        {
            veiculo.Id,
            veiculo.Placa,
            veiculo.DataLocacao,
            dataDevolucaoPrevista = veiculo.DataLocacao?.AddDays(Veiculo.PrazoLocacaoDias),
            diaria,
            diasLocados,
            valorTotal = diasLocados * diaria
        });
    }
}
