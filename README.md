# Sistema de Chamados API

API RESTful para gerenciamento de chamados de suporte, desenvolvida em C# com ASP.NET Core. A API oferece operações CRUD sobre chamados, usa Entity Framework Core para persistência em MariaDB/MySQL e disponibiliza documentação interativa com Swagger/OpenAPI no ambiente de desenvolvimento.

## Recursos

- Criar, listar, consultar, atualizar e excluir chamados.
- Persistência relacional com Entity Framework Core e Pomelo para MySQL/MariaDB.
- Validação de título e descrição com Data Annotations.
- Especificação OpenAPI e interface Swagger para explorar e testar os endpoints.

## Tecnologias

- C# / ASP.NET Core (alvo `net11.0`)
- Entity Framework Core
- MariaDB ou MySQL
- Swagger (Swashbuckle) e OpenAPI

## Pré-requisitos

- .NET SDK compatível com `net11.0`
- Servidor MariaDB ou MySQL em execução
- Acesso ao banco configurado na aplicação

## Configuração e execução

1. Configure a connection string `AppDbConnectionString` na seção `ConnectionStrings` de `appsettings.json` ou pela variável de ambiente `ConnectionStrings__AppDbConnectionString`. Exemplo (substitua os valores pelos do seu ambiente):

   ```text
   server=localhost;database=ChamadoDB;user=SEU_USUARIO;password=SUA_SENHA;
   ```

2. Na raiz do projeto, restaure as ferramentas locais e aplique as migrations para criar/atualizar o banco:

   ```bash
   dotnet tool restore
   dotnet ef database update
   ```

3. Restaure os pacotes e inicie a API:

   ```bash
   dotnet restore
   dotnet run --launch-profile http
   ```

O perfil HTTP inicia a aplicação em `http://localhost:5166`. O perfil HTTPS também está disponível em `https://localhost:7099`.

> A aplicação usa `ServerVersion.AutoDetect` para detectar a versão do servidor MySQL/MariaDB a partir da connection string. O acesso ao banco precisa estar disponível ao iniciar a API.

## Swagger e OpenAPI

No ambiente `Development`, abra:

- Interface interativa Swagger: [http://localhost:5166/swagger](http://localhost:5166/swagger)
- Documento OpenAPI gerado pelo ASP.NET Core: [http://localhost:5166/openapi/v1.json](http://localhost:5166/openapi/v1.json)
- Documento JSON servido pelo Swagger: [http://localhost:5166/swagger/v1/swagger.json](http://localhost:5166/swagger/v1/swagger.json)

O print da interface Swagger está em [`docs/swagger.png`](docs/swagger.png).

![Documentação interativa da API no Swagger](docs/swagger.png)

## Modelo `Chamado`

As rotas recebem e retornam um chamado com os seguintes campos:

| Campo | Tipo JSON | Descrição |
| --- | --- | --- |
| `id` | inteiro | Identificador gerado pelo banco. |
| `titulo` | string | Obrigatório; máximo de 50 caracteres. |
| `descricao` | string | Obrigatória; máximo de 50 caracteres. |
| `status` | string | Status do chamado; padrão `Aberto` ao criar o modelo. |
| `prioridade` | string | Prioridade; padrão `Media` ao criar o modelo. |
| `dataAbertura` | data/hora | Data de abertura; padrão UTC no momento da criação do modelo. |

Exemplo de corpo para criação:

```json
{
  "titulo": "Falha ao acessar o sistema",
  "descricao": "O login retorna erro para o usuário",
  "status": "Aberto",
  "prioridade": "Alta"
}
```

Na criação, `id` é gerado pelo banco e `dataAbertura` recebe o valor padrão do modelo quando não informado. Para atualização, envie o `id` correspondente à rota no corpo da requisição; a operação aplica os valores do corpo ao registro existente. `status` e `prioridade` são strings, sem enumeração de valores permitidos definida na API.

## Endpoints

Todas as rotas de chamados usam o prefixo `/api/Chamados`.

| Método | Rota | Descrição | Respostas principais |
| --- | --- | --- | --- |
| `POST` | `/api/Chamados` | Cria um chamado. | `201 Created`; `400 Bad Request` se a validação falhar. |
| `GET` | `/api/Chamados` | Lista todos os chamados. | `200 OK`. |
| `GET` | `/api/Chamados/{id}` | Busca um chamado pelo identificador. | `200 OK`; `404 Not Found` se não existir. |
| `PUT` | `/api/Chamados/{id}` | Atualiza os valores do chamado. | `201 Created`; `404 Not Found` se não existir. |
| `DELETE` | `/api/Chamados/{id}` | Exclui um chamado. | `204 No Content`; `404 Not Found` se não existir. |

### Exemplos de uso

Criar um chamado:

```bash
curl -X POST http://localhost:5166/api/Chamados \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Falha ao acessar o sistema","descricao":"O login retorna erro para o usuário","status":"Aberto","prioridade":"Alta"}'
```

Listar chamados:

```bash
curl http://localhost:5166/api/Chamados
```

Consultar um chamado:

```bash
curl http://localhost:5166/api/Chamados/1
```

Atualizar um chamado (envie o objeto com os valores desejados):

```bash
curl -X PUT http://localhost:5166/api/Chamados/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"titulo":"Falha de login corrigida","descricao":"Acesso restabelecido para o usuário","status":"Fechado","prioridade":"Media"}'
```

Excluir um chamado:

```bash
curl -X DELETE http://localhost:5166/api/Chamados/1
```

## Observações sobre as respostas atuais

- O `POST` retorna `201 Created` com o chamado no corpo. No código atual, o valor do cabeçalho `Location` é a string literal `Personagem criado!`, e não a URL do chamado criado.
- O `PUT` retorna `201 Created` com o chamado atualizado; não retorna `200 OK`.
- Chamados inexistentes resultam em `404 Not Found` nas operações de consulta individual, atualização e exclusão.
- A documentação Swagger/OpenAPI é habilitada somente quando o ambiente é `Development`.
- A API não configura autenticação ou autorização de acesso aos endpoints.
