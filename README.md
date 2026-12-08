
# VaImports

**E-commerce full-stack para importação e comercialização de produtos eletrônicos.**

O VaImports é uma aplicação de comércio eletrônico desenvolvida para gerenciar uma operação de venda de produtos importados, com foco em smartphones, computadores, acessórios e outros eletrônicos.

O projeto integra uma API REST desenvolvida em ASP.NET Core a uma interface web construída com Vue.js e TypeScript, contemplando autenticação, catálogo de produtos, carrinho de compras, pedidos, pagamentos, controle de estoque e gerenciamento administrativo.

---

## Sobre o projeto

O VaImports foi desenvolvido com o objetivo de aplicar conhecimentos de desenvolvimento de software na construção de uma aplicação full-stack, explorando arquitetura em camadas, persistência de dados, autenticação, autorização, integração entre frontend e backend e implementação de regras de negócio.

A aplicação utiliza Entity Framework Core para comunicação com o SQL Server e ASP.NET Core Identity para gerenciamento de usuários e permissões.

No frontend, utiliza Vue 3, TypeScript e Pinia para construção da interface e gerenciamento de estado.

O projeto também contempla regras de negócio para controle de estoque durante o processo de compra, expiração de pedidos com pagamento pendente e validação de disponibilidade no momento da confirmação do pagamento.

## Tecnologias utilizadas

### Backend
- **C#**
- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **ASP.NET Core Identity**
- **JWT (JSON Web Token)**
- **REST API**

### Frontend
- **Vue.js 3**
- **TypeScript**
- **Vite**
- **Pinia**
- **Vue Router**
- **Axios**
- **Tailwind CSS**
- **Bootstrap Icons**
- **Chart.js**
- **vue-chartjs**

### Ferramentas
- **Visual Studio**
- **Visual Studio Code**
- **Git**
- **GitHub**
- **SQL Server LocalDB**
- **npm**

---

## Funcionalidades

### Autenticação e autorização
- Cadastro e autenticação de usuários.
- Autenticação baseada em JWT.
- Renovação de sessão utilizando Refresh Tokens.
- Armazenamento do token de atualização em cookie.
- Controle de acesso baseado em funções (*roles*).
- Perfis de Cliente e Administrador.
- Bloqueio temporário após tentativas consecutivas de login inválidas.
- Limitação de requisições no endpoint de autenticação (*Rate Limiting*).
- Proteção de recursos conforme as permissões do usuário autenticado.

### Catálogo de produtos
- Listagem e consulta de produtos.
- Pesquisa e filtragem por nome e categoria.
- Filtragem por faixa de preço.
- Exibição de produtos em destaque.
- Página de detalhes do produto.
- Galeria de imagens.
- Produtos organizados por categorias.
- Gerenciamento de produtos restrito a administradores.
- Upload de imagens nos formatos JPG, PNG e WEBP, com limite de 5 MB.
- Controle de disponibilidade dos produtos.

### Variantes e controle de estoque
- Cadastro de diferentes variantes para um mesmo produto.
- Gerenciamento de capacidades e outras opções disponíveis.
- Controle individual de estoque por variante.
- Exibição do preço considerando as variantes disponíveis.
- Atualização do estoque após a confirmação do pagamento.
- Validação de disponibilidade antes da aprovação do pagamento.

### Clientes e endereços
- Gerenciamento de clientes.
- Cadastro, edição e consulta de endereços.
- Associação dos endereços aos respectivos clientes.
- Validação de propriedade dos registros.
- Seleção de endereço durante o checkout.

### Carrinho de compras
- Adição e remoção de produtos.
- Seleção de variantes.
- Controle de quantidade.
- Consulta dos itens adicionados.
- Carrinho disponível para visitantes.
- Migração do carrinho de visitante após autenticação.

### Pedidos
- Criação e consulta de pedidos.
- Associação do pedido ao cliente autenticado.
- Registro dos produtos, variantes, quantidades e valores.
- Cálculo de subtotal, descontos e frete.
- Controle de status do pedido.
- Histórico e acompanhamento dos pedidos.
- Cancelamento de pedidos pendentes pelo cliente.
- Restauração dos itens de pedidos cancelados ao carrinho, respeitando o estoque disponível.

### Controle de estoque e expiração de pedidos
- O estoque não é descontado apenas pela criação do pedido.
- A baixa ocorre somente após a confirmação do pagamento.
- Validação do estoque novamente no momento da confirmação.
- Pedidos com pagamento pendente possuem prazo de expiração de 20 minutos.
- Cancelamento automático de pedidos expirados.
- Liberação da utilização de cupons quando um pedido pendente é cancelado.
- Prevenção de aprovação de pagamentos quando o estoque disponível não é mais suficiente.

### Cupons de desconto
- Cadastro, edição e gerenciamento de cupons.
- Validação do período de utilização.
- Definição de valor mínimo para utilização.
- Controle do limite de utilizações.
- Aplicação de descontos nos pedidos.
- Controle da utilização dos cupons.

### Pagamentos
- Registro de pagamentos associados aos pedidos.
- Opções de pagamento por Pix e cartão.
- Validação de propriedade do pedido.
- Controle de status do pagamento.
- Prevenção de registros duplicados.
- Geração de QR Code demonstrativo e código Pix Copia e Cola.
- Simulação da confirmação do pagamento.
- Atualização do pedido e do estoque após a confirmação simulada.

**Observação:** o processamento de pagamentos é simulado. O projeto não possui integração com uma instituição financeira ou gateway de pagamento real. O QR Code Pix é demonstrativo e não representa uma cobrança financeira válida.

