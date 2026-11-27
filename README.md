
# VaImports

API REST desenvolvida em ASP.NET Core para gerenciamento de uma operação de importação e comércio de produtos. O projeto contempla autenticação de usuários, controle de acesso, catálogo, carrinho de compras, pedidos, cupons de desconto e pagamentos.

## Sobre o projeto

O VaImports foi desenvolvido com o objetivo de aplicar conceitos de desenvolvimento backend utilizando C# e .NET, explorando organização em camadas, persistência de dados, autenticação e regras de negócio.

A aplicação utiliza Entity Framework Core para comunicação com o banco de dados SQL Server e ASP.NET Core Identity para gerenciamento de usuários e permissões.

## Tecnologias utilizadas

- **C#**
- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **ASP.NET Core Identity**
- **JWT (JSON Web Token)**
- **REST API**
- **Git e GitHub**

## Funcionalidades

### Autenticação e autorização
- Cadastro e autenticação de usuários.
- Autenticação baseada em JWT.
- Controle de acesso por funções (*roles*).
- Perfis de Cliente e Administrador.
- Política de bloqueio após tentativas consecutivas de login inválidas.
- Limitação de requisições no endpoint de login (*Rate Limiting*).

### Produtos e categorias
- Listagem e consulta de produtos.
- Gerenciamento de produtos restrito a administradores.
- Consulta de categorias.
- Cadastro, edição e exclusão de categorias restritos a administradores.

### Clientes e endereços
- Gerenciamento de clientes.
- Cadastro e consulta de endereços.
- Associação dos endereços aos respectivos clientes.
- Validação de propriedade dos registros.

### Carrinho de compras
- Adição de produtos ao carrinho.
- Consulta dos itens.
- Controle de quantidade dos produtos.

### Pedidos
- Criação e consulta de pedidos.
- Validação de estoque disponível.
- Cálculo de valores e descontos.
- Associação do pedido ao cliente autenticado.
- Registro dos itens e informações do pedido.

### Cupons de desconto
- Cadastro e gerenciamento de cupons.
- Validação de período de utilização.
- Controle de limite de utilizações.
- Aplicação de descontos nos pedidos.

### Pagamentos
- Registro de pagamentos associados aos pedidos.
- Métodos de pagamento Pix e cartão.
- Validação de propriedade do pedido.
- Prevenção de registros duplicados de pagamento.

> **Observação:** o processamento de pagamentos é simulado. O projeto não está integrado a uma instituição financeira ou gateway de pagamento real.

## Arquitetura do projeto

A API está organizada em camadas, separando responsabilidades e facilitando a manutenção e evolução do código.

```text
backend/
└── VaImports.Api/
    ├── Controllers/
    ├── DTOs/
    │   ├── Autenticacao/
    │   ├── Carrinho/
    │   ├── Cupons/
    │   ├── Pagamentos/
    │   └── Pedidos/
    ├── Data/
    ├── Migrations/
    ├── Models/
    ├── Repositories/
    ├── Services/
    ├── Properties/
    ├── Program.cs
    └── appsettings.json
```

### Responsabilidade das camadas

| Camada | Responsabilidade |
|---|---|
| Controllers | Receber requisições HTTP e retornar respostas da API. |
| DTOs | Definir os dados recebidos e enviados pelos endpoints. |
| Models | Representar as entidades e os dados do domínio. |
| Repositories | Realizar operações de persistência e consultas ao banco. |
| Services | Concentrar regras de negócio e validações. |
| Data | Configurar o contexto e o mapeamento do banco de dados. |
| Migrations | Versionar as alterações na estrutura do banco. |

## Como executar o projeto

### Pré-requisitos

- .NET SDK 10.
- SQL Server ou SQL Server LocalDB.
- Visual Studio ou Visual Studio Code.
- Git.

### 1. Clonar o repositório

```bash
git clone https://github.com/GSegatto/VaImports.git
```

### 2. Acessar a pasta da API

```bash
cd VaImports/backend/VaImports.Api
```

### 3. Configurar os segredos

A aplicação utiliza configurações JWT para autenticação.

Inicialize o User Secrets:

```bash
dotnet user-secrets init
```

Gere uma chave aleatória de 256 bits no PowerShell:

```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
$jwtKey = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" $jwtKey
dotnet user-secrets set "Jwt:Issuer" "VaImports.Api"
dotnet user-secrets set "Jwt:Audience" "VaImports.Client"
```

Não compartilhe a chave JWT nem a armazene no repositório.

### 4. Configurar o banco de dados

Confira a connection string no arquivo `appsettings.json` e ajuste conforme o ambiente utilizado.

A configuração original do projeto utiliza SQL Server LocalDB.

### 5. Aplicar as migrations

Com o Entity Framework Core instalado, execute:

```bash
dotnet ef database update
```

Caso ainda não tenha a ferramenta instalada:

```bash
dotnet tool install --global dotnet-ef --version 10.*
```

### 6. Executar a API

```bash
dotnet run
```

A aplicação estará disponível nos endereços configurados em `Properties/launchSettings.json`:

- HTTP: `http://localhost:5230`
- HTTPS: `https://localhost:7246`

## Segurança e boas práticas

Durante o desenvolvimento, foram implementadas medidas para fortalecer a segurança da API:

- Autenticação e autorização com JWT.
- Controle de acesso baseado em funções.
- Validação de propriedade dos recursos por cliente.
- Hash de senhas gerenciado pelo ASP.NET Core Identity.
- Política de bloqueio de contas após falhas consecutivas de autenticação.
- Rate Limiting no endpoint de login.
- Validação de dados por DTOs.
- Configuração de segredos com User Secrets.
- Atualização de dependência identificada com vulnerabilidade.
- Operações de estoque e utilização de cupons com atualização atômica no banco de dados.

## Testes e validações

Durante o desenvolvimento, foram realizados testes de requisições HTTP para validar:

- Cadastro e autenticação de usuários.
- Acesso de acordo com as permissões dos perfis.
- Isolamento dos dados entre clientes.
- Operações de produtos, carrinho e pedidos.
- Aplicação de cupons.
- Registro e consulta de pagamentos.
- Bloqueio por tentativas inválidas de login.
- Limitação de requisições no endpoint de autenticação.

## Autor

**Guilherme Segatto**

Estudante de Análise e Desenvolvimento de Sistemas, com interesse em desenvolvimento de software e aplicações backend utilizando C# e .NET.

- GitHub: [@GSegatto](https://github.com/GSegatto)

---

Desenvolvido como projeto de estudo e aplicação prática de conceitos de desenvolvimento backend.
