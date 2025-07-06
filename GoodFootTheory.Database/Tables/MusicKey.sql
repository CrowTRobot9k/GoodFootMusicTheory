CREATE TABLE [dbo].[MusicKey]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
	[MusicKey] nvarchar (50) NULL,
	CONSTRAINT [PK_dbo.MusicKey] PRIMARY KEY CLUSTERED ([Id] ASC)
)
