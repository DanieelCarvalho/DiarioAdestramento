# 🐕 DiarioAdestramento

API REST em ASP.NET Core para registrar sessões de adestramento de cães, com clima do dia, estatísticas e autenticação por usuário. Projeto pessoal de estudo em C#/.NET.

> Projeto pessoal em desenvolvimento, feito pra aprender e aplicar boas práticas de arquitetura em .NET na prática, com um caso de uso real.

## Por que um diário de adestramento

A inspiração pra esse projeto veio de um manual de adestramento de cães de faro do Exército — que não é, nem de longe, o contexto aqui (o "cão de guerra" deu lugar ao seu cachorro de casa, treinando "senta" e "fica" em vez de detectar entorpecentes). Mas um princípio desse material se aplicou muito bem: **um adestramento que não é registrado com atenção não pode ser melhorado**.

O manual descreve que o condutor mantém um diário detalhado — o que foi trabalhado, onde, com que dificuldade o cão respondeu, o que atrapalhou a sessão. Não é burocracia por burocracia: é o que permite, depois, olhar pra trás e identificar padrões. Trazendo isso pro nosso caso:

- **Registrar com detalhe, não só "treinei hoje"**: o quê foi treinado, quanto tempo durou, que recompensa foi usada, como o cão respondeu (`Excelente`, `Bom`, `Demorado`) e observações do que aconteceu na sessão.
- **Dificuldades fazem parte do registro, não são motivo de constrangimento**: se o cão vai bem em "senta" mas trava toda vez em "fica", isso precisa aparecer no diário — é justamente aí que o adestramento precisa de mais atenção, não é algo pra esconder ou ignorar.
- **Estatística revela o que a memória não guarda**: o manual dá um exemplo direto — se um cão acerta 95% com uma substância e só 5% com outra, tem algo no método que precisa mudar. Da mesma forma, se as sessões registradas mostrarem que o tempo de resposta piora sistematicamente em determinada condição de clima, ou num determinado local, ou com um certo tipo de comando, isso é sinal de onde focar o esforço.
- **100% de acerto também é um dado importante**: o manual observa que um cão acertando sempre pode significar que o exercício parou de desafiar o suficiente, não que o treino está perfeito. Vale o mesmo aqui: se um comando está sempre "Excelente", talvez seja hora de aumentar a dificuldade (mais distração, ambiente novo, comando mais longo) em vez de repetir o que já está dominado.

