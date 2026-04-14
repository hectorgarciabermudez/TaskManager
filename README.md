# TaskManager API

API RESTful para **gestão de tarefas** desenvolvida em **.NET 8**, seguindo os princípios **SOLID** e **Clean Architecture**.

---

## Índice

- [Arquitetura e decisões técnicas](#arquitetura-e-decisões-técnicas)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Pré-requisitos](#pré-requisitos)
- [Como rodar](#como-rodar)
- [Como rodar os testes](#como-rodar-os-testes)
- [Endpoints](#endpoints)
- [Exemplos de uso](#exemplos-de-uso)
- [Tecnologias utilizadas](#tecnologias-utilizadas)
- [Princípios SOLID aplicados](#princípios-solid-aplicados)

---

## Arquitetura e decisões técnicas

O projeto adota **Clean Architecture** (Arquitetura Limpa), estruturada em 4 camadas com dependências sempre apontando para o centro (domínio):

```
┌──────────────────────────────────────────┐
│            TaskManager.API               │  ← Camada de apresentação
│         (Controllers, Middleware)        │
├──────────────────────────────────────────┤
│        TaskManager.Application           │  ← Camada de aplicação
│  (Services, DTOs, Validators, Interfaces)│
├──────────────────────────────────────────┤
│        TaskManager.Infrastructure        │  ← Camada de infraestrutura
│       (EF Core InMemory, Repositories)  │
├──────────────────────────────────────────┤
│          TaskManager.Domain              │  ← Núcleo do domínio
│       (Entities, Enums, Interfaces)     │
└──────────────────────────────────────────┘
```

### Por que Clean Architecture?

| Benefício | Descrição |
|-----------|-----------|
| **Independência de framework** | Domain e Application não referenciam ASP.NET nem EF Core |
| **Testabilidade** | Services são testados com mocks sem nenhum banco de dados |
| **Substituição de infraestrutura** | Trocar InMemory por SQL Server exige alteração apenas em Infrastructure |
| **Separação de responsabilidades** | Cada camada tem uma função clara e bem definida |

### Padrões utilizados

- **Repository Pattern**: abstrai o acesso a dados, facilitando testes e substituição de banco
- **DTO Pattern**: objetos de transferência isolam a API do domínio interno
- **Middleware Pattern**: tratamento centralizado de erros sem poluir controllers
- **Extension Methods**: configuração modular de serviços em `Program.cs`

---

## Estrutura do projeto

```
TaskManager/
├── src/
│   ├── TaskManager.Domain/
│   │   ├── Entities/TaskItem.cs              # Entidade principal com encapsulamento
│   │   ├── Enums/TaskStatus.cs               # Enum TaskItemStatus
│   │   └── Interfaces/ITaskRepository.cs     # Contrato do repositório
│   ├── TaskManager.Application/
│   │   ├── DTOs/                             # CreateTaskDto, UpdateTaskDto, TaskResponseDto, TaskFilterDto
│   │   ├── Interfaces/ITaskService.cs        # Contrato do serviço
│   │   ├── Services/TaskService.cs           # Lógica de negócio
│   │   └── Validators/                       # FluentValidation validators
│   ├── TaskManager.Infrastructure/
│   │   ├── Data/AppDbContext.cs              # EF Core DbContext (InMemory)
│   │   └── Repositories/TaskRepository.cs   # Implementação do repositório
│   └── TaskManager.API/
│       ├── Controllers/TasksController.cs    # Endpoints REST
│       ├── Extensions/ServiceCollectionExtensions.cs
│       ├── Middleware/ExceptionHandlingMiddleware.cs
│       └── Program.cs
└── tests/
    └── TaskManager.Tests/
        ├── Controllers/TasksControllerTests.cs    # Testes unitários
        ├── Integration/TasksIntegrationTests.cs   # Testes de integração HTTP
        ├── Services/TaskServiceTests.cs           # Testes unitários
        └── Validators/ValidatorTests.cs           # Testes de validação
```

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

Verifique:
```bash
dotnet --version   # deve exibir 8.x.x
```

---

## Como rodar

```powershell
cd TaskManager
dotnet restore
dotnet build
dotnet run --project src/TaskManager.API
```

Acesse no navegador: **http://localhost:5000** → Swagger UI com todos os endpoints.

---

## Como rodar os testes

```powershell
dotnet test
dotnet test --verbosity normal
```

### Cobertura de testes

| Camada | Tipo | Arquivo |
|--------|------|---------|
| Service | Unitário | `Services/TaskServiceTests.cs` |
| Controller | Unitário | `Controllers/TasksControllerTests.cs` |
| Validators | Unitário | `Validators/ValidatorTests.cs` |
| API completa | Integração | `Integration/TasksIntegrationTests.cs` |

---

## Endpoints

| Método | Rota | Descrição | Status HTTP |
|--------|------|-----------|-------------|
| `GET` | `/api/tasks` | Listar todas as tarefas | 200 |
| `GET` | `/api/tasks?status=1` | Filtrar por status | 200 |
| `GET` | `/api/tasks?dueDate=2025-12-31` | Filtrar por data | 200 |
| `GET` | `/api/tasks/{id}` | Buscar por ID | 200 / 404 |
| `POST` | `/api/tasks` | Criar tarefa | 201 / 400 |
| `PUT` | `/api/tasks/{id}` | Atualizar tarefa | 200 / 400 / 404 |
| `DELETE` | `/api/tasks/{id}` | Excluir tarefa | 204 / 404 |

---

## Status das tarefas

| Valor | Nome | Descrição |
|-------|------|-----------|
| `1` | `Pending` | Pendente |
| `2` | `InProgress` | Em progresso |
| `3` | `Completed` | Concluída |

---

## Exemplos de uso

### Criar tarefa — POST /api/tasks

```json
{
  "title": "Implementar autenticação JWT",
  "description": "Adicionar suporte a tokens JWT na API",
  "dueDate": "2025-12-31T23:59:59Z",
  "status": 1
}
```

**Resposta 201:**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "title": "Implementar autenticação JWT",
  "description": "Adicionar suporte a tokens JWT na API",
  "dueDate": "2025-12-31T23:59:59Z",
  "status": 1,
  "statusDescription": "Pendente",
  "createdAt": "2025-04-14T10:00:00Z",
  "updatedAt": "2025-04-14T10:00:00Z"
}
```

### Atualizar tarefa — PUT /api/tasks/{id}

```json
{
  "title": "Implementar autenticação JWT",
  "description": "Concluído com refresh token",
  "dueDate": null,
  "status": 3
}
```

---

## Respostas de erro

**400 Bad Request:**
```json
{ "errors": { "Title": ["O título é obrigatório."] } }
```

**404 Not Found:**
```json
{ "message": "Tarefa com ID 3fa85f64-... não encontrada." }
```

**500 Internal Server Error:**
```json
{ "statusCode": 500, "message": "Ocorreu um erro interno no servidor." }
```

---

## Tecnologias utilizadas

| Tecnologia | Versão | Finalidade |
|------------|--------|------------|
| .NET | 8.0 | Framework principal |
| ASP.NET Core | 8.0 | Web API |
| Entity Framework Core InMemory | 8.0 | Persistência em memória |
| FluentValidation | 11.x | Validação de entrada |
| Swashbuckle (Swagger) | 6.x | Documentação da API |
| xUnit | 2.6 | Testes unitários |
| Moq | 4.20 | Mocking |
| FluentAssertions | 6.12 | Assertivas expressivas |
| WebApplicationFactory | 8.0 | Testes de integração |

---

## Princípios SOLID aplicados

| Princípio | Implementação |
|-----------|---------------|
| **S** — Single Responsibility | `TasksController` só roteia. `TaskService` só orquestra. `TaskRepository` só acessa dados. |
| **O** — Open/Closed | `ServiceCollectionExtensions` permite adicionar serviços sem modificar código existente. |
| **L** — Liskov Substitution | `TaskRepository` implementa `ITaskRepository` sem quebrar contratos esperados. |
| **I** — Interface Segregation | Interfaces pequenas e focadas: `ITaskRepository` e `ITaskService`. |
| **D** — Dependency Inversion | Controllers e services recebem interfaces via DI, nunca implementações concretas. |
