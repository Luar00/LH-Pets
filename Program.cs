var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Content("""
    <!doctype html>
    <html lang="pt-BR">
    <head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>LH Pets</title></head>
    <body style="font:16px Arial,sans-serif;max-width:760px;margin:4rem auto;padding:0 1rem;color:#24302a">
        <h1>LH Pets - Protótipo 1</h1>
        <p>Projeto de demonstração das rotas do sistema.</p>
        <ul><li><a href="/index">Abrir página do projeto</a></li><li><a href="/listaClientes">Consultar clientes</a></li></ul>
    </body>
    </html>
    """, "text/html; charset=utf-8"));

app.MapGet("/index", (IWebHostEnvironment environment) =>
{
    var caminho = Path.Combine(environment.WebRootPath, "index.html");
    return Results.File(caminho, "text/html; charset=utf-8");
});

app.MapGet("/listaClientes", async (IConfiguration configuration, CancellationToken cancellationToken) =>
{
    try
    {
        var banco = new Banco(configuration);
        var html = await banco.GetListaStringAsync(cancellationToken);
        return (IResult)Results.Content(html, "text/html; charset=utf-8");
    }
    catch (InvalidOperationException)
    {
        return (IResult)Results.Problem(
            "A conexão com o banco ainda não foi configurada. Siga o passo a passo do README.md.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (System.Data.SqlClient.SqlException)
    {
        return (IResult)Results.Problem(
            "Não foi possível acessar o banco 'vendas'. Confira se o SQL Server está ativo e se a conexão está correta.",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.Run();
