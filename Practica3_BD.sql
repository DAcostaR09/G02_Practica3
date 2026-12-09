USE [master]
GO

CREATE DATABASE [Practica3_BD]
GO

USE [Practica3_BD]
GO

CREATE TABLE [dbo].[Principal](
	[IdCompra] [int] IDENTITY(1,1) NOT NULL,
	[Descripcion] [nvarchar](200) NOT NULL,
	[Precio] [decimal](18, 2) NOT NULL,
	[Saldo] [decimal](18, 2) NOT NULL,
	[Estado] [nvarchar](20) NOT NULL,
 CONSTRAINT [PK_Principal] PRIMARY KEY CLUSTERED ([IdCompra] ASC),
 CONSTRAINT [CK_Principal_Estado] CHECK ([Estado] IN ('Pendiente', 'Cancelado')),
 CONSTRAINT [CK_Principal_Saldo] CHECK ([Saldo] >= 0 AND [Saldo] <= [Precio])
)
GO

CREATE TABLE [dbo].[Abonos](
	[IdAbono] [int] IDENTITY(1,1) NOT NULL,
	[IdCompra] [int] NOT NULL,
	[Monto] [decimal](18, 2) NOT NULL,
	[Fecha] [datetime] NOT NULL CONSTRAINT [DF_Abonos_Fecha] DEFAULT (GETDATE()),
 CONSTRAINT [PK_Abonos] PRIMARY KEY CLUSTERED ([IdAbono] ASC),
 CONSTRAINT [FK_Abonos_Principal] FOREIGN KEY ([IdCompra]) REFERENCES [dbo].[Principal] ([IdCompra]),
 CONSTRAINT [CK_Abonos_Monto] CHECK ([Monto] > 0)
)
GO

SET IDENTITY_INSERT [dbo].[Principal] ON
GO

INSERT INTO [dbo].[Principal] ([IdCompra], [Descripcion], [Precio], [Saldo], [Estado]) VALUES
(1, N'Laptop Lenovo IdeaPad', 450000.00, 300000.00, N'Pendiente'),
(2, N'Monitor Samsung 24 pulgadas', 120000.00, 120000.00, N'Pendiente'),
(3, N'Teclado mecánico', 35000.00, 0.00, N'Cancelado'),
(4, N'Mouse inalámbrico', 18000.00, 8000.00, N'Pendiente'),
(5, N'Silla ergonómica', 95000.00, 0.00, N'Cancelado'),
(6, N'Audífonos Bluetooth', 42000.00, 42000.00, N'Pendiente'),
(7, N'Impresora HP', 78000.00, 0.00, N'Cancelado')
GO

SET IDENTITY_INSERT [dbo].[Principal] OFF
GO

INSERT INTO [dbo].[Abonos] ([IdCompra], [Monto]) VALUES
(1, 100000.00),
(1, 50000.00),
(3, 20000.00),
(3, 15000.00),
(4, 10000.00),
(5, 95000.00),
(7, 50000.00),
(7, 28000.00)
GO

CREATE PROCEDURE [dbo].[sp_ConsultarCompras]
AS
BEGIN

	SELECT	IdCompra,
			Descripcion,
			Precio,
			Saldo,
			Estado
	FROM	dbo.Principal
	ORDER BY CASE WHEN Estado = 'Pendiente' THEN 0 ELSE 1 END,
			 IdCompra

END
GO

CREATE PROCEDURE [dbo].[sp_ConsultarSaldoCompra]
	@IdCompra int
AS
BEGIN

	SELECT	IdCompra,
			Descripcion,
			Precio,
			Saldo,
			Estado
	FROM	dbo.Principal
	WHERE	IdCompra = @IdCompra

END
GO

CREATE PROCEDURE [dbo].[sp_RegistrarAbono]
	@IdCompra int,
	@Monto decimal(18, 2)
AS
BEGIN

	SET NOCOUNT ON
	SET XACT_ABORT ON

	DECLARE @Registrado int

	BEGIN TRANSACTION

	UPDATE	dbo.Principal
	SET		Saldo = Saldo - @Monto,
			Estado = CASE WHEN Saldo - @Monto = 0 THEN N'Cancelado' ELSE N'Pendiente' END
	WHERE	IdCompra = @IdCompra
		AND	Estado = N'Pendiente'
		AND	@Monto > 0
		AND	Saldo >= @Monto

	SET @Registrado = @@ROWCOUNT

	IF @Registrado = 1
		INSERT INTO dbo.Abonos (IdCompra, Monto)
		VALUES (@IdCompra, @Monto)

	COMMIT TRANSACTION

	SELECT @Registrado AS Registrado

END
GO
