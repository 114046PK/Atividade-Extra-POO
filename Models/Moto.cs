namespace LocadoraApi.Models;

public class Moto : Veiculo
{
    public int Cilindradas { get; set; }

    public override decimal CalcularDiaria()
    {
        return 80m;
    }

    public override string Descricao()
    {
        return $"Moto: {base.Descricao()}, {Cilindradas} cilindradas";
    }
}
