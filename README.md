# Controle de Gastos Residenciais

Sistema full-stack de controle de gastos residenciais, com cadastro de pessoas, cadastro de transações e consulta de totais.

## Tecnologias

- **Back-end:** .NET 8 / C#, Entity Framework Core, SQLite
- **Front-end:** React + TypeScript (Vite), Axios

## Estrutura do projeto

controle-gastos/
├── backend/          # API .NET
│   ├── Controllers/  # Endpoints HTTP
│   ├── Services/     # Regras de negócio
│   ├── Models/       # Entidades do banco
│   ├── DTOs/         # Objetos de entrada/saída da API
│   ├── Data/          # DbContext (EF Core)
│   └── Migrations/    # Migrations do Entity Framework Core
└── frontend/         # Aplicação React
└── src/
├── components/  # Componentes React
├── services/    # Chamadas à API
└── types/       # Tipos TypeScript

## Como rodar o projeto

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (versão 18 ou superior)

### Back-end

```bash
cd backend
dotnet restore
dotnet run
```

A API vai rodar em `http://localhost:5095`. O banco de dados SQLite é criado e as migrations são aplicadas automaticamente na primeira execução.

Documentação interativa dos endpoints (Swagger) disponível em `http://localhost:5095/swagger`.

### Front-end

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

A aplicação vai rodar em `http://localhost:5173`.

## Regras de negócio implementadas

- Toda transação precisa estar associada a uma pessoa já cadastrada.
- Pessoas menores de 18 anos só podem ter **despesas** cadastradas (não podem cadastrar receitas).
- Ao excluir uma pessoa, todas as suas transações são excluídas automaticamente (cascade delete).
- A consulta de totais exibe o resumo (receitas, despesas, saldo) de cada pessoa, além do total geral consolidado.