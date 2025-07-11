merge MusicNote as t
using 
(
	values 
	(1,'A'),
	(2,'A#/Bb'),
	(3,'B'),
	(4,'C'),
	(5,'C#/Db'),
	(6,'D'),
	(7,'D#/Eb'),
	(8,'E'),
	(9,'F'),
	(10,'F#/Gb'),
	(11,'G'),
	(12,'G#/Ab')
) as s (Id,NoteName)
on t.Id = s.Id
when not matched then
insert (Id,NoteName)
values (s.Id,s.NoteName);

merge MusicKey as t
using 
(
	values 
	('Major'),
	('Minor'),
	('Harmonic Minor'),
	('Pentatonic')
) as s (MusicKey)
on t.MusicKey = s.MusicKey
when not matched then
insert (MusicKey)
values (s.MusicKey);

merge MusicScale as t
using 
(
	values 
	('Major'),
	('Minor'),
	('Harmonic Minor'),
	('Pentatonic')
) as s (ScaleName)
on t.ScaleName = s.ScaleName
when not matched then
insert (ScaleName)
values (s.ScaleName);

CREATE TABLE #scaleNotes (
    [ScaleName] NVARCHAR(50),
    [Interval] INT
);

insert into #scaleNotes values 
('Major',2),
('Major',2),
('Major',1),
('Major',2),
('Major',2),
('Major',2),
('Major',1)

insert into #scaleNotes 
values
('Minor',2),
('Minor',1),
('Minor',2),
('Minor',2),
('Minor',1),
('Minor',2),
('Minor',2) 

insert into #scaleNotes values
('Harmonic Minor',2),
('Harmonic Minor',1),
('Harmonic Minor',2),
('Harmonic Minor',2),
('Harmonic Minor',1),
('Harmonic Minor',3),
('Harmonic Minor',2)


insert into #scaleNotes values
('Pentatonic',3),
('Pentatonic',2),
('Pentatonic',1),
('Pentatonic',1),
('Pentatonic',3),
('Pentatonic',2)

merge MusicScaleNote as t
using 
(
	select s.Id, sn.ScaleName, sn.Interval
	from #scaleNotes sn
	join MusicScale s on sn.ScaleName = s.ScaleName
) as s
on t.MusicScaleId = s.Id and t.Interval = s.Interval
when not matched then insert
(
	MusicScaleId,
	Interval
)
values (s.Id,
	s.Interval);

drop table if exists #scaleNotes

merge Chord as t
using 
(
	values 
	('Major'),
	('Minor')
) as s (ChordName)
on t.ChordName = s.ChordName
when not matched then
insert (ChordName)
values (s.ChordName);

CREATE TABLE #chordNotes (
    [ChordName] NVARCHAR(50),
    [Interval] INT
);

insert into #chordNotes values
('Major',4),
('Major',3)

insert into #chordNotes values
('Minor',3),
('Minor',4)

merge ChordNote as t
using 
(
	select c.Id, cn.ChordName, cn.Interval
	from #chordNotes cn
	join Chord c on cn.ChordName = c.ChordName
) as s
on t.ChordId = s.Id and t.Interval = s.Interval
when not matched then insert
(
	ChordId,
	Interval
)
values (s.Id,
	s.Interval);

drop table if exists #chordNotes




