# Diário de Bordo - Higor (Integrante 4 - Clientes)

## Dia 30 de Novembro

- Criação do `Cliente.cs` (models), com a lista `Propostas` (lado "um" do 1:N)
- Criação do `IClienteRepository.cs` e do `ClienteRepository.cs` (acesso ao banco com async/await)
- Criação do `IClienteService.cs` e do `ClienteService.cs` (regras de negócio)
- Criação do `ClientesController.cs` com o CRUD (listar, buscar, cadastrar, atualizar, excluir)
- No `AppDbContext.cs`: `DbSet<Cliente>`, índice único no CPF e relacionamento 1:N com `PropostaVenda` (`Restrict`), usando o `ClienteId` que o Felipe Moura já criou na proposta
- No `Program.cs`: registro do Repository e do Service com `AddScoped`
- Criação do `Clientes.http` com os testes de cada endpoint
- Migration `AdicionaClientes`

---

# Material de estudo para a apresentação

## 1. O caminho de uma requisição

```
Swagger -> ClientesController -> IClienteService / ClienteService
        -> IClienteRepository / ClienteRepository -> AppDbContext -> PostgreSQL
```

| Camada | Arquivo | O que faz |
| --- | --- | --- |
| Controller | `ClientesController.cs` | Recebe o HTTP e devolve o código de status (200, 201, 204, 400, 404) |
| Service | `ClienteService.cs` | Aplica as regras de negócio (CPF com 11 números, CPF único, cliente com propostas não é excluído) |
| Repository | `ClienteRepository.cs` | Busca e grava no banco usando o `AppDbContext` |
| AppDbContext | `AppDbContext.cs` | É o EF Core: transforma o C# em SQL |
| Banco | PostgreSQL (Docker) | Guarda os dados |

A resposta faz o caminho de volta.

## 2. Injeção de dependência

No `Program.cs`:

```csharp
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
```

Quer dizer: "quando alguém pedir um `IClienteService`, entregue um `ClienteService`".

- O `ClientesController` pede um `IClienteService`
- O `ClienteService` pede um `IClienteRepository`
- O `ClienteRepository` pede o `AppDbContext`

Ninguém usa `new`: o ASP.NET monta essa corrente sozinho a cada requisição.
`AddScoped` = um objeto por requisição, igual ao `AppDbContext`.

## 3. Os endpoints, passo a passo

### GET /api/clientes (listar)
Controller -> `_service.ListarAsync()` -> `_repository.ListarAsync()` -> `ToListAsync()` (SELECT). Devolve **200**.

### GET /api/clientes/{id} (buscar um)
1. Controller -> Service -> Repository, que faz `Include(c => c.Propostas)` + `FirstOrDefaultAsync(c => c.Id == id)`.
2. O `Include` faz o JOIN e traz o histórico de propostas do cliente (RF04).
3. Achou: **200**. Veio `null`: **404**.

### POST /api/clientes (cadastrar)
1. O JSON do corpo vira um objeto `Cliente`.
2. O `[ApiController]` confere os `[Required]` (Nome e CPF). Se falhar, devolve **400** sozinho.
3. O Service deixa o CPF só com números e valida as regras. Se alguma falhar, lança `RegraDeNegocioException`.
4. Tudo certo: zera o `Id` (quem gera é o banco), `AddAsync` e `SaveChangesAsync` (só aí o INSERT vai pro banco).
5. Devolve **201 Created**, com o `CreatedAtAction` colocando o endereço do novo cliente no cabeçalho `Location`.
6. Se veio a exceção: o `catch` devolve **400** com a mensagem.

### PUT /api/clientes/{id} (atualizar)
1. O Service busca o cliente. Não achou: **404**.
2. Valida as regras. O CPF é conferido ignorando o próprio cliente (`idIgnorado`).
3. Copia os campos para o cliente que veio do banco e chama `SaveChangesAsync`. O EF compara com o que tinha antes (change tracking) e faz o UPDATE.
4. Devolve **204**. Regra quebrada: **400**.

