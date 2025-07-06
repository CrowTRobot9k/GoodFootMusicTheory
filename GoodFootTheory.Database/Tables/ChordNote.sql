CREATE TABLE [dbo].[ChordNote]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
	[ChordId] int NOT NULL,
	[Interval] int NULL,
	CONSTRAINT [PK_dbo.ChordNote] PRIMARY KEY CLUSTERED ([Id] ASC),
	CONSTRAINT [FK_ChordNote_Chord] FOREIGN KEY ([ChordId]) REFERENCES [dbo].[Chord] ([Id])

)
