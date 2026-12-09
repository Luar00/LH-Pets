using System.Data.SqlClient;
using System.Globalization;

namespace Projeto_Web_Lh_Pets_versao_1;

/// <summary>Consulta os clientes cadastrados no SQL Server.</summary>
public sealed class Banco
{
    private readonly string _connectionString;
    private readonly List<Clientes> lista = new();

    public Banco(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Vendas")
            ?? throw new InvalidOperationException(
                "A conexão com o SQL Server não foi configurada. Consulte o README.md.");
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException(
                "A conexão com o SQL Server não foi configurada. Consulte o README.md.");
        }
    }

    public async Task<List<Clientes>> GetListaAsync(CancellationToken cancellationToken = default)
    {
        lista.Clear();

        const string sql = """
            SELECT cpf_cnpj, nome, endereco, rg_ie, tipo, valor, valor_imposto, total
            FROM dbo.tblclientes
            ORDER BY nome;
            """;

        await using var conexao = new SqlConnection(_connectionString);
        await conexao.OpenAsync(cancellationToken);
        await using var comando = new SqlCommand(sql, conexao);
        await using var tabela = await comando.ExecuteReaderAsync(cancellationToken);

        while (await tabela.ReadAsync(cancellationToken))
        {
            lista.Add(new Clientes
            {
                CpfCnpj = tabela["cpf_cnpj"] as string ?? string.Empty,
                Nome = tabela["nome"] as string ?? string.Empty,
                Endereco = tabela["endereco"] as string ?? string.Empty,
                RgIe = tabela["rg_ie"] as string ?? string.Empty,
                Tipo = tabela["tipo"] as string ?? string.Empty,
                Valor = Convert.ToDecimal(tabela["valor"]),
                ValorImposto = Convert.ToDecimal(tabela["valor_imposto"]),
                Total = Convert.ToDecimal(tabela["total"])
            });
        }

        return lista;
    }

    public async Task<string> GetListaStringAsync(CancellationToken cancellationToken = default)
    {
        var clientes = await GetListaAsync(cancellationToken);
        var linhas = string.Join(Environment.NewLine, clientes.Select(cliente => $"""
            <tr>
                <td>{Encode(cliente.CpfCnpj)}</td>
                <td>{Encode(cliente.Nome)}</td>
                <td>{Encode(cliente.Endereco)}</td>
                <td>{Encode(cliente.RgIe)}</td>
                <td>{Encode(cliente.Tipo)}</td>
                <td>{Moeda(cliente.Valor)}</td>
                <td>{Moeda(cliente.ValorImposto)}</td>
                <td>{Moeda(cliente.Total)}</td>
            </tr>
            """));

        if (clientes.Count == 0)
        {
            linhas = "<tr><td colspan=\"8\">Nenhum cliente cadastrado.</td></tr>";
        }

        return $$"""
            <!doctype html>
            <html lang="pt-BR">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <title>Clientes | LH Pets</title>
                <style>
                    body{font:16px Arial,sans-serif;margin:2rem;background:#f5f7f3;color:#24302a}
                    h1{color:#286b42} .table-wrap{overflow-x:auto;background:white;border-radius:10px;padding:1rem}
                    table{border-collapse:collapse;width:100%;min-width:850px} th,td{padding:.8rem;text-align:left;border-bottom:1px solid #e4e9e5}
                    th{background:#286b42;color:white} a{color:#286b42}
                </style>
            </head>
            <body>
                <h1>Clientes cadastrados</h1>
                <p>Registros carregados do banco de dados <strong>vendas</strong>.</p>
                <div class="table-wrap"><table>
                    <thead><tr><th>CPF/CNPJ</th><th>Nome</th><th>Endereço</th><th>RG/IE</th><th>Tipo</th><th>Valor</th><th>Imposto</th><th>Total</th></tr></thead>
                    <tbody>{{linhas}}</tbody>
                </table></div>
                <p><a href="/index">Voltar para a página inicial</a></p>
            </body>
            </html>
            """;
    }

    private static string Encode(string? value) =>
        System.Net.WebUtility.HtmlEncode(value ?? string.Empty);

    private static string Moeda(decimal valor) =>
        valor.ToString("C", CultureInfo.GetCultureInfo("pt-BR"));
}
