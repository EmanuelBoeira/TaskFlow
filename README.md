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

  |  DIRETÓRIO  |  DESCRIÇÃO  |
  |  :---:  |  :---:  |
  |  TaskFlow.Api  |  Diretório da API, apresenta arquivos do Controller e Program.cs  |
  |  TaskFlow.Aplication  |  Apresenta arquivos de definição do funcionamento do projeto, como Services, Interfaces e DTOs  |
  |  TaskFlow.Domain  |  Apresenta arquivos que descrevem o domínio da aplicação, neste caso, apenas a Entitie TaskItem  |
  |  TaskFlow.Infrastructure  |  Neste diretório estão arquivos relacionados à persistencia e manipulação dos dados no Banco de Dados  |

## 1.3 Endpoints

  |  ENDPOINT |  DESCRÇÃO  |
  |  :---:  |  :---:  |
  |  POST /api/tasks  |  Criação de uma task  |
  |  GET /api/tasks  |  Leitura de todas as tasks  |
  |  GET /api/tasks/{id}  |  Leitura de apenas uma task identificada pelo id passado  |
  |  PUT /api/tasks/{id}  |  Atualização do Título e descrição da task identificada pelo id passado  |
  |  DELETE /api/tasks/{id}  |  Remove a task informada pelo id passado  (retorno 204 = ok, retorno 404 = Not Found)|
  |  PATCH /api/tasks/{id}/complete  |  Atualiza o status para Completed  |
  |  POST /api/auth/register |  Cadastra um novo uauário  |
  |  POST /api/auth/login  |  Realiza login de usuário cadastrado. Retorna token JWT  |



# 2 Dependências

- .NET-sdk 10 ou superior
- ASPNET Targeting pack (instalado separadamente no linux)
- PostgreSQL
- EntityFrameWorkCore (instalado automaticamente com dotnet restore)
- Npgsql (instalado automaticamente com dotnet restore)
- AspNetCore 
- AspNetCore Identity (instalado automaticamente com dotnet restore)
- JWT Bearer (instalado automaticamente com dotnet restore)


# 3 Forma de execução

## 3.1 Criação do Banco de Dados

Crie o banco de dados:

`CREATE DATABASE taskflow;`

Com o banco de dados criado, execute o arquivo `database/schema.sql` para criar as tabelas.

IMPORTANTE: os nomes das tabelas usam aspas porque o mapeamento do Entity Framework Core foi configurado dessa maneira.

## 3.2 Configuração das variáveis de ambiente

Inicialize User Secrets:

    dotnet user-secrets set "ConnectionStrings:Defaultconnection" "Host=localhost;Port=5432;Database=taskflow;Username=SEU_NOME_DE_USUÁRIO;Password=SUA_SENHA" --project src/TaskFlow.Api"

Gere uma chave JWT como no exemplo a seguir:

`openssl rand -base64 48`

Configure:


    dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_GERADA" --project src/TaskFlow.Api

    dotnet user-secrets set "Jwt:Issuer" "TaskFlowApi" --project src/TaskFlow.Api

    dotnet user-secrets set "Jwt:Audience" "TaskFlowClient" --project src/TaskFlow.Api


## 3.3 Execução do projeto

No diretório raíz do projeto execute os seguintes comandos:

Restaure as dependências:

    dotnet restore


Compile o projeto:

    dotnet build

Inicie o projeto:

    dotnet run --project src/TaskFlow.Api


## 3.4 Teste da API

Após executar os comandos acima, a API estará escutando 
requisições que poderão ser feitas pelo link informado 
adicionado o endpoint desejado e o tipo de requisição 
(POST, GET, PUT ou DELETE), como no dexemplo a seguir 
atilizando a ferramenta de terminal `curl`:

Cadastro de usuário:

    curl -k -X POST https://localhost:5001/api/auth/register \
    -H "Content-Type: application/json" \
    -d '{"email":"EMAIL","password":"SENHA"}'

Login:

    curl -k -X POST https://localhost:5001/api/auth/login \
    -H "Content-Type: application/json" \
    -d '{"email":"EMAIL","password":"SENHA"}'

A resposta do login contém o token JWT necessário para acessar os endpoints protegidos.

Cadastro de Task:

    curl -k -X POST https://localhost:5001/api/tasks \
    -H "Authorization: Bearer TOKEN_JWT" \
    -H "Content-Type: application/json" \
    -d '{"title":"TÍTULO DA TAREFA","description":"DESCRIÇÃO DA TAREFA"}'