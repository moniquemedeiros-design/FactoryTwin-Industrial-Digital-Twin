# Documentação Técnica — FactoryTwin

**Projeto:** FactoryTwin — Industrial Digital Twin  
**Tipo:** Aplicação web para gestão e análise de produção industrial  
**Data da documentação:** Dezembro de 2026

---

## 1. Visão geral

O FactoryTwin é uma aplicação web voltada à gestão e ao acompanhamento de processos de produção industrial.

O sistema reúne funcionalidades de cadastro e organização de linhas de produção, estações e máquinas, configuração de parâmetros operacionais, registro de simulações, consulta de históricos e análise de resultados.

A solução utiliza uma arquitetura cliente-servidor, composta por frontend Angular, backend ASP.NET Core Web API e banco de dados relacional MySQL.

O projeto está publicado em ambiente de produção, com frontend hospedado no Vercel, backend hospedado no Render e banco de dados hospedado no MonsterASP.

## 2. Arquitetura do sistema

A aplicação está organizada em três componentes principais:

- **Frontend:** interface web desenvolvida com Angular.
- **Backend:** API REST desenvolvida com ASP.NET Core.
- **Banco de dados:** MySQL, acessado pelo backend por meio do Entity Framework Core.

### 2.1 Fluxo de comunicação

1. O usuário acessa a aplicação pelo navegador.
2. O frontend Angular apresenta as telas e recebe as interações.
3. O frontend realiza requisições HTTP para a API.
4. A API recebe e processa as requisições por meio dos Controllers e das demais camadas da aplicação.
5. O Entity Framework Core realiza as operações de acesso e persistência dos dados.
6. O banco MySQL armazena as informações.
7. A API retorna as respostas para o frontend apresentar os resultados ao usuário.

### 2.2 Arquitetura de implantação

O ambiente de produção utiliza os seguintes serviços:

| Componente | Tecnologia/serviço |
|---|---|
| Frontend | Angular 21 / Vercel |
| Backend | ASP.NET Core / Render |
| Banco de dados | MySQL / MonsterASP |
| Documentação da API | Swagger / OpenAPI |
| Repositório de código | GitHub |

## 3. Tecnologias utilizadas

### 3.1 Backend

- C#;
- .NET 10;
- ASP.NET Core Web API;
- Entity Framework Core;
- MySQL;
- MySql.EntityFrameworkCore;
- JWT (JSON Web Token);
- Swagger / OpenAPI.

Principais dependências identificadas no projeto:

| Pacote | Versão |
|---|---:|
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.12 |
| Microsoft.AspNetCore.OpenApi | 10.0.12 |
| Microsoft.EntityFrameworkCore.Design | 10.0.12 |
| Microsoft.EntityFrameworkCore.Tools | 10.0.12 |
| Microsoft.Bcl.Cryptography | 10.0.16 |
| MySql.EntityFrameworkCore | 10.0.12 |
| Swashbuckle.AspNetCore | 10.1.4 |

### 3.2 Frontend

- Angular 21;
- TypeScript;
- HTML5;
- CSS3;
- Angular Router;
- HttpClient;
- RxJS.

### 3.3 Banco de dados

- MySQL;
- Entity Framework Core para mapeamento objeto-relacional;
- Migrations para controle da evolução do esquema.

## 4. Organização do backend

O backend está localizado em `FactoryTwin.API/`.

Sua estrutura utiliza separação de responsabilidades:

| Diretório ou arquivo | Responsabilidade |
|---|---|
| Controllers | Recebimento e tratamento das requisições HTTP |
| DTOs | Objetos utilizados na entrada e saída de dados |
| Models | Entidades que representam os dados do sistema |
| Data | Contexto de acesso ao banco de dados |
| Repositories | Operações de persistência |
| Services | Regras e operações da aplicação |
| Interfaces | Contratos dos serviços e operações |
| Migrations | Histórico de alterações do esquema do banco |
| Program.cs | Configuração e inicialização da aplicação |

O contexto `FactoryTwinContext` concentra os conjuntos de entidades e configura os relacionamentos utilizados pelo Entity Framework Core.

## 5. Organização do frontend

O frontend está localizado em `FactoryTwin.Frontend/src/app/`.

### 5.1 Páginas

