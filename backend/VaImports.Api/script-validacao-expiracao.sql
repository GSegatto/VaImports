IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Produtos] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(max) NOT NULL,
    [Descricao] nvarchar(max) NOT NULL,
    [Preco] decimal(18,2) NOT NULL,
    [Estoque] int NOT NULL,
    [Peso] decimal(18,2) NOT NULL,
    [Altura] decimal(18,2) NOT NULL,
    [Largura] decimal(18,2) NOT NULL,
    [Comprimento] decimal(18,2) NOT NULL,
    [ImagemUrl] nvarchar(max) NULL,
    [Ativo] bit NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Produtos] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125143934_CriacaoInicial', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Produtos] ADD [CategoriaId] int NOT NULL DEFAULT 0;

CREATE TABLE [Categorias] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(max) NOT NULL,
    [Ativo] bit NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Categorias] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_Produtos_CategoriaId] ON [Produtos] ([CategoriaId]);

ALTER TABLE [Produtos] ADD CONSTRAINT [FK_Produtos_Categorias_CategoriaId] FOREIGN KEY ([CategoriaId]) REFERENCES [Categorias] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125150307_CriarCategorias', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Produtos]') AND [c].[name] = N'Peso');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Produtos] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Produtos] ALTER COLUMN [Peso] decimal(10,3) NOT NULL;

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Produtos]') AND [c].[name] = N'Largura');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Produtos] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Produtos] ALTER COLUMN [Largura] decimal(10,3) NOT NULL;

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Produtos]') AND [c].[name] = N'Comprimento');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Produtos] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [Produtos] ALTER COLUMN [Comprimento] decimal(10,3) NOT NULL;

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Produtos]') AND [c].[name] = N'Altura');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Produtos] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [Produtos] ALTER COLUMN [Altura] decimal(10,3) NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125161726_ConfigurarPrecisaoDosDecimais', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Clientes] (
    [Id] int NOT NULL IDENTITY,
    [Nome] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Telefone] nvarchar(max) NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125170508_CriarClientes', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Enderecos] (
    [Id] int NOT NULL IDENTITY,
    [Cep] nvarchar(max) NOT NULL,
    [Estado] nvarchar(max) NOT NULL,
    [Cidade] nvarchar(max) NOT NULL,
    [Bairro] nvarchar(max) NOT NULL,
    [Rua] nvarchar(max) NOT NULL,
    [Numero] nvarchar(max) NOT NULL,
    [Complemento] nvarchar(max) NULL,
    [Principal] bit NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    [ClienteId] int NOT NULL,
    CONSTRAINT [PK_Enderecos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Enderecos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Enderecos_ClienteId] ON [Enderecos] ([ClienteId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125172306_CriarEnderecos', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [Nome] nvarchar(max) NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125173817_AdicionarIdentity', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Carrinhos] (
    [Id] int NOT NULL IDENTITY,
    [ClienteId] int NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Carrinhos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Carrinhos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ItensCarrinho] (
    [Id] int NOT NULL IDENTITY,
    [CarrinhoId] int NOT NULL,
    [ProdutoId] int NOT NULL,
    [Quantidade] int NOT NULL,
    [PrecoUnitario] decimal(18,2) NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_ItensCarrinho] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ItensCarrinho_Carrinhos_CarrinhoId] FOREIGN KEY ([CarrinhoId]) REFERENCES [Carrinhos] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ItensCarrinho_Produtos_ProdutoId] FOREIGN KEY ([ProdutoId]) REFERENCES [Produtos] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_Carrinhos_ClienteId] ON [Carrinhos] ([ClienteId]);

CREATE INDEX [IX_ItensCarrinho_CarrinhoId] ON [ItensCarrinho] ([CarrinhoId]);

