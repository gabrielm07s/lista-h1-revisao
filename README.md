# API de catálogo de jogos

Atividade de revisão da disciplina de Construção de APIs. API REST para cadastrar, consultar, atualizar e excluir jogos de uma loja, feita em cima do projeto-base do professor (.NET 8, SQLite, Dapper e Swagger), seguindo DDD e Repository Pattern.

## Estrutura

| Projeto | O que tem |
|---|---|
| `Uniaraxa.Domain` | Entidade `Jogo` e as interfaces `IJogoRepository` e `IJogoService` |
| `Uniaraxa.Infra` | `DatabaseInitializer` (cria a tabela `Jogo`) e `JogoRepository` com Dapper |
| `Uniaraxa.Service` | `JogoService`, onde ficam as regras de negócio e validações |
| `Uniaraxa.API` | `JogosController` e o registro das dependências no `Program.cs` |

## Como rodar

Precisa do SDK do .NET 8.

```bash
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet build --no-restore
dotnet run --project Uniaraxa.API --no-restore
```

- Swagger: http://localhost:5080/swagger
- Health check: http://localhost:5080/health

A tabela `Jogo` é criada sozinha quando a API sobe. O banco fica em `Uniaraxa.API/prova.db` (não vai pro Git). Para começar do zero, é só parar a API e apagar esse arquivo.

## Entidade Jogo

| Campo | Tipo | Observação |
|---|---|---|
| Id | int | Gerado pelo banco |
| Titulo | string | Obrigatório e único |
| Genero | string | Obrigatório |
| AnoLancamento | int | Entre 1950 e o ano que vem |
| Desenvolvedora | string | Obrigatório |
| Preco | decimal | Não pode ser negativo (jogo gratuito = 0) |
| Ativo | bool | Se está disponível no catálogo |

## Endpoints

| Verbo | Rota | Descrição | Respostas |
|---|---|---|---|
| GET | `/api/jogos` | Lista todos | 200 |
| GET | `/api/jogos/{id}` | Busca pelo ID | 200, 404 |
| POST | `/api/jogos` | Cadastra | 201, 400, 409 |
| PUT | `/api/jogos/{id}` | Atualiza | 204, 400, 404, 409 |
| DELETE | `/api/jogos/{id}` | Exclui | 204, 404 |
| GET | `/api/jogos/genero/{genero}` | Filtra por gênero | 200 |
| GET | `/api/jogos/ativos` | Lista só os ativos | 200 |
| GET | `/api/jogos/preco?minimo=&maximo=` | Filtra por faixa de preço | 200, 400 |

O enunciado fala em consultas por gênero, situação e faixa de preço, então a terceira consulta adicional é a de preço. Os dois parâmetros são opcionais.

Exemplo de corpo para POST e PUT:

```json
{
  "titulo": "Gran Turismo 7",
  "genero": "Corrida",
  "anoLancamento": 2022,
  "desenvolvedora": "Polyphony Digital",
  "preco": 249.90,
  "ativo": true
}
```

Os erros voltam no formato `{ "mensagem": "..." }`.

## Regras de negócio

Ficam no `JogoService` e valem para cadastro e atualização.

- **RN01:** não pode ter dois jogos com o mesmo título. A comparação ignora maiúsculas/minúsculas e espaços nas pontas. Na atualização o próprio registro não conta, então dá pra salvar o jogo mantendo o mesmo título. Se repetir, a API devolve 409. A tabela também tem `UNIQUE` no título como garantia extra.
- Título, gênero e desenvolvedora são obrigatórios (400).
- Preço negativo e ano de lançamento fora da faixa dão 400.
- Na consulta por preço, valores negativos ou mínimo maior que o máximo dão 400.

## Testes

Em `Postman/Jogos.postman_collection.json` tem uma coleção com todas as rotas, incluindo os casos de erro (título repetido, título vazio, faixa de preço invertida, ID que não existe). É só importar no Postman com a API rodando.

O script `Banco/criar_banco.sql` cria a tabela e insere os quatro jogos de exemplo do enunciado, caso queira popular o banco direto.

Resultado dos testes que fiz:

| Caso | Esperado | Obtido |
|---|---|---|
| Cadastrar jogo válido | 201 | 201 |
| Cadastrar "minecraft" com "Minecraft" já salvo | 409 | 409 |
| Cadastrar sem título | 400 | 400 |
| Buscar ID inexistente | 404 | 404 |
| Gênero "corrida" (minúsculo) | acha "Corrida" | ok |
| Listar ativos | só os ativos | ok |
| Preço entre 50 e 300 | 2 jogos | ok |
| Preço com mínimo > máximo | 400 | 400 |
| Atualizar mantendo o próprio título | 204 | 204 |
| Atualizar com título de outro jogo | 409 | 409 |
| Atualizar ID inexistente | 404 | 404 |
| Excluir e excluir de novo | 204, depois 404 | 204, 404 |
