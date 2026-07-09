# HTTPQuery

Este projeto é uma demonstração simples de uma aplicação ASP.NET Core no .NET 10 que utiliza um verbo HTTP personalizado chamado QUERY.

## Objetivo

O exemplo mostra como registrar e responder a uma requisição com o método HTTP `QUERY` em um controller ASP.NET Core, aproveitando o suporte do .NET 10 para verbos personalizados.

## Estrutura do projeto

- `HTTPQuery/Program.cs` — configuração da aplicação e registro dos controllers.
- `HTTPQuery/Controllers/WeatherForecastController.cs` — controller com o endpoint `QUERY`.
- `HTTPQuery/HTTPQuery.http` — exemplos de requisições para uso com o Visual Studio Code REST Client.

## Requisitos

- .NET 10 SDK
- Visual Studio 2022 ou VS Code com a extensão C#
- Opcional: Docker, caso queira executar o projeto em container

## Executando o projeto

Na raiz do repositório, execute:

```bash
dotnet run --project HTTPQuery/HTTPQuery.csproj
```

A aplicação iniciará em uma porta local, normalmente `http://localhost:5281`.

## Exemplo de requisição

### Usando curl

```bash
curl -X QUERY http://localhost:5281/weatherforecast/
```

### Usando PowerShell

```powershell
Invoke-WebRequest -Method QUERY -Uri http://localhost:5281/weatherforecast/
```

## Suporte ao .NET 10 e ao método HTTP QUERY

No .NET 10, o ASP.NET Core permite mapear verbos HTTP personalizados usando o atributo `AcceptVerbs` em controllers. No exemplo, o endpoint é definido assim:

```csharp
[AcceptVerbs("QUERY")]
public IEnumerable<WeatherForecast> Query()
```

Isso demonstra que é possível criar endpoints com métodos não tradicionais, como `QUERY`, sem depender apenas de `GET`, `POST`, `PUT` e `DELETE`.

## Observações

- O projeto usa o framework `net10.0`.
- O exemplo é intencionalmente simples e foi criado para fins de estudo e demonstração.
- O verbo `QUERY` pode ser útil em cenários de integração onde você quer expor uma operação específica com um nome semântico próprio.

## Próximos passos

- Adicionar documentação OpenAPI/Swagger.
- Implementar autenticação e autorização.
- Criar testes para o endpoint personalizado.