É por isso que o projeto guarda o clima de cada sessão automaticamente, e é por isso que a ideia de gerar estatísticas (ver [Roadmap](#roadmap)) não é um extra decorativo — é o próprio motivo de existir um diário estruturado em banco de dados, em vez de um caderno: permitir, mais pra frente, cruzar esses dados e enxergar padrões que a memória sozinha não conseguiria perceber sessão após sessão.

## O que o projeto faz

- Cada adestrador cria sua conta e vê **apenas os seus dados** (autenticação com Bearer token)
- Cadastra cachorros (com foto) e locais de treino (com latitude/longitude)
- Registra sessões de treino: data, horários, o que foi treinado, recompensa e tempo de resposta
- Busca automaticamente o clima histórico (temperatura, condição, vento, precipitação) do **meio** da sessão, nas coordenadas do local, via [Open-Meteo](https://open-meteo.com/); se o serviço falhar, a sessão é salva sem clima
- Gera estatísticas por clima, por local e por evolução de comando

> O clima registrado é o do lugar (as condições ao ar livre nas coordenadas do local). Em locais fechados, ele não representa a temperatura interna.

## Stack técnica

- ASP.NET Core Web API (.NET 10) com repositório, service e controller
- Entity Framework Core + **PostgreSQL**
- ASP.NET Core Identity (token Bearer nativo)
- Open-Meteo Historical Weather API
- Swagger
- Docker, Docker Compose e GitHub Actions

## Como rodar (a forma mais rápida: Docker)

Você só precisa do [Docker](https://docs.docker.com/get-docker/) instalado.

```bash
git clone https://github.com/DanieelCarvalho/DiarioAdestramento.git
cd DiarioAdestramento
docker compose up
```

O Compose baixa a imagem publicada ([`daniellcarvalho/diario-adestramento`](https://hub.docker.com/r/daniellcarvalho/diario-adestramento)) e o PostgreSQL, cria o banco e aplica as migrations sozinho. Depois abra o Swagger em **http://localhost:8080/swagger**.

- Para parar e apagar os dados de teste: `docker compose down -v`
- Para construir a imagem a partir do código-fonte em vez de baixá-la: `docker compose up --build`
- A senha do banco no Compose (`postgres`) é só para teste local. Para trocá-la: `POSTGRES_PASSWORD=outra docker compose up`

> A imagem é construída e publicada automaticamente pelo GitHub Actions a cada push na `main`.

## Como usar a API

1. No Swagger, crie um usuário em `POST /register` (senha com no mínimo 6 caracteres, com maiúscula, minúscula, número e símbolo).
2. Faça `POST /login` e copie o `accessToken`.
3. Clique em **Authorize** e informe `Bearer SEU_TOKEN`.
4. Cadastre um cachorro, um local e registre uma sessão.

## Endpoints principais

| Recurso | Rotas |
|---|---|
| Conta | `POST /register`, `POST /login`, `POST /refresh` |
| Cachorros | `GET/POST /api/cachorro`, `GET /api/cachorro/pagination`, `GET/PUT/DELETE /api/cachorro/{id}` |
| Foto | `PUT/GET/DELETE /api/cachorro/{id}/foto` (JPG, PNG ou WebP, até 2 MB) |
| Locais | `GET/POST /api/local`, `GET /api/local/pagination`, `GET/PUT/DELETE /api/local/{id}` |
| Sessões | `GET/POST /api/sessaotreino`, `GET/PUT/DELETE /api/sessaotreino/{id}`, `GET /api/cachorro/{id}/sessoes` |
| Estatísticas | `GET /api/estatistica/cachorro/{id}/clima`, `/local`, `/comando/{comando}` |

Todas as rotas, exceto as de conta, exigem token.

## Erros

Todos os erros seguem um formato único:

```json
{
  "erro": "ValidacaoInvalida",
  "mensagem": "Dados inválidos",
  "detalhes": [{ "campo": "nome", "regra": "obrigatorio" }]
}
```

| Status | Quando |
|---|---|
| 400 | Dados inválidos |
| 404 | Não encontrado (ou pertence a outro usuário) |
| 409 | Conflito: cachorros e locais com sessões não podem ser excluídos |
| 422 | Regra de negócio violada |
| 500 | Erro interno (sem detalhes técnicos na resposta) |

## Desenvolvimento local (API fora do Docker)

Pré-requisitos: SDK do .NET 10, Docker (para o banco) e a ferramenta `dotnet-ef`.

```bash
git clone https://github.com/DanieelCarvalho/DiarioAdestramento.git
cd DiarioAdestramento/DiarioAdestramento

# banco de dados
docker run --name pg-diario -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=SUA_SENHA \
  -e POSTGRES_DB=diarioadestramento -p 5432:5432 -v pgdata-diario:/var/lib/postgresql/data -d postgres:17

# connection string (fica fora do repositório)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=diarioadestramento;Username=postgres;Password=SUA_SENHA"

dotnet ef database update
dotnet run
```

O Swagger fica em `http://localhost:5268/swagger`. A connection string fica em *user-secrets* no desenvolvimento e em variável de ambiente (`ConnectionStrings__DefaultConnection`) em produção, nunca em arquivo versionado.

## Estrutura

```
Controllers/   → recebem a requisição HTTP
Services/      → regras de negócio (lançam exceções tipadas)
Repositories/  → acesso ao banco (EF Core)
Models/        → entidades
DTOs/          → contratos de entrada e saída
Middlewares/   → tratamento centralizado de erros
```

## Segurança

- O dono dos dados vem sempre do token, nunca do corpo da requisição.
- Acessar dado de outro usuário responde 404, igual a "não existe".
- Fotos limitadas a 2 MB, com o tipo verificado pelo conteúdo do arquivo.

## Roadmap

- [x] Autenticação e isolamento por adestrador
- [x] Foto do cachorro
- [x] Estatísticas por clima, local e comando
- [x] Tratamento de erros centralizado
- [x] Docker, Compose e publicação automática da imagem
- [ ] Banco na nuvem e hospedagem
- [ ] Testes automatizados
- [ ] Interface web
- [ ] Perfil de Tutor (acesso somente leitura por convite)
- [ ] Relatórios