CREATE INDEX [IX_ItensCarrinho_ProdutoId] ON [ItensCarrinho] ([ProdutoId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126122325_AdicionarCarrinho', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Clientes] ADD [UsuarioId] nvarchar(450) NULL;

CREATE UNIQUE INDEX [IX_Clientes_UsuarioId] ON [Clientes] ([UsuarioId]) WHERE [UsuarioId] IS NOT NULL;

ALTER TABLE [Clientes] ADD CONSTRAINT [FK_Clientes_AspNetUsers_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126123909_VincularClienteAoUsuario', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Pedidos] (
    [Id] int NOT NULL IDENTITY,
    [ClienteId] int NOT NULL,
    [Cep] nvarchar(max) NOT NULL,
    [Estado] nvarchar(max) NOT NULL,
    [Cidade] nvarchar(max) NOT NULL,
    [Bairro] nvarchar(max) NOT NULL,
    [Rua] nvarchar(max) NOT NULL,
    [Numero] nvarchar(max) NOT NULL,
    [Complemento] nvarchar(max) NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [Frete] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Pedidos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Pedidos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ItensPedido] (
    [Id] int NOT NULL IDENTITY,
    [PedidoId] int NOT NULL,
    [ProdutoId] int NOT NULL,
    [NomeProduto] nvarchar(max) NOT NULL,
    [ImagemUrl] nvarchar(max) NULL,
    [Quantidade] int NOT NULL,
    [PrecoUnitario] decimal(18,2) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_ItensPedido] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ItensPedido_Pedidos_PedidoId] FOREIGN KEY ([PedidoId]) REFERENCES [Pedidos] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ItensPedido_Produtos_ProdutoId] FOREIGN KEY ([ProdutoId]) REFERENCES [Produtos] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_ItensPedido_PedidoId] ON [ItensPedido] ([PedidoId]);

CREATE INDEX [IX_ItensPedido_ProdutoId] ON [ItensPedido] ([ProdutoId]);

CREATE INDEX [IX_Pedidos_ClienteId] ON [Pedidos] ([ClienteId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126133921_CriarModuloPedidos', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Pagamentos] (
    [Id] int NOT NULL IDENTITY,
    [PedidoId] int NOT NULL,
    [Metodo] nvarchar(max) NOT NULL,
    [Valor] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CodigoTransacao] nvarchar(max) NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Pagamentos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Pagamentos_Pedidos_PedidoId] FOREIGN KEY ([PedidoId]) REFERENCES [Pedidos] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [IX_Pagamentos_PedidoId] ON [Pagamentos] ([PedidoId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126140434_CriarModuloPagamentos', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Cupons] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(50) NOT NULL,
    [TipoDesconto] nvarchar(max) NOT NULL,
    [ValorDesconto] decimal(18,2) NOT NULL,
    [ValorMinimoPedido] decimal(18,2) NULL,
    [LimiteUtilizacoes] int NULL,
    [Utilizacoes] int NOT NULL,
    [DataInicio] datetime2 NOT NULL,
    [DataValidade] datetime2 NOT NULL,
    [Ativo] bit NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_Cupons] PRIMARY KEY ([Id])
);

