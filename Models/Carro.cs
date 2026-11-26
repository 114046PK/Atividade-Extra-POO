namespace LocadoraApi.Models;

public class Carro : Veiculo, IRastreavel
{
    public int NumeroPortas { get; set; }

    public override decimal CalcularDiaria()
    {
        return 150m;
    }

    public override string Descricao()
    {
        return $"Carro: {base.Descricao()}, {NumeroPortas} portas";
    }

    public string Rastrear()
    {
        return $"Carro de placa {Placa} localizado.";
    }
}
