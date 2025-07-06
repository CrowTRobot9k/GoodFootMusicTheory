CREATE TABLE [dbo].[MusicScale]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
	[ScaleName] nvarchar (250) NULL,
	CONSTRAINT [PK_dbo.MusicScale] PRIMARY KEY CLUSTERED ([Id] ASC)

)
