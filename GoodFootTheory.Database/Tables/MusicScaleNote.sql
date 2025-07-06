CREATE TABLE [dbo].[MusicScaleNote]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
	[MusicScaleId] int NOT NULL,
	[Interval] int NULL,
	CONSTRAINT [PK_dbo.MusicScaleNote] PRIMARY KEY CLUSTERED ([Id] ASC)
)
