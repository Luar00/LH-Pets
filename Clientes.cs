namespace Projeto_Web_Lh_Pets_versao_1;

/// <summary>Representa um cliente armazenado em dbo.tblclientes.</summary>
public sealed class Clientes
{
    public string CpfCnpj { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string RgIe { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal ValorImposto { get; set; }
    public decimal Total { get; set; }
}
