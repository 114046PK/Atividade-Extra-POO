using LocadoraApi.Models;

namespace LocadoraApi.Repositories;

public class VeiculoRepository : IVeiculoRepository
{
    private int _proximoId = 3;
    private readonly Dictionary<int, Veiculo> _veiculos = new()
    {
        [1] = new Carro
        {
            Id = 1, Placa = "ABC1D23", Modelo = "Gol", AnoFabricacao = 2020,
            NumeroPortas = 4, DataLocacao = new DateTime(2026, 11, 16)
        },
        [2] = new Moto
        {
            Id = 2, Placa = "XYZ9K88", Modelo = "CG 160", AnoFabricacao = 2022,
            Cilindradas = 160
        }
    };

    public IEnumerable<Veiculo> ObterTodos()
    {
        lock (_veiculos)
        {
            return _veiculos.Values.ToList();
        }
    }

    public Veiculo? ObterPorId(int id)
    {
        lock (_veiculos)
        {
            return _veiculos.GetValueOrDefault(id);
        }
    }

    public void Adicionar(Veiculo veiculo)
    {
        lock (_veiculos)
        {
            veiculo.Id = _proximoId++;
            _veiculos.Add(veiculo.Id, veiculo);
        }
    }
}
