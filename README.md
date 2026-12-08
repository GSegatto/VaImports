
<div align="center">

# VAIMPORTS

### E-commerce de produtos eletrônicos

Uma aplicação full-stack para gerenciamento de vendas, produtos, pedidos, pagamentos e estoque.

<br/>

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Vue.js](https://img.shields.io/badge/Vue.js-3-4FC08D?style=for-the-badge&logo=vuedotjs&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)

<br/>

[Sobre](#-sobre-o-projeto) •
[Funcionalidades](#-funcionalidades) •
[Tecnologias](#-tecnologias) •
[Arquitetura](#-arquitetura) •
[Execução](#-como-executar) •
[Segurança](#-segurança)

<br/>

</div>

---

## 💻 Sobre o projeto

O **VaImports** é uma aplicação de comércio eletrônico desenvolvida para gerenciar uma operação de venda de produtos importados, com foco em smartphones, computadores, acessórios e outros eletrônicos.

O projeto integra um backend desenvolvido em **ASP.NET Core Web API** a um frontend construído com **Vue.js 3 e TypeScript**, oferecendo uma experiência completa de gerenciamento e compra.

Mais do que um catálogo de produtos, a aplicação implementa regras de negócio para operações reais de e-commerce, incluindo controle de estoque por variante, gerenciamento de pedidos, cupons de desconto e fluxo de pagamento.

### 🎯 Objetivos do projeto

- Aplicar conceitos de desenvolvimento full-stack.
- Desenvolver uma API REST organizada em camadas.
- Implementar autenticação e autorização de usuários.
- Integrar frontend, backend e banco de dados.
- Trabalhar com regras de negócio e integridade dos dados.
- Implementar controle de estoque e gerenciamento de pedidos.

---

## 🚀 Funcionalidades

O sistema possui dois perfis principais de utilização: **Cliente** e **Administrador**.

### 🛍️ Experiência do cliente

| Funcionalidade | Descrição |
|---|---|
| Catálogo | Navegação, pesquisa e filtros de produtos. |
| Detalhes | Visualização de informações e galeria de imagens. |
| Variantes | Seleção de capacidades e opções disponíveis. |
| Carrinho | Adição, remoção e alteração de quantidades. |
| Endereços | Cadastro e gerenciamento de endereços de entrega. |
| Checkout | Finalização da compra com cálculo de frete. |
| Cupons | Aplicação e validação de descontos. |
| Pedidos | Consulta e acompanhamento de compras. |
| Pagamentos | Fluxo demonstrativo de Pix e cartão. |

### ⚙️ Painel administrativo

| Funcionalidade | Descrição |
|---|---|
| Dashboard | Indicadores e gráficos da operação. |
| Produtos | Cadastro, edição, exclusão e gerenciamento de imagens. |
| Categorias | Organização do catálogo. |
| Variantes | Gerenciamento de opções e estoques individuais. |
| Pedidos | Consulta e atualização de status. |
| Cupons | Criação e gerenciamento de descontos. |
| Clientes | Consulta dos clientes cadastrados. |

### 📦 Controle de estoque e pedidos

Um dos pontos importantes do projeto é o tratamento do estoque durante o processo de compra.

- O estoque não é descontado simplesmente pela criação do pedido.
- A baixa ocorre somente após a confirmação do pagamento.
- A disponibilidade é validada novamente no momento da confirmação.
- Pedidos com pagamento pendente expiram automaticamente após **20 minutos**.
- Pedidos expirados são cancelados e não geram baixa de estoque.
- Caso o estoque tenha sido consumido por outra compra, o pagamento pendente não é aprovado.
- A utilização de cupons é liberada quando o pedido pendente é cancelado.

### 💳 Fluxo de pagamento

O sistema contempla opções de pagamento por Pix e cartão, com registro e acompanhamento do status das transações.

**Importante:** os pagamentos são simulados para fins de desenvolvimento e demonstração. Não existe integração com gateway de pagamento ou instituição financeira real. O QR Code Pix e o código Copia e Cola são demonstrativos, não gerando cobranças financeiras válidas.

---

## 🧰 Tecnologias

### Backend

| Tecnologia | Utilização |
|---|---|
| C# | Linguagem de programação |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core Web API | Construção da API REST |
| Entity Framework Core | Mapeamento objeto-relacional |
| SQL Server | Banco de dados |
| ASP.NET Core Identity | Gerenciamento de usuários |
| JWT | Autenticação |
| Refresh Tokens | Renovação de sessão |

### Frontend

| Tecnologia | Utilização |
|---|---|
| Vue.js 3 | Construção da interface |
| TypeScript | Tipagem estática |
| Vite | Ferramenta de desenvolvimento e build |
| Pinia | Gerenciamento de estado |
| Vue Router | Navegação |
| Axios | Comunicação com a API |
| Tailwind CSS | Estilização |
| Bootstrap Icons | Ícones |
| Chart.js | Gráficos do dashboard |

### Ferramentas

![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=flat-square&logo=visualstudio&logoColor=white)
![VS Code](https://img.shields.io/badge/VS_Code-007ACC?style=flat-square&logo=visualstudiocode&logoColor=white)
![Git](https://img.shields.io/badge/Git-F05032?style=flat-square&logo=git&logoColor=white)
![GitHub](https://img.shields.io/badge/GitHub-181717?style=flat-square&logo=github&logoColor=white)

---

## 🏗️ Arquitetura

O projeto está dividido em duas aplicações independentes, organizadas dentro do mesmo repositório.

```text
VaImports/
│
├── backend/
│   └── VaImports.Api/
│       ├── Controllers/
│       ├── DTOs/
│       ├── Data/
│       ├── Migrations/
│       ├── Models/
│       ├── Repositories/
│       ├── Services/
│       ├── Properties/
│       └── Program.cs
│
├── frontend/
│   ├── src/
│   │   ├── assets/
│   │   ├── components/
│   │   ├── router/
│   │   ├── services/
│   │   ├── stores/
│   │   ├── types/
│   │   └── views/
│   ├── public/
│   └── package.json
│
└── README.md
```

### Organização do backend

A API segue uma arquitetura em camadas, separando as responsabilidades da aplicação.

| Camada | Responsabilidade |
|---|---|
| Controllers | Recebimento e tratamento das requisições HTTP. |
| DTOs | Estruturação dos dados de entrada e saída. |
| Models | Representação das entidades do domínio. |
| Repositories | Persistência e consultas ao banco de dados. |
| Services | Regras de negócio e validações. |
| Data | Contexto e configurações do banco. |
| Migrations | Versionamento da estrutura do banco. |

### Organização do frontend

A interface utiliza uma estrutura baseada em componentes e gerenciamento de estado.

- `components`: componentes reutilizáveis.
- `views`: páginas da aplicação.
- `services`: comunicação com a API.
- `stores`: estados globais com Pinia.
- `router`: rotas e navegação.
- `types`: interfaces e tipagens TypeScript.
- `assets`: recursos visuais.

---

## 🔐 Segurança

Foram implementadas medidas para proteger os dados e as operações da aplicação:

- Autenticação com JWT.
- Renovação de sessão com Refresh Tokens.
- Cookies para armazenamento do token de atualização.
- Autorização baseada em funções (*roles*).
- Hash de senhas com ASP.NET Core Identity.
- Bloqueio temporário após tentativas inválidas de login.
- Rate Limiting no endpoint de autenticação.
- Validação de propriedade dos recursos por cliente.
- Validação de dados por DTOs.
- Gerenciamento de segredos com User Secrets.
- Atualizações de estoque e utilização de cupons com operações no banco de dados.
- Validação de disponibilidade de estoque na confirmação do pagamento.

---

## ⚡ Como executar

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/)
- [SQL Server](https://www.microsoft.com/sql-server) ou SQL Server LocalDB
- [Git](https://git-scm.com/)

### 1. Clone o repositório

```bash
git clone https://github.com/GSegatto/VaImports.git
cd VaImports
```

### 2. Configure o backend

Acesse a pasta da API:

```bash
cd backend/VaImports.Api
```

Inicialize o User Secrets:

```bash
dotnet user-secrets init
```

Configure as credenciais JWT utilizando o PowerShell:

```powershell
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 32
$rng.GetBytes($bytes)
$rng.Dispose()

$jwtKey = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" $jwtKey
dotnet user-secrets set "Jwt:Issuer" "VaImports.Api"
dotnet user-secrets set "Jwt:Audience" "VaImports.Client"
```

### 3. Configure o banco de dados

Verifique a connection string em `appsettings.json` e ajuste para o ambiente utilizado.

A configuração local original utiliza:

```text
(localdb)\MSSQLLocalDB
```

### 4. Aplique as migrations

Caso ainda não tenha instalado o Entity Framework Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 10.*
```

Aplique as migrations:

```bash
dotnet ef database update
```

### 5. Execute a API

```bash
dotnet run
```

Endereços locais configurados:

| Protocolo | Endereço |
|---|---|
| HTTP | http://localhost:5230 |
| HTTPS | https://localhost:7246 |

### 6. Execute o frontend

Abra outro terminal, na raiz do projeto:

```bash
cd frontend
npm install
npm run dev
```

A interface estará disponível em:

```text
http://localhost:5173
```

### 7. Gere a versão de produção

Para validar e gerar o build do frontend:

```bash
npm run build
```

---

## 🧪 Testes e validações

Durante o desenvolvimento, foram realizados testes manuais para validar os principais fluxos e regras de negócio:

- Cadastro, login e renovação de sessão.
- Permissões de Cliente e Administrador.
- Isolamento dos dados entre usuários.
- Gerenciamento de produtos, categorias e variantes.
- Operações do carrinho e checkout.
- Aplicação de cupons e cálculo de frete.
- Criação e acompanhamento de pedidos.
- Fluxo de pagamento simulado.
- Expiração automática de pedidos pendentes.
- Concorrência e validação de estoque.
- Gerenciamento administrativo.
- Compilação do frontend com `npm run build`.

---

## 👨‍💻 Autor

<div align="center">

### Guilherme Segatto

Estudante de Análise e Desenvolvimento de Sistemas, interessado em desenvolvimento de software, aplicações web e arquitetura backend.

[![GitHub](https://img.shields.io/badge/GitHub-GSegatto-181717?style=for-the-badge&logo=github)](https://github.com/GSegatto)

</div>

---

<div align="center">

**VaImports** · Projeto de estudo e desenvolvimento full-stack.

Desenvolvido com C#, .NET, Vue.js e TypeScript.

</div>
