# Documentação Técnica — FactoryTwin

**Projeto:** FactoryTwin — Industrial Digital Twin  
**Tipo:** Aplicação web para gestão e análise de produção industrial  
**Data da documentação:** Dezembro de 2026

---

## 1. Visão geral

O FactoryTwin é uma aplicação web voltada à gestão e ao acompanhamento de processos de produção industrial.

O sistema reúne funcionalidades de cadastro e organização de linhas de produção, estações e máquinas, configuração de parâmetros operacionais, execução de simulações, consulta de históricos e análise de resultados.

A solução utiliza uma arquitetura com frontend e backend separados, integrados por uma API REST e conectados a um banco de dados MySQL.

## 2. Arquitetura do sistema

A aplicação está organizada em três partes principais:

- **Frontend:** interface web desenvolvida com Angular.
- **Backend:** API REST desenvolvida com ASP.NET Core.
- **Banco de dados:** MySQL, acessado pelo backend por meio do Entity Framework Core.

O fluxo geral de comunicação é:

1. O usuário interage com a interface Angular.
2. O frontend realiza requisições HTTP para a API.
3. A API recebe e processa as requisições por meio dos Controllers e Services.
4. Os Repositories realizam operações de persistência utilizando o Entity Framework Core.
5. O banco MySQL armazena os dados.
6. A API retorna as respostas para o frontend apresentar as informações.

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
- HTML;
- CSS;
- Angular Router;
- HttpClient.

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

Os relacionamentos configurados no `FactoryTwinContext` são:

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

A API utiliza Controllers para disponibilizar as operações do sistema por meio de rotas HTTP.

Os principais grupos de recursos identificados são:

- Autenticacao;
- LinhasProducao;
- Estacoes;
- Maquinas;
- ParametrosProducao;
- Simulacoes;
- Resultados;
- HistoricosProducao.

Os Controllers disponibilizam operações de consulta, cadastro, atualização ou exclusão conforme a implementação de cada recurso.

### 7.1 Autenticação

O Controller `AutenticacaoController` disponibiliza:

| Método | Rota | Finalidade |
|---|---|---|
| POST | `/api/Autenticacao/cadastro` | Cadastro de usuário |
| POST | `/api/Autenticacao/login` | Autenticação do usuário |

O cadastro verifica a existência do e-mail antes de criar o usuário.

A senha é processada pela classe `PasswordHasher<Usuario>`, que armazena um hash em vez da senha original.

No login, o sistema valida as credenciais e, quando corretas, retorna um token JWT e os dados de resposta do usuário.

## 8. Segurança e autenticação

A API utiliza autenticação baseada em JWT.

O serviço `JwtService` gera tokens assinados com o algoritmo HMAC SHA-256.

O token contém as seguintes informações:

- Identificador do usuário;
- Nome;
- E-mail.

A validade é definida pela configuração `Jwt:ExpiresInMinutes`.

A validação do token verifica:

- Emissor;
- Audiência;
- Chave de assinatura;
- Prazo de validade.

As configurações de segurança são obtidas pelo sistema de configuração do ASP.NET Core. A chave JWT e os dados de conexão não devem ser publicados no repositório.

### 8.1 Proteção no frontend

O frontend possui um guard de autenticação (`authGuard`), que verifica se o usuário está autenticado antes de acessar as páginas protegidas.

O interceptor `authInterceptor` procura o token `factorytwin_token` no `sessionStorage` e, quando disponível, adiciona o cabeçalho:

`Authorization: Bearer <token>`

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

Configuração identificada no ambiente local:

`https://localhost:7162/api`

O serviço `Api` utiliza o HttpClient do Angular para realizar operações HTTP.

No backend, a política CORS `AngularApp` permite requisições provenientes de:

- `http://localhost:4200`;
- `https://localhost:4200`.

A API também utiliza redirecionamento para HTTPS.

## 10. Documentação e testes da API

O projeto utiliza Swagger para documentar e testar os endpoints durante o desenvolvimento.

A configuração do Swagger inclui o esquema de autenticação Bearer, permitindo informar o token JWT para testar endpoints protegidos.

A interface Swagger é habilitada quando a aplicação está no ambiente de desenvolvimento.

## 11. Configuração do ambiente

### 11.1 Backend

É necessário possuir o SDK do .NET compatível com o projeto e um servidor MySQL configurado.

A aplicação exige a configuração:

- `ConnectionStrings:DefaultConnection`;
- `Jwt:Key`;
- `Jwt:Issuer`;
- `Jwt:Audience`;
- `Jwt:ExpiresInMinutes`.

As informações sensíveis devem ser configuradas por mecanismos seguros, como User Secrets no ambiente de desenvolvimento ou variáveis de ambiente em outros ambientes.

Não inserir senhas, chaves JWT ou credenciais reais em arquivos versionados.

Para restaurar dependências e compilar o backend, utilizar:

```bash
dotnet restore
dotnet build
```

Para executar a API:

```bash
dotnet run
```

### 11.2 Frontend

É necessário possuir Node.js e npm compatíveis com a versão do Angular utilizada.

Na pasta `FactoryTwin.Frontend`, instalar as dependências com:

```bash
npm ci
```

Executar a aplicação em desenvolvimento:

```bash
npm start
```

A URL local configurada para o frontend é:

`http://localhost:4200`

## 12. Migrations

O projeto possui migrations do Entity Framework Core no diretório `FactoryTwin.API/Migrations/`.

Esses arquivos registram a evolução do modelo de dados e permitem manter o esquema do banco alinhado às entidades da aplicação.

Antes de aplicar alterações no banco, recomenda-se revisar as migrations e realizar backup dos dados relevantes.

## 13. Situação técnica e pontos de atenção

Na validação realizada durante o desenvolvimento:

- O backend foi compilado com sucesso em etapas anteriores.
- O frontend foi compilado com sucesso, apresentando avisos de orçamento de bundle e CSS.
- O login foi testado com sucesso.
- A integração entre frontend, API e banco local foi exercitada.
- Foram testadas operações de cadastro e outras funcionalidades em diferentes módulos.

Pontos que ainda exigem validação ou evolução:

- Configuração de ambiente de produção.
- Publicação online do frontend, backend e banco de dados.
- Revisão dos indicadores e fórmulas de desempenho.
- Revisão dos avisos de tamanho dos arquivos gerados pelo Angular.
- Validação final dos fluxos e operações de todos os módulos.
- Conferência da configuração do interceptor no registro global dos providers do Angular.

A aplicação foi validada em ambiente local. A publicação em produção não é considerada concluída nesta documentação.

---

**Documento:** Documentação Técnica do FactoryTwin  
**Repositório:** FactoryTwin — Industrial Digital Twin
