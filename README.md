
<div align="center">

# VAIMPORTS

**E-commerce de produtos eletrônicos**

Aplicação full stack desenvolvida para simular a operação de uma loja virtual, com catálogo de produtos, gerenciamento de pedidos, controle de estoque e painel administrativo.

<br>

[**Acessar aplicação**](https://vaimports-frontend.onrender.com) · [**API**](https://vaimports.onrender.com) · [**Repositório**](https://github.com/GSegatto/VaImports)

<br>

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)
![Vue.js](https://img.shields.io/badge/Vue.js-3-4FC08D?style=flat-square&logo=vuedotjs&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=flat-square&logo=typescript&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=flat-square&logo=postgresql&logoColor=white)

</div>

---

## Sobre o projeto

O **VaImports** é uma aplicação de e-commerce voltada à comercialização de produtos eletrônicos, como smartphones, computadores e acessórios.

O projeto foi desenvolvido com foco na aplicação prática de conceitos de desenvolvimento full stack, integração entre frontend e backend, persistência de dados, autenticação, autorização e organização de código.

A aplicação está publicada e disponível para exploração como projeto de portfólio.

## Demonstração

| Recurso | Endereço |
|:--|:--|
| Aplicação web | https://vaimports-frontend.onrender.com |
| API REST | https://vaimports.onrender.com |
| Documentação da API | Disponível pelo Swagger no ambiente de desenvolvimento |

> **Importante:** o projeto possui finalidade demonstrativa. Os pagamentos são simulados e não existe integração com instituições financeiras ou processamento de transações reais.

## Funcionalidades

### Cliente

- Cadastro e autenticação de usuários.
- Navegação pelo catálogo de produtos.
- Pesquisa e filtragem por categorias e preços.
- Visualização de detalhes e imagens dos produtos.
- Seleção de variantes e capacidades.
- Carrinho de compras para visitantes e usuários autenticados.
- Gerenciamento de endereços.
- Aplicação e validação de cupons de desconto.
- Cálculo de frete e resumo do pedido.
- Finalização de pedidos com pagamento demonstrativo.
- Consulta do histórico e acompanhamento de pedidos.

### Administração

- Painel administrativo com indicadores.
- Cadastro, edição e gerenciamento de produtos.
- Gerenciamento de categorias.
- Upload e organização de imagens.
- Gerenciamento de variantes e capacidades.
- Controle de estoque.
- Gerenciamento de pedidos e atualização de status.
- Cadastro e gerenciamento de cupons.
- Consulta de clientes cadastrados.

## Tecnologias

### Backend

![Backend](https://skillicons.dev/icons?i=dotnet,cs)

- C# e .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity
- JWT e Refresh Tokens
- PostgreSQL em produção
- SQL Server LocalDB em desenvolvimento

### Frontend

![Frontend](https://skillicons.dev/icons?i=vue,ts,vite,tailwind)

- Vue.js 3
- TypeScript
- Vite
- Pinia
- Vue Router
- Axios
- Tailwind CSS
- Bootstrap Icons

### Ferramentas

![Ferramentas](https://skillicons.dev/icons?i=visualstudio,vscode,git,github)

- Visual Studio
- Visual Studio Code
- Git
- GitHub

## Arquitetura

O projeto está organizado em duas aplicações independentes, integradas por meio de uma API REST.

### Backend

Estruturado em camadas, separando responsabilidades e facilitando a manutenção:

| Camada | Responsabilidade |
|:--|:--|
| Controllers | Recebimento e tratamento das requisições HTTP |
| Services | Regras de negócio e operações da aplicação |
| Repositories | Acesso e persistência de dados |
| Models | Entidades e estruturas do domínio |
| DTOs | Transferência de dados entre as camadas |
| Data | Contexto do banco de dados e configurações |

### Frontend

Organizado por funcionalidades, com componentes reutilizáveis e gerenciamento centralizado de estado.

- `components/` — componentes reutilizáveis.
- `views/` — páginas da aplicação.
- `services/` — comunicação com a API.
- `stores/` — gerenciamento de estado com Pinia.
- `router/` — configuração de rotas e navegação.
- `types/` — tipagens TypeScript.

## Regras de negócio

O sistema implementa validações para preservar a consistência das operações:

- Verificação de disponibilidade de estoque.
- Gerenciamento de estoque por variante.
- Validação de cupons e limites de utilização.
- Cálculo de subtotal, descontos, frete e total.
- Controle de transições de status dos pedidos.
- Proteção de rotas e operações administrativas por perfil de acesso.
- Expiração de pedidos com pagamento pendente após o período configurado.

O estoque é atualizado após a confirmação do pagamento simulado, evitando a baixa definitiva de produtos em pedidos ainda não pagos.

## Segurança

- Autenticação com ASP.NET Core Identity.
- Autorização baseada em funções.
- Tokens JWT para autenticação.
- Refresh Tokens com controle de renovação.
- Proteção de endpoints administrativos.
- Políticas de CORS.
- Validação de dados recebidos pela API.
- Controle de tentativas de autenticação.

## Executando localmente

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Git](https://git-scm.com/)

### 1. Clonar o repositório

```bash
git clone https://github.com/GSegatto/VaImports.git
cd VaImports
```

### 2. Configurar e executar o backend

Entre na pasta da API:

```bash
cd backend/VaImports.Api
```

Configure a connection string e as demais variáveis necessárias no ambiente local, sem versionar informações sensíveis.

Aplique as migrações:

```bash
dotnet ef database update
```

Execute a API:

```bash
dotnet run --launch-profile https
```

A API estará disponível em:

```text
https://localhost:7246
http://localhost:5230
```

### 3. Configurar e executar o frontend

Em outro terminal, acesse a pasta do frontend:

```bash
cd frontend
```

Instale as dependências:

```bash
npm install
```

Configure a URL da API no ambiente do frontend, conforme a configuração utilizada pelo projeto.

Execute a aplicação:

```bash
npm run dev
```

O frontend estará disponível em:

```text
http://localhost:5173
```

### 4. Gerar build de produção

Para validar o frontend:

```bash
npm run build
```

Para compilar o backend:

```bash
dotnet build
```

## Banco de dados e publicação

O projeto utiliza diferentes provedores de banco de dados conforme o ambiente:

| Ambiente | Banco de dados |
|:--|:--|
| Desenvolvimento local | SQL Server LocalDB |
| Produção | PostgreSQL |

A aplicação está hospedada no Render, com banco de dados PostgreSQL na Neon.

As configurações de ambiente e credenciais são fornecidas por variáveis de ambiente, evitando a exposição de informações sensíveis no repositório.

## Estrutura do repositório

```text
VaImports/
│
├── backend/
│   └── VaImports.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Models/
│       ├── Repositories/
│       ├── Services/
│       └── Program.cs
│
├── frontend/
│   ├── public/
│   ├── src/
│   │   ├── components/
│   │   ├── router/
│   │   ├── services/
│   │   ├── stores/
│   │   ├── types/
│   │   └── views/
│   └── package.json
│
└── README.md
```

## Autor

**Guilherme Segatto**

Desenvolvedor em formação, com interesse em desenvolvimento de software, aplicações web e tecnologias .NET.

[![GitHub](https://img.shields.io/badge/GitHub-GSegatto-181717?style=flat-square&logo=github)](https://github.com/GSegatto)

---

<div align="center">

**VAIMPORTS**

*Desenvolvido como projeto de portfólio.*

</div>