| Página | Finalidade |
|---|---|
| Cadastro | Registro de usuários |
| Login | Autenticação no sistema |
| Dashboard | Visão geral das informações de produção |
| Linha de produção | Gestão das linhas produtivas |
| Simulação | Registro e acompanhamento de simulações |
| Parâmetros | Configuração dos parâmetros de produção |
| Resultados | Visualização e análise dos resultados |
| Histórico de produção | Consulta dos registros históricos |
| Otimização | Funcionalidades de análise e otimização |

### 5.2 Organização complementar

- `core/config`: configuração da URL da API.
- `core/interceptors`: interceptação das requisições HTTP.
- `guards`: proteção de rotas.
- `models`: interfaces e modelos de dados do frontend.
- `services`: serviços responsáveis pela comunicação com a API.
- `app.routes.ts`: configuração das rotas da aplicação.

## 6. Banco de dados

O acesso ao banco é realizado pela classe `FactoryTwinContext`, que herda de `DbContext`.

O contexto contém oito conjuntos principais:

- Usuarios;
- LinhasProducao;
- Estacoes;
- Maquinas;
- Simulacoes;
- Resultados;
- ParametrosProducao;
- HistoricosProducao.

### 6.1 Descrição das entidades

**Usuario**

Armazena os dados de acesso dos usuários, incluindo nome, e-mail, hash da senha, situação da conta e data de cadastro.

**LinhaProducao**

Representa uma linha de produção e contém nome, descrição, situação e data de criação.

**Estacao**

Representa uma estação vinculada a uma linha de produção. Contém nome, descrição e situação.

**Maquina**

Armazena informações das máquinas, como nome, modelo, fabricante, status, estação vinculada e data de cadastro.

**ParametrosProducao**

Armazena parâmetros operacionais associados a uma linha, incluindo meta de produção, tempo disponível, taxa de defeitos e disponibilidade.

**Simulacao**

Registra simulações vinculadas a linhas de produção, incluindo nome, data de execução, status, quantidade produzida, duração e observações.

**Resultado**

Armazena indicadores relacionados a uma simulação, incluindo produtividade, eficiência, tempo médio de produção, total produzido, data de registro e observações.

**HistoricoProducao**

Registra informações históricas da produção, incluindo quantidade produzida, quantidade defeituosa, tempo de produção, data e observações.

### 6.2 Relacionamentos

| Entidade principal | Entidade relacionada | Cardinalidade |
|---|---|---|
| LinhaProducao | Estacao | 1:N |
| Estacao | Maquina | 1:N |
| LinhaProducao | Simulacao | 1:N |
| Simulacao | Resultado | 1:N |
| LinhaProducao | ParametrosProducao | 1:1 |
| LinhaProducao | HistoricoProducao | 1:N |

O relacionamento entre usuário e e-mail possui índice único, impedindo a duplicidade de e-mails no banco.

### 6.3 Integridade referencial

O contexto configura regras específicas de exclusão:

- Linha de produção e estações: `Restrict`.
- Estação e máquinas: `Restrict`.
- Linha de produção e simulações: `Restrict`.
- Simulação e resultados: `Cascade`.
- Linha de produção e parâmetros: `Restrict`.
- Linha de produção e históricos: `Restrict`.

Essas regras ajudam a preservar a integridade dos dados relacionados.

Os modelos também utilizam atributos de validação, como `[Required]`, `[StringLength]` e `[Range]`.

## 7. API e endpoints

A API disponibiliza operações REST por meio de Controllers, utilizando os métodos HTTP GET, POST, PUT e DELETE, conforme a implementação de cada recurso.

Os oito Controllers principais disponibilizam 35 endpoints.

### 7.1 Autenticação

O Controller `AutenticacaoController` disponibiliza operações públicas de cadastro e login. Essas rotas não exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| POST | `/api/Autenticacao/cadastro` | Cadastrar usuário |
| POST | `/api/Autenticacao/login` | Autenticar usuário |

O cadastro retorna `201 Created` quando realizado com sucesso, `409 Conflict` quando o e-mail já está cadastrado e `400 Bad Request` para outras exceções tratadas.

O login retorna `200 OK` quando as credenciais são válidas e `401 Unauthorized` quando são inválidas ou ocorre uma exceção.