### DELETE /api/clientes/{id} (excluir)
1. O Service busca o cliente (já com as propostas). Não achou: **404**.
2. Se `cliente.Propostas.Any()`: lança `RegraDeNegocioException` e o Controller devolve **400**.
3. Senão, `Remove` + `SaveChangesAsync` (DELETE). Devolve **204**.

## 4. Relacionamento 1:N (Cliente -> Propostas)

- O `Cliente` tem `ICollection<PropostaVenda> Propostas` (o lado "um").
- A `PropostaVenda` tem o `ClienteId` (o lado "muitos"), que vira a chave estrangeira.
- No `AppDbContext`: `HasMany(c => c.Propostas).WithOne().HasForeignKey(p => p.ClienteId)`. O `WithOne()` fica vazio porque a proposta não tem uma propriedade `Cliente`; a ligação existe só pelo Id.
- Por padrão o EF não traz os dados relacionados. O `.Include(c => c.Propostas)` manda fazer o JOIN e preencher o histórico.
- `OnDelete(Restrict)`: o banco não deixa apagar um cliente que tem propostas (garantia final da regra do Service).

## 5. Regras de negócio (ficam no Service)

| Regra | Onde | Resposta |
| --- | --- | --- |
| CPF com 11 números | `ValidarRegrasAsync` | 400 |
| CPF não pode repetir (RN01) | `ValidarRegrasAsync` + índice único no banco | 400 |
| Cliente com propostas não pode ser excluído | `RemoverAsync` + `Restrict` no banco | 400 |

O CPF é gravado só com números (`SomenteNumeros`). Assim, "123.456.789-09" e "12345678909" são tratados como o mesmo CPF.
Não conferimos os dígitos verificadores, pois o PDF só pede para validar CPF repetido.

## 6. Perguntas que o professor pode fazer

**Por que o CPF é validado no Service e também tem índice único no banco?** O Service dá uma mensagem amigável (400). O índice é a garantia final, caso duas requisições cheguem ao mesmo tempo.

**Para que serve o `idIgnorado`?** No PUT, o próprio cliente já tem aquele CPF. Sem ignorá-lo, ele "conflitaria com ele mesmo".

**Qual a diferença entre Service e Repository?** O Service decide **se pode** (regra). O Repository sabe **como** buscar e gravar (banco).

**Como o 1:N foi feito?** O `Cliente` tem a lista de propostas e a `PropostaVenda` tem o `ClienteId` (chave estrangeira). O `AppDbContext` declara isso com `HasMany...WithOne...HasForeignKey`.

**O que faz o `Include`?** É o JOIN do EF Core. Sem ele, a lista `Propostas` viria vazia.

**Por que o `Veiculo.Propostas` tem `[JsonIgnore]` e o `Cliente.Propostas` não?** No cliente o histórico de propostas é um requisito (RF04), então precisa aparecer no JSON. No veículo, a lista não é pedida e o `JsonIgnore` evita devolver dados demais.

**O que acontece se esquecer o `SaveChangesAsync`?** O `Add` e o `Remove` só anotam a mudança. Sem o `SaveChanges`, nada vai pro banco, mesmo a API respondendo 201.

**O cliente pode mandar o `Id` no POST?** Pode mandar, mas não adianta: o Service zera o `Id` antes de salvar.

**Por que async/await?** Enquanto espera o banco, a thread fica livre para atender outra requisição.

**Como o PUT atualiza sem chamar `Update`?** O cliente foi carregado do banco, então o EF já acompanha o objeto. Ao mudar uma propriedade e chamar `SaveChangesAsync`, ele percebe a diferença e gera o UPDATE.

## 7. Comandos para rodar a minha parte

```bash
cd ApexDrive
docker compose up -d
git pull
dotnet ef migrations add AdicionaClientes
dotnet ef database update
dotnet run
```

A migration cria a tabela `Clientes` e liga `Propostas.ClienteId` a ela. Se o banco tiver propostas de teste, apagá-las antes (a chave estrangeira não aceita cliente inexistente). Combinar com o grupo para não gerar duas migrations ao mesmo tempo (conflito no `AppDbContextModelSnapshot.cs`).
