# Diário de Bordo - Felipe Moura (Integrante 5 - Propostas)

## Dia 29 de Novembro

- Criação do `PropostaVenda.cs` (models)
- Criação do `ICalculadoraJurosService.cs` e do `CalculadoraJurosService.cs` (cálculo da parcela)
- Criação do `IPropostaRepository.cs` e do `PropostaRepository.cs` (acesso ao banco com async/await)
- Criação do `IPropostaService.cs` e do `PropostaService.cs` (regras de negócio)
- Criação do `PropostasController.cs` (listar, buscar, registrar e aprovar)
- No `Veiculo.cs`: liberei o lado do Integrante 5, com a lista `Propostas` (com `[JsonIgnore]`)
- No `AppDbContext.cs`: `DbSet<PropostaVenda>`, relacionamento 1:N com Veículo (`Restrict`) e precisão dos valores em dinheiro
- No `Program.cs`: calculadora com `AddTransient`, Repository e Service com `AddScoped`
- Migration `AdicionaPropostasVenda`, aplicada no banco com `dotnet ef database update`
- Testes no Swagger: registro de proposta, carro passando para "Vendido" depois da aprovação, recusa de aprovar a mesma proposta de novo e recusa de veículo inexistente
- Merge com o trabalho do João, resolvendo um conflito no `AppDbContext.cs`

## Dia 30 de Novembro

- Merge com a atualização do João, resolvendo outro conflito no `AppDbContext.cs`: mantive os `DbSet` na forma nova dele e o meu `DbSet` de Propostas
- Build do projeto sem erros depois do merge

---

# Material de estudo para a apresentação

## 1. O caminho de uma requisição

```
Swagger -> PropostasController -> IPropostaService / PropostaService
        -> IPropostaRepository / PropostaRepository -> AppDbContext -> PostgreSQL

O PropostaService também usa: ICalculadoraJurosService / CalculadoraJurosService
```

| Camada | Arquivo | O que faz |
| --- | --- | --- |
| Controller | `PropostasController.cs` | Recebe o HTTP e devolve o código de status |
| Service | `PropostaService.cs` | Aplica as regras de negócio |
| Calculadora | `CalculadoraJurosService.cs` | Calcula a parcela. Não acessa o banco |
| Repository | `PropostaRepository.cs` | Busca e grava no banco |
| AppDbContext | `AppDbContext.cs` | É o EF Core: liga as classes C# às tabelas |
| Banco | PostgreSQL (Docker) | Guarda os dados |

A resposta faz o caminho de volta.

## 2. Injeção de dependência

No `Program.cs`:

```csharp
builder.Services.AddTransient<ICalculadoraJurosService, CalculadoraJurosService>();
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();
builder.Services.AddScoped<IPropostaService, PropostaService>();
```

Cada classe pede no construtor o que precisa, e o ASP.NET cria e entrega. Eu não uso `new` para criar essas classes.

- **`AddTransient`:** cria um objeto novo cada vez que alguém pede. A calculadora não guarda informação entre os usos.
- **`AddScoped`:** um objeto por requisição. O `AppDbContext` também é Scoped, então o Repository e o Service acompanham ele.
- **Interface:** quem usa a classe conhece só o contrato. Para trocar a implementação, muda o registro no `Program.cs`.

## 3. A entidade PropostaVenda

| Propriedade | Para que serve |
| --- | --- |
| `Id` | Chave primária, gerada pelo banco |
| `ClienteId` | Cliente da proposta. Ainda é só um número, sem chave estrangeira |
| `VeiculoId` e `Veiculo` | Chave estrangeira e navegação para o carro |
| `ValorProposta` e `ValorEntrada` | Valores da negociação |
| `QuantidadeParcelas` | De 1 a 60 |
| `ValorParcela` | Calculado pela API |
| `Status` | `"Pendente"` ou `"Aprovada"` |
| `DataProposta` | Quando foi registrada |
| `DataAprovacao` | Fica `null` até a aprovação |

## 4. Cálculo da parcela (Tabela Price)

Na Tabela Price, todas as parcelas têm o mesmo valor.

```
valor financiado = valor da proposta - entrada
fator = (1 + taxa) elevado à quantidade de parcelas
parcela = valor financiado * taxa * fator / (fator - 1)
```

- Taxa usada: **1,5% ao mês** (`0.015m`). Limite: **60 parcelas**. São valores de exemplo, a confirmar com o grupo.
- Exemplo: 130.000 - 30.000 = 100.000 financiados. Em 48 vezes, a parcela é **2.937,50**.
- Uso `decimal` porque é o tipo adequado para dinheiro.
- No final, arredondo para 2 casas (centavos).

## 5. Os endpoints, passo a passo

### GET /api/propostas (listar)
Controller -> Service -> Repository, que usa `Include(p => p.Veiculo)` para trazer o carro junto. Devolve **200**.