### 7.2 Linhas de produção

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/LinhasProducao` | Listar linhas de produção |
| GET | `/api/LinhasProducao/{id}` | Consultar uma linha |
| POST | `/api/LinhasProducao` | Cadastrar uma linha |
| PUT | `/api/LinhasProducao/{id}` | Atualizar uma linha |
| DELETE | `/api/LinhasProducao/{id}` | Excluir uma linha |

### 7.3 Estações

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/Estacoes` | Listar estações |
| GET | `/api/Estacoes/{id}` | Consultar uma estação |
| POST | `/api/Estacoes` | Cadastrar uma estação |
| PUT | `/api/Estacoes/{id}` | Atualizar uma estação |
| DELETE | `/api/Estacoes/{id}` | Excluir uma estação |

As operações verificam a existência da linha de produção relacionada. A exclusão pode ser impedida quando existem máquinas vinculadas à estação.

### 7.4 Máquinas

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/Maquinas` | Listar máquinas |
| GET | `/api/Maquinas/{id}` | Consultar uma máquina |
| POST | `/api/Maquinas` | Cadastrar uma máquina |
| PUT | `/api/Maquinas/{id}` | Atualizar uma máquina |
| DELETE | `/api/Maquinas/{id}` | Excluir uma máquina |

O cadastro e a atualização verificam a existência da estação relacionada.

### 7.5 Parâmetros de produção

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/ParametrosProducao` | Listar parâmetros |
| GET | `/api/ParametrosProducao/{id}` | Consultar parâmetros |
| POST | `/api/ParametrosProducao` | Cadastrar parâmetros |
| PUT | `/api/ParametrosProducao/{id}` | Atualizar parâmetros |
| DELETE | `/api/ParametrosProducao/{id}` | Excluir parâmetros |

As operações verificam a existência da linha de produção relacionada.

### 7.6 Simulações

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/Simulacoes` | Listar simulações |
| GET | `/api/Simulacoes/{id}` | Consultar uma simulação |
| POST | `/api/Simulacoes` | Criar uma simulação |
| PUT | `/api/Simulacoes/{id}` | Atualizar uma simulação |
| DELETE | `/api/Simulacoes/{id}` | Excluir uma simulação |

O cadastro e a atualização verificam os dados da linha de produção e os parâmetros operacionais associados.

A criação e a atualização também calculam indicadores de resultado, como produtividade, eficiência, tempo médio de produção e total produzido. Esses indicadores são estimativas calculadas a partir dos dados informados, não medições provenientes de sensores em tempo real.

### 7.7 Resultados

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/Resultados` | Listar resultados |
| GET | `/api/Resultados/{id}` | Consultar um resultado |
| POST | `/api/Resultados` | Cadastrar um resultado |
| DELETE | `/api/Resultados/{id}` | Excluir um resultado |

O cadastro verifica se a simulação relacionada existe. Este Controller não disponibiliza uma operação PUT própria.

### 7.8 Histórico de produção

Todas as rotas exigem autenticação JWT.

| Método | Rota | Finalidade |
|---|---|---|
| GET | `/api/HistoricosProducao` | Listar históricos |
| GET | `/api/HistoricosProducao/{id}` | Consultar um histórico |
| POST | `/api/HistoricosProducao` | Registrar um histórico |
| DELETE | `/api/HistoricosProducao/{id}` | Excluir um histórico |

O cadastro verifica se a linha de produção relacionada existe. Este Controller não disponibiliza uma operação PUT própria.

### 7.9 Respostas HTTP

Entre os códigos HTTP utilizados pelas operações estão:

| Código | Significado |
|---|---|
| 200 OK | Requisição realizada com sucesso |
| 201 Created | Registro criado |
| 204 No Content | Operação concluída sem conteúdo de resposta |
| 400 Bad Request | Dados ou referências inválidas |
| 401 Unauthorized | Autenticação ausente ou inválida |
| 404 Not Found | Registro não encontrado |
| 409 Conflict | Conflito, como e-mail já cadastrado |

As respostas efetivas dependem da operação e das condições verificadas por cada Controller.

## 8. Segurança e autenticação

A API utiliza autenticação baseada em JSON Web Token (JWT).

O serviço `JwtService` gera tokens assinados com o algoritmo HMAC SHA-256.

O token contém as seguintes informações:

- Identificador do usuário;
- Nome;
- E-mail.

