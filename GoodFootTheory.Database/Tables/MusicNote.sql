CREATE TABLE [dbo].[MusicNote]
(
	[Id] INT NOT NULL,
	[NoteName] nvarchar (50) NULL,
	[Octave] INT NULL, 
    CONSTRAINT [PK_dbo.MusicNote] PRIMARY KEY CLUSTERED ([Id] ASC)

)