### GET /api/propostas/{id} (buscar uma)
Achou: **200**. Não achou: **404**.

### POST /api/propostas (registrar)
1. O JSON vira um objeto `PropostaVenda`.
2. O `[ApiController]` confere o `[Range]` das parcelas. Se falhar, devolve **400** sozinho.
3. O Service confere o cliente, o valor, a entrada, se o carro existe e se está `"Disponivel"`.
4. A calculadora calcula a parcela.
5. O Service define `Id`, `Status = "Pendente"` e as datas. Quem define esses campos é a API.
6. O Repository faz `AddAsync` e `SaveChangesAsync`.
7. Devolve **201 Created**. Regra quebrada: **400** com a mensagem.

Registrar a proposta **não** vende nem reserva o carro.

### POST /api/propostas/{id}/aprovar (aprovar e dar baixa)
1. O Service busca a proposta com o carro. Não achou: **404**.
2. Só aprova se a proposta estiver `"Pendente"`. Senão: **400**.
3. Só aprova se o carro estiver `"Disponivel"`. Senão: **400**.
4. A proposta vira `"Aprovada"` e recebe a `DataAprovacao`.
5. **Baixa de estoque:** o carro vira `"Vendido"`. Cada carro cadastrado é uma unidade.
6. Um único `SaveChangesAsync` grava as duas mudanças. Por padrão ele usa uma transação: grava as duas ou nenhuma.
7. Devolve **204 No Content**.

## 6. Relacionamento 1:N (Veículo -> Propostas)

```csharp
modelBuilder.Entity<PropostaVenda>()
    .HasOne(p => p.Veiculo)
    .WithMany(v => v.Propostas)
    .HasForeignKey(p => p.VeiculoId)
    .OnDelete(DeleteBehavior.Restrict);
```

- Um veículo pode ter várias propostas. Cada proposta é de um veículo.
- `Restrict`: o banco não deixa apagar um carro que tem proposta.
- `[JsonIgnore]` na lista do `Veiculo`: a lista não entra nem sai no JSON. Assim ninguém envia uma proposta já aprovada junto no cadastro do carro.
- `HasPrecision(18, 2)`: os valores em dinheiro têm até 18 dígitos, com 2 casas decimais.

## 7. Relação com o código dos colegas

| Módulo | Relação com o meu |
| --- | --- |
| Veículos (Thiago) | Consulto o carro e mudo o `Status` para `"Vendido"`. Segui a mesma organização em camadas |
| Marcas (Felipe Santos) | Ligação indireta: Marca -> Veículo -> Proposta |
| Opcionais (João) | Não tem regra em comum. Dividimos o `AppDbContext` e o `Program.cs` |
| Clientes (Higor) | Falta integrar. Hoje só confiro se o `ClienteId` é maior que zero |

## 8. Regras de negócio

| Regra | Onde | Resposta |
| --- | --- | --- |
| Cliente informado | `RegistrarAsync` | 400 |
| Valor maior que zero | `RegistrarAsync` | 400 |
| Entrada não negativa e menor que o valor | `RegistrarAsync` | 400 |
| Carro precisa existir e estar disponível | `RegistrarAsync` | 400 |
| Parcelas entre 1 e 60 | `[Range]` e calculadora | 400 |
| Só aprova proposta pendente | `AprovarAsync` | 400 |
| Não aprova se o carro não estiver disponível | `AprovarAsync` | 400 |

## 9. Perguntas que o professor pode fazer

**Por que a calculadora é Transient?** Ela é leve e não guarda estado.

**Onde acontece a baixa de estoque?** No `AprovarAsync`, quando o `Status` do carro vira `"Vendido"`.

**Como atualiza sem chamar `Update`?** A proposta e o carro foram carregados do banco, então o EF acompanha os objetos (change tracking) e gera o UPDATE no `SaveChangesAsync`.

**O que acontece se esquecer o `SaveChangesAsync`?** Nada é gravado.

**Por que async/await?** Enquanto espera o banco, a thread fica livre para atender outra requisição.

**Por que `DateTime.UtcNow`?** O Npgsql exige data em UTC para colunas `timestamp with time zone`.

**Dá para vender o mesmo carro duas vezes?** O Service recusa se o carro já estiver vendido. Duas aprovações exatamente ao mesmo tempo ainda poderiam passar, porque não há controle de concorrência.

## 10. O que ainda falta

- Integrar com a classe `Cliente` (nova migration)
- Controle de concorrência na aprovação
- Confirmar a taxa de juros e o limite de parcelas

## 11. Comandos para rodar a minha parte

A migration já foi criada. Quem baixar o projeto só precisa aplicar:

```bash
cd ApexDrive
docker compose up -d
git pull
dotnet ef database update
dotnet run
```