A validade do token é definida pela configuração `Jwt:ExpiresInMinutes`, utilizando como referência o horário UTC.

A API valida:

- Emissor (`Issuer`);
- Audiência (`Audience`);
- Chave de assinatura;
- Prazo de validade do token.

A configuração utiliza `ClockSkew = TimeSpan.Zero`, sem tolerância adicional para a validade do token.

As configurações de segurança são obtidas pelo sistema de configuração do ASP.NET Core. A chave JWT e os dados de conexão não devem ser publicados no repositório.

### 8.1 Proteção no frontend

O frontend possui um guard de autenticação (`authGuard`), que verifica a presença do token no `sessionStorage` antes de permitir o acesso às páginas protegidas.

Essa verificação no frontend não substitui a validação criptográfica do JWT. A autenticação efetiva das requisições protegidas é validada pelo backend.

O interceptor `authInterceptor` procura o token `factorytwin_token` no `sessionStorage` e, quando disponível, adiciona o cabeçalho:

`Authorization: Bearer <token>`

O interceptor está registrado globalmente na configuração do aplicativo Angular por meio de `provideHttpClient` e `withInterceptors`.

As páginas protegidas são:

- Dashboard;
- Linha de produção;
- Simulação;
- Histórico de produção;
- Resultados;
- Otimização;
- Parâmetros.

As páginas de login e cadastro permanecem acessíveis sem autenticação.

## 9. Comunicação entre frontend e backend

A URL base da API está definida em:

`FactoryTwin.Frontend/src/app/core/config/api.config.ts`

No ambiente local, a configuração utilizada é:

`https://localhost:7162/api`

No ambiente de produção, o frontend utiliza a API hospedada no Render:

`https://factorytwin-industrial-digital-twin.onrender.com/api`

A comunicação é realizada por meio do `HttpClient` do Angular, utilizando requisições HTTP para os endpoints disponibilizados pelo backend.

### 9.1 Configuração CORS

O backend utiliza a política CORS `AngularApp` para permitir requisições provenientes das origens configuradas.

As origens utilizadas no projeto são:

- `http://localhost:4200`;
- `https://localhost:4200`;
- `https://factory-twin-industrial-digital-twi.vercel.app`.

A API também utiliza redirecionamento para HTTPS, contribuindo para a proteção da comunicação em produção.

## 10. Documentação e testes da API

O projeto utiliza Swagger / OpenAPI para documentar e testar os endpoints.

A configuração do Swagger inclui o esquema de autenticação Bearer, permitindo informar o token JWT para testar endpoints protegidos.

A documentação da API está disponível no ambiente de produção pelo endereço:

`https://factorytwin-industrial-digital-twin.onrender.com/swagger`

A interface permite visualizar as rotas, consultar os parâmetros esperados e realizar testes das operações disponibilizadas pela API.

## 11. Implantação em produção

O FactoryTwin está publicado em serviços externos, permitindo o acesso pela internet sem necessidade de executar o projeto localmente.

### 11.1 Frontend — Vercel

O frontend Angular está hospedado no Vercel.

Endereço da aplicação:

`https://factory-twin-industrial-digital-twi.vercel.app/login`

A aplicação utiliza a URL de produção da API para consultar e enviar informações ao backend.

### 11.2 Backend — Render

O backend ASP.NET Core está hospedado no Render.

Endereço da API:

`https://factorytwin-industrial-digital-twin.onrender.com`

A implantação utiliza o Dockerfile presente no diretório `FactoryTwin.API/`.

As configurações necessárias para o funcionamento da API são fornecidas por variáveis de ambiente, incluindo a string de conexão MySQL e os parâmetros de autenticação JWT.

### 11.3 Banco de dados — MonsterASP

O banco de dados MySQL está hospedado no MonsterASP.

O backend utiliza uma conexão externa configurada por variável de ambiente no Render.

As credenciais de acesso são mantidas nas configurações privadas do serviço e não devem ser incluídas em arquivos versionados ou na documentação pública.

### 11.4 Variáveis de ambiente

As configurações utilizadas pelo backend incluem:

- `ConnectionStrings__DefaultConnection`;
- `Jwt__Key`;
- `Jwt__Issuer`;
- `Jwt__Audience`;
- `Jwt__ExpiresInMinutes`.

