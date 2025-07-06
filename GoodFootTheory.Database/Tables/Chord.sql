CREATE TABLE [dbo].[Chord]
(
	[Id] INT IDENTITY (1, 1) NOT NULL,
	[ChordName] [nvarchar](200) NULL,
	 CONSTRAINT [PK_dbo.Chord] PRIMARY KEY CLUSTERED ([Id] ASC)
)
