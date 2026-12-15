# FactoryTwin — Gêmeo Digital Industrial

Sistema de Gêmeo Digital Industrial desenvolvido para monitoramento, gerenciamento, simulação e análise de desempenho de linhas de produção.

## Sobre o projeto

O FactoryTwin é uma aplicação web desenvolvida para apoiar o acompanhamento de processos industriais. O sistema permite gerenciar linhas de produção, estações, máquinas, parâmetros produtivos, simulações e históricos, além de apresentar indicadores estimados de desempenho.

A solução integra uma interface web, uma API REST e um banco de dados relacional MySQL.

## Tecnologias utilizadas

### Frontend
- Angular 21
- TypeScript
- HTML5
- CSS3
- RxJS

### Backend
- C#
- ASP.NET Core
- .NET 10
- Entity Framework Core
- API REST
- Autenticação JWT
- Swagger

### Banco de dados
- MySQL

## Funcionalidades

- Cadastro e autenticação de usuários.
- Gerenciamento de linhas de produção.
- Cadastro e gerenciamento de estações.
- Gerenciamento de máquinas.
- Configuração de parâmetros de produção.
- Registro e consulta de históricos de produção.
- Simulação de processos produtivos.
- Geração e consulta de resultados.
- Cálculo de indicadores estimados de produtividade e eficiência.
- Análise de desempenho e oportunidades de otimização.

## Arquitetura do sistema

O projeto utiliza uma arquitetura cliente-servidor:

- **Frontend:** interface responsável pela interação com o usuário.
- **Backend:** API responsável pelas regras de negócio, autenticação e operações do sistema.
- **Banco de dados:** armazenamento persistente das informações.

## Organização do repositório

```text
FactoryTwin-Industrial-Digital-Twin/
├── FactoryTwin.API/
├── FactoryTwin.Frontend/
├── docs/
│   ├── documentacao-tecnica.md
│   └── documentacao-funcional.md
├── .gitignore
└── README.md
```

## Requisitos para execução

- .NET 10 SDK
- Node.js e npm
- MySQL
- Git
- Navegador atualizado

## Configuração e execução

### 1. Backend

Configure as credenciais e os parâmetros de conexão por meio do User Secrets do ASP.NET Core:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Key`
- `Jwt:Issuer`
- `Jwt:Audience`

Os valores devem corresponder à configuração utilizada pelo ambiente local.

Na pasta `FactoryTwin.API`, execute:

```bash
dotnet restore
dotnet build
dotnet run
```

A API deve estar disponível no endereço configurado no ambiente de execução. Em ambiente de desenvolvimento, a documentação Swagger pode ser acessada pelo endereço `/swagger`.

### 2. Frontend

Na pasta `FactoryTwin.Frontend`, execute:

```bash
npm install
npm start
```

A aplicação Angular utiliza a URL da API configurada em:

```text
src/app/core/config/api.config.ts
```

A configuração atual do projeto utiliza:

```text
https://localhost:7162/api
```

Caso a API seja executada em outro endereço, atualize essa configuração.

## Documentação

O repositório possui os seguintes documentos:

- **Documentação técnica:** `docs/documentacao-tecnica.md`
- **Documentação funcional:** `docs/documentacao-funcional.md`

Esses documentos apresentam informações sobre a estrutura, o funcionamento e os recursos do FactoryTwin.

## Objetivo acadêmico

Projeto desenvolvido como Trabalho de Conclusão de Curso, com foco na aplicação de tecnologias de desenvolvimento web, integração de sistemas e conceitos de transformação digital ao contexto industrial.
