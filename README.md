# Autor: Emanuel Boeira Martins


# 1 Descrição

Este projeto foi desenvolvido para aprendizado e fixação de desenvolviemnto de API REST usando C# em ambiente .NET.


## 1.1 Sobre o projeto

A aplicação TaskFlow busca funcionar como uma API Web para 
armazenamento persistente de tarefas (tasks), algo 
semelhando a um TODO (lista de tarefas a fazer). 
A aplicação implementa todas as funcionalidades de um CRUD,
Create, Read, Update e Delete; isso é feito seguindo o 
conceito de uma inferface consistente.

Os dados são armazenados no SGDB PostgreSQL por meio das bibliotecas `EntityFramworkCore` para ORM (Object Relational 
Mapping) e `Npgsql` como driver para conexão com PostgreSQL.

## 1.2 Descrição dos diretórios do projeto

  |  diretório  |  descrição  |
  |  :---:  |  ---  |
  |  TaskFlow.Api  |  Diretório da API, apresenta arquivos do Controller e Program.cs  |
  |  TaskFlow.Aplication  |  Apresenta arquivos de definição do funcionamento do projeto, como Services, Interfaces e DTOs  |
  |  TaskFlow.Domain  |  Apresenta arquivos que descrevem o domínio da aplicação, neste caso, apenas a Entitie TaskItem  |
  |  TaskFlow.Infrastructure  |  Neste diretório estão arquivos relacionados à persistencia e manipulação dos dados no Banco de Dados  |

## 1.3 Endpoints

  |  endpoint  |  descrição  |
  |  :---:  |  ---  |
  |  POST /api/tasks  |  Criação de uma task  |
  |  GET /api/tasks  |  Leitura de todas as tasks  |
  |  GET /api/tasks/{id}  |  Leitura de apenas uma task identificada pelo id passado  |
  |  PUT /api/tasks/{id}  |  Atualização do Título e descrição da task identificada pelo id passado  |
  |  DELETE /api/tasks/{id}  |  Remove a task informada pelo id passado  (retorno 204 = ok, retorno 404 = Not Found)|
  |  PATCH /api/tasks/{id}/complete  |  Atualiza o status para Completed  |



# 2 Dependências

- .NET-sdk 10 ou superior
- ASPNET Targeting pack (instalado separadamente no linux)
- PostgreSQL
- EntityFrameWorkCore (instalado automaticamente com dotnet restore)
- Npgsql (instalado automaticamente com dotnet restore)
- AspNetCore 
- AspNetCore Identity
- JWT Bearer


# 3 Forma de execução

No diretório raíz do projeto execute os seguintes comandos:

`dotnet restore`

`dotnet build`

`dotnet run --project src/TaskFlow.Api`

Após executar os comandos acima, a API estará escutando 
requisições que poderão ser feitas pelo link informado 
adicionado o endpoint desejado e o tipo de requisição 
(POST, GET, PUT ou DELETE), como no dexemplo a seguir 
atilizando a ferramenta de terminal `curl`:

    curl -k -X POST https://localhost:5001/api/tasks 
    -H "Content-Type: application/json"   
    -d '
    {
        "title": "tarefa 2", 
        "description": "Operaçaão POST com PostgreSQL"
    }'