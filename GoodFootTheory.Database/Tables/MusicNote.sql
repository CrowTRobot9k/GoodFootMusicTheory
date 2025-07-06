CREATE TABLE [dbo].[MusicNote]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
	[NoteName] nvarchar (50) NULL,
	CONSTRAINT [PK_dbo.MusicNote] PRIMARY KEY CLUSTERED ([Id] ASC)

)