### Painel administrativo
- Dashboard com indicadores da operação.
- Visualização de pedidos por dia.
- Gráfico de distribuição dos pedidos por status.
- Gerenciamento de produtos e categorias.
- Gerenciamento de cupons.
- Consulta e gerenciamento de pedidos.
- Acompanhamento de clientes.
- Acesso às funcionalidades administrativas conforme a função do usuário.

---

## Arquitetura do projeto

O projeto está dividido em duas aplicações principais: backend e frontend.

```text
VaImports/
│
├── backend/
│   └── VaImports.Api/
│       ├── Controllers/
│       ├── DTOs/
│       │   ├── Autenticacao/
│       │   ├── Carrinho/
│       │   ├── Cupons/
│       │   ├── Pagamentos/
│       │   └── Pedidos/
│       ├── Data/
│       ├── Migrations/
│       ├── Models/
│       ├── Repositories/
│       ├── Services/
│       ├── Properties/
│       ├── Program.cs
│       └── appsettings.json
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
│   ├── package.json
│   └── vite.config.ts
│
└── README.md
```

### Organização do backend

A API utiliza uma arquitetura em camadas, separando responsabilidades para facilitar a manutenção e evolução do código.

| Camada | Responsabilidade |
|---|---|
| Controllers | Receber requisições HTTP e retornar respostas da API. |
| DTOs | Definir os dados recebidos e enviados pelos endpoints. |
| Models | Representar as entidades e os dados do domínio. |
| Repositories | Realizar operações de persistência e consultas ao banco. |
| Services | Concentrar regras de negócio e validações. |
| Data | Configurar o contexto e o mapeamento do banco de dados. |
| Migrations | Versionar as alterações na estrutura do banco. |

### Organização do frontend

O frontend utiliza uma estrutura baseada em componentes e responsabilidades.

| Diretório | Responsabilidade |
|---|---|
| components | Componentes reutilizáveis da interface. |
| views | Páginas e telas da aplicação. |
| services | Comunicação com a API. |
| stores | Gerenciamento de estado com Pinia. |
| router | Configuração das rotas e navegação. |
| types | Tipagens e interfaces TypeScript. |
| assets | Arquivos estáticos e recursos visuais. |

---

## Como executar o projeto

### Pré-requisitos

- .NET SDK 10.
- Node.js e npm.
- SQL Server ou SQL Server LocalDB.
- Git.
- Visual Studio ou Visual Studio Code.

### 1. Clonar o repositório

```bash
git clone https://github.com/GSegatto/VaImports.git
```

### 2. Configurar o backend

Acesse a pasta da API:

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

Não compartilhe a chave JWT nem a armazene diretamente no repositório.

### 4. Configurar o banco de dados

Confira a connection string no arquivo `appsettings.json` e ajuste conforme o ambiente utilizado.

A configuração original do projeto utiliza SQL Server LocalDB:

```text
(localdb)\MSSQLLocalDB
```

### 5. Aplicar as migrations

Na pasta `backend/VaImports.Api`, execute:

```bash
dotnet ef database update
```

Caso ainda não tenha a ferramenta instalada:

```bash
dotnet tool install --global dotnet-ef --version 10.*
```

### 6. Executar a API

Ainda na pasta da API:

```bash
dotnet run
```

Com o perfil de execução HTTP/HTTPS configurado no projeto, os endereços utilizados localmente são:

- HTTP: `http://localhost:5230`
- HTTPS: `https://localhost:7246`

### 7. Configurar e executar o frontend

Abra outro terminal e acesse a pasta do frontend:

```bash
cd VaImports/frontend
```

Instale as dependências:

```bash
npm install
```

Execute a aplicação:

```bash
npm run dev
```

O frontend estará disponível, por padrão, em:

```text
http://localhost:5173
```

Para gerar a versão de produção:

```bash
npm run build
```

---

## Segurança e boas práticas

Durante o desenvolvimento, foram implementadas medidas para fortalecer a segurança e a integridade das operações:

- Autenticação e autorização com JWT.
- Renovação de sessão com Refresh Tokens.
- Controle de acesso baseado em funções.
- Hash de senhas gerenciado pelo ASP.NET Core Identity.
- Bloqueio de contas após falhas consecutivas de autenticação.
- Rate Limiting no endpoint de login.
- Validação de propriedade dos recursos por cliente.
- Validação de dados por DTOs.
- Configuração de segredos com User Secrets.
- Operações de estoque e utilização de cupons com atualização no banco de dados.
- Validação de estoque no momento da confirmação do pagamento.
- Controle de expiração de pedidos pendentes.

---

## Testes e validações

Durante o desenvolvimento, foram realizados testes manuais de integração e validação das regras de negócio, incluindo:

- Cadastro e autenticação de usuários.
- Renovação de sessão.
- Controle de acesso entre Cliente e Administrador.
- Isolamento dos dados entre clientes.
- Operações de produtos, categorias e variantes.
- Adição e remoção de itens do carrinho.
- Criação e consulta de pedidos.
- Aplicação e validação de cupons.
- Cálculo de frete e valores dos pedidos.
- Fluxo de pagamento Pix simulado.
- Confirmação e cancelamento de pagamentos.
- Expiração automática de pedidos pendentes.
- Validação de concorrência no controle de estoque.
- Gerenciamento administrativo.
- Compilação do frontend com `npm run build`.

---

## Autor

**Guilherme Segatto**

Estudante de Análise e Desenvolvimento de Sistemas, com interesse em desenvolvimento de software, aplicações web e desenvolvimento backend utilizando C# e .NET.

- GitHub: [@GSegatto](https://github.com/GSegatto)

---

Desenvolvido como projeto de estudo e aplicação prática de conceitos de desenvolvimento full-stack, arquitetura de software, APIs REST e regras de negócio para comércio eletrônico.
