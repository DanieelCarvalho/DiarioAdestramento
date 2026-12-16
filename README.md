# 🐾 Diário de Adestramento

API em .NET para registrar sessões de adestramento canino — o que foi treinado, quanto tempo durou, onde aconteceu e qual era o clima no início e no fim do treino (buscado automaticamente).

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

- Cadastra cachorros (com foto) e locais de treino (com latitude/longitude)
- Registra sessões de treino: data, horários, o que foi treinado, recompensa e tempo de resposta
- Busca automaticamente o clima histórico (temperatura, condição, vento, precipitação) do **meio** da sessão, via [Open-Meteo](https://open-meteo.com/); se o serviço falhar, a sessão é salva sem clima
- Gera estatísticas por clima, por local e por evolução de comando
- Cada adestrador só enxerga os próprios dados (autenticação com Bearer token)

## Stack técnica

- ASP.NET Core Web API (.NET 8) com repositório, service e controller
- Entity Framework Core + **PostgreSQL**
- ASP.NET Core Identity (token Bearer nativo)
- Open-Meteo Historical Weather API
- Swagger

## Como rodar localmente

Pré-requisitos: .NET SDK 8, Docker e a ferramenta `dotnet-ef`.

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

O Swagger fica em `http://localhost:5268/swagger`. Crie um usuário em `POST /register`, faça `POST /login` e use
o `accessToken` no botão **Authorize** como `Bearer SEU_TOKEN`.

## Endpoints principais

| Recurso | Rotas |
|---|---|
| Conta | `POST /register`, `POST /login`, `POST /refresh` |
| Cachorros | `GET/POST /api/cachorro`, `GET /api/cachorro/pagination`, `GET/PUT/DELETE /api/cachorro/{id}` |
| Foto | `PUT/GET/DELETE /api/cachorro/{id}/foto` (JPG, PNG ou WebP, até 2 MB) |
| Locais | `GET/POST /api/local`, `GET /api/local/pagination`, `GET/PUT/DELETE /api/local/{id}` |
| Sessões | `GET/POST /api/sessaotreino`, `GET/PUT/DELETE /api/sessaotreino/{id}`, `GET /api/cachorro/{id}/sessoes` |
| Estatísticas | `GET /api/estatistica/cachorro/{id}/clima`, `/local`, `/comando/{comando}` |

Erros seguem um formato único: `{ "erro", "mensagem", "detalhes": [{ "campo", "regra" }] }`.
Cachorros e locais com sessões não podem ser excluídos (409).

## Roadmap

- [x] Autenticação e isolamento por adestrador
- [x] Foto do cachorro
- [x] Estatísticas por clima, local e comando
- [ ] Publicação (Docker + banco na nuvem)
- [ ] Interface web
- [ ] Perfil de Tutor (acesso somente leitura por convite)
- [ ] Relatórios