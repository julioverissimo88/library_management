# 📚 Library Management

API para teste usando **Clean Architecture** e **CQRS**.


## 🛠️ Tecnologias
- **Stack:** .NET 9
- **Escrita:** Entity Framework Core + MySQL 8.0
- **Leitura:** MongoDB Driver
- **Mensageria:** RabbitMQ + MassTransit
- **Testes:** xUnit, FluentAssertions, SQLite (In-memory)
- **Containerização:** Docker & Docker Compose

---

## 🚀 Como Executar
### 1. Pré-requisitos
- Docker instalado.
- NET 9 SDK instalado.


### 2. Subir a Infraestrutura
- Com o Docker rodando na maquina execute:

```bash
docker-compose up -d
```

Isso subirá o MySQL, MongoDB, RabbitMQ e o Mongo Express e a aplicação (se não quiser subir a aplicação é necessário remover).

### 3. Aplicar Migrations (MySQL)
Para criar o schema no banco de escrita:

```bash
dotnet ef database update --project LibraryManagement.Infrasctructure --startup-project LibraryManagement.API
```
Ou você pode importar a base pronta (opeabase) no seu mysql já existente está disponível na raiz do projeto

### 📊 Painéis de Monitoramento
Após subir os containers, você pode acessar:

- Swagger UI: http://localhost:5000/swagger
- RabbitMQ Management: http://localhost:15672 (guest/guest)
- Mongo Express: http://localhost:8081 (admin/password)


### 🧪 Testes
Para rodar a suite de testes de unidade e integração (usando SQLite em memória para os repositórios):

```Bash
dotnet test
```

### 🧪 Documentação com OpenApi Scalar
Para visualizar a documentação dos endpoints via navegador acesse: https://localhost:7242/docs/ (Ou na porta mapeada em seu ambiente)