Os valores reais devem ser definidos diretamente nas configurações do ambiente de hospedagem.

Não inserir senhas, chaves JWT ou credenciais reais no GitHub.

### 11.5 Observação sobre a hospedagem

A instância gratuita do Render pode entrar em inatividade após um período sem requisições. Nesse caso, a primeira solicitação pode demorar mais para responder enquanto o serviço volta a iniciar.

## 12. Configuração do ambiente local

### 12.1 Backend

É necessário possuir o SDK do .NET compatível com o projeto e um servidor MySQL configurado.

A aplicação exige a configuração:

- `ConnectionStrings:DefaultConnection`;
- `Jwt:Key`;
- `Jwt:Issuer`;
- `Jwt:Audience`;
- `Jwt:ExpiresInMinutes`.

As informações sensíveis devem ser configuradas por mecanismos seguros, como User Secrets no ambiente de desenvolvimento.

Para restaurar dependências e compilar o backend:

```bash
dotnet restore FactoryTwin.API/FactoryTwin.API.csproj
dotnet build FactoryTwin.API/FactoryTwin.API.csproj
```

Para executar a API:

```bash
dotnet run --project FactoryTwin.API/FactoryTwin.API.csproj
```

### 12.2 Frontend

É necessário possuir Node.js e npm compatíveis com a versão do Angular utilizada.

Na pasta `FactoryTwin.Frontend`, instalar as dependências:

```bash
npm ci
```

Executar a aplicação em desenvolvimento:

```bash
npm start
```

A URL local configurada para o frontend é:

`http://localhost:4200`

## 13. Migrations

O projeto possui migrations do Entity Framework Core no diretório `FactoryTwin.API/Migrations/`.

Esses arquivos registram a evolução do modelo de dados e permitem manter o esquema do banco alinhado às entidades da aplicação.

Antes de aplicar alterações no banco, recomenda-se revisar as migrations e realizar backup dos dados relevantes.

## 14. Testes e validação do sistema

Durante o desenvolvimento e a implantação, foram realizados testes de compilação, integração e autenticação.

Entre as validações realizadas estão:

- Compilação do backend em ambiente de desenvolvimento.
- Compilação do frontend Angular.
- Conexão do backend com o banco de dados MySQL hospedado.
- Teste de cadastro de usuário pela API publicada.
- Teste de autenticação pela API publicada.
- Teste de login pela interface frontend publicada.
- Verificação da disponibilidade da documentação Swagger em produção.
- Testes funcionais dos módulos e operações da aplicação.

O cadastro realizado na API publicada retornou resposta de sucesso, e o acesso pela interface online também foi validado.

O frontend, backend e banco de dados encontram-se integrados no ambiente de produção.

## 15. Limitações e pontos de atenção

O FactoryTwin realiza cálculos e análises a partir dos dados cadastrados e informados pelos usuários.

Os indicadores de produtividade, eficiência e desempenho não representam necessariamente medições provenientes de sensores industriais em tempo real.

O módulo de otimização utiliza regras e comparações dos dados disponíveis. Não utiliza inteligência artificial preditiva e não altera automaticamente os registros ou parâmetros da produção.

Durante a compilação do frontend foram identificados avisos relacionados aos limites de tamanho de arquivos JavaScript e CSS. Esses avisos não impediram a geração do build nem a publicação da aplicação.

A disponibilidade e o tempo de resposta dos serviços externos dependem das condições das plataformas de hospedagem utilizadas.

## 16. Repositório e código-fonte

O código-fonte do FactoryTwin está disponível no GitHub:

`https://github.com/moniquemedeiros-design/FactoryTwin-Industrial-Digital-Twin`

O repositório contém:

- `FactoryTwin.API/`: código-fonte do backend.
- `FactoryTwin.Frontend/`: código-fonte do frontend.
- `docs/`: documentação técnica e funcional.
- `.gitignore`: regras para arquivos que não devem ser versionados.
- `README.md`: apresentação e instruções gerais do projeto.

As credenciais de acesso, chaves privadas e configurações sensíveis não devem ser armazenadas no repositório público.

---

**Documento:** Documentação Técnica do FactoryTwin  
**Repositório:** FactoryTwin — Industrial Digital Twin  
**Ambiente de produção:** Vercel, Render e MonsterASP.
