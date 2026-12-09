# LH Pets — Protótipo 1

Projeto de back-end em ASP.NET Core baseado no material da atividade. Ele exibe a página inicial, serve o `index.html` fornecido e consulta os clientes cadastrados no SQL Server.

## Rotas

- `/` — tela inicial “LH Pets - Protótipo 1”.
- `/index` — abre a página `wwwroot/index.html` enviada junto com o projeto.
- `/listaClientes` — consulta `dbo.tblclientes` no banco `vendas` e apresenta os registros em uma tabela HTML.

## Preparar o SQL Server

1. Instale o SQL Server e o SQL Server Management Studio (SSMS), conforme os tutoriais da atividade. Durante a instalação, confirme o nome da instância. O exemplo abaixo usa `SQLEXPRESS`.
2. No SSMS, conecte-se à instância e abra `vendas.sql` deste projeto. Execute o script; ele cria o banco `vendas`, a tabela `tblclientes` e seis clientes de exemplo. É seguro executar o script novamente: os clientes de exemplo não são duplicados.
3. Configure a conexão no terminal antes de iniciar a aplicação. No PowerShell, usando a instância e credenciais do tutorial:

   ```powershell
   $env:ConnectionStrings__Vendas = "Server=localhost\SQLEXPRESS;Database=vendas;User ID=sa;Password=SUA_SENHA;TrustServerCertificate=True"
   ```

   Troque `SUA_SENHA` pela senha definida para o SQL Server e ajuste a instância, se necessário. A senha fica apenas na variável de ambiente e não é gravada nos arquivos do projeto.

## Executar

Com o .NET 8 SDK instalado, abra um terminal nesta pasta e rode:

```bash
dotnet restore
dotnet run
```

Use o endereço local mostrado no terminal (normalmente `http://localhost:5000` ou `https://localhost:7000`) e acrescente `/`, `/index` ou `/listaClientes`.

Se a lista não carregar, confirme que o serviço do SQL Server está iniciado, que o script foi executado na mesma instância indicada na conexão e que o login SQL está habilitado. A aplicação retorna uma mensagem de serviço indisponível se o banco não estiver acessível; as outras rotas continuam disponíveis.

## Estrutura

- `Program.cs` — configuração da aplicação e das três rotas.
- `Banco.cs` — conexão, atributo de lista de clientes e consulta ao banco.
- `Clientes.cs` — modelo que representa cada registro retornado.
- `vendas.sql` — criação idempotente do banco, tabela e dados de demonstração.
- `wwwroot/index.html` — página inicial fornecida para a atividade.