CREATE UNIQUE INDEX [IX_Cupons_Codigo] ON [Cupons] ([Codigo]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126142008_CriarModuloCupons', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Pedidos] ADD [CodigoCupom] nvarchar(max) NULL;

ALTER TABLE [Pedidos] ADD [CupomId] int NULL;

ALTER TABLE [Pedidos] ADD [Desconto] decimal(18,2) NOT NULL DEFAULT 0.0;

CREATE INDEX [IX_Pedidos_CupomId] ON [Pedidos] ([CupomId]);

ALTER TABLE [Pedidos] ADD CONSTRAINT [FK_Pedidos_Cupons_CupomId] FOREIGN KEY ([CupomId]) REFERENCES [Cupons] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261126144934_IntegrarCuponsPedidos', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Produtos] ADD [Destaque] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261127173555_AdicionarDestaqueProduto', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261201172732_AdicionarEnumStatusPedido', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Clientes] ADD [Ativo] bit NOT NULL DEFAULT CAST(0 AS bit);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261202144412_AdicionarClienteAtivo', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [ItensPedido] ADD [VarianteProdutoId] int NULL;

ALTER TABLE [ItensCarrinho] ADD [VarianteProdutoId] int NULL;

CREATE TABLE [VariantesProdutos] (
    [Id] int NOT NULL IDENTITY,
    [ProdutoId] int NOT NULL,
    [Nome] nvarchar(450) NOT NULL,
    [Preco] decimal(18,2) NOT NULL,
    [Estoque] int NOT NULL,
    [Ativo] bit NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    [DataModificacao] datetime2 NULL,
    CONSTRAINT [PK_VariantesProdutos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_VariantesProdutos_Produtos_ProdutoId] FOREIGN KEY ([ProdutoId]) REFERENCES [Produtos] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_ItensPedido_VarianteProdutoId] ON [ItensPedido] ([VarianteProdutoId]);

CREATE INDEX [IX_ItensCarrinho_VarianteProdutoId] ON [ItensCarrinho] ([VarianteProdutoId]);

CREATE UNIQUE INDEX [IX_VariantesProdutos_ProdutoId_Nome] ON [VariantesProdutos] ([ProdutoId], [Nome]);

ALTER TABLE [ItensCarrinho] ADD CONSTRAINT [FK_ItensCarrinho_VariantesProdutos_VarianteProdutoId] FOREIGN KEY ([VarianteProdutoId]) REFERENCES [VariantesProdutos] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [ItensPedido] ADD CONSTRAINT [FK_ItensPedido_VariantesProdutos_VarianteProdutoId] FOREIGN KEY ([VarianteProdutoId]) REFERENCES [VariantesProdutos] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261203123747_AdicionarVariantesProduto', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [ItensPedido] ADD [NomeVariante] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261203124913_AdicionarNomeVarianteItemPedido', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [ImagensProdutos] (
    [Id] int NOT NULL IDENTITY,
    [ProdutoId] int NOT NULL,
    [ImagemUrl] nvarchar(2048) NOT NULL,
    [Ordem] int NOT NULL,
    [DataCriacao] datetime2 NOT NULL,
    CONSTRAINT [PK_ImagensProdutos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ImagensProdutos_Produtos_ProdutoId] FOREIGN KEY ([ProdutoId]) REFERENCES [Produtos] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_ImagensProdutos_ProdutoId_Ordem] ON [ImagensProdutos] ([ProdutoId], [Ordem]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261203143407_AdicionarGaleriaImagensProduto', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [RefreshTokens] (
    [Id] int NOT NULL IDENTITY,
    [UsuarioId] nvarchar(450) NOT NULL,
    [TokenHash] nvarchar(64) NOT NULL,
    [FamiliaId] uniqueidentifier NOT NULL,
    [CriadoEmUtc] datetime2 NOT NULL,
    [ExpiraEmUtc] datetime2 NOT NULL,
    [RevogadoEmUtc] datetime2 NULL,
    [SubstituidoPorTokenHash] nvarchar(64) NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_AspNetUsers_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_RefreshTokens_FamiliaId] ON [RefreshTokens] ([FamiliaId]);

CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);

CREATE INDEX [IX_RefreshTokens_UsuarioId] ON [RefreshTokens] ([UsuarioId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261204123220_AdicionarRefreshTokens', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Pedidos] ADD [CupomUtilizado] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Pedidos] ADD [DataExpiracao] datetime2 NULL;

ALTER TABLE [Pedidos] ADD [EstoqueBaixado] bit NOT NULL DEFAULT CAST(0 AS bit);


                UPDATE [Pedidos]
                SET
                    [EstoqueBaixado] = 1,
                    [CupomUtilizado] = CASE
                        WHEN [CupomId] IS NOT NULL THEN 1
                        ELSE 0
                    END,
                    [DataExpiracao] = CASE
                        WHEN [Status] = 'Pendente'
                            THEN DATEADD(MINUTE, 20, [DataCriacao])
                        ELSE NULL
                    END;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261204173416_AdicionarControleExpiracaoPedido', N'10.0.14');

COMMIT;
GO
