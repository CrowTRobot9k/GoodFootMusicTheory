--delete from MusicNote
 create table #notes
 (
	Id int,
	NoteName Nvarchar(50)
)

insert into #notes values
	(1,'C'),
	(2,'C#/Db'),
	(3,'D'),
	(4,'D#/Eb'),
	(5,'E'),
	(6,'F'),
	(7,'F#/Gb'),
	(8,'G'),
	(9,'G#/Ab'),
	(10,'A'),
	(11,'A#/Bb'),
	(12,'B')

create table #octaves
(
	Octave INT
)

insert into #octaves values
(0),
(1),
(2),
(3),
(4),
(5),
(6),
(7),
(8),
(9),
(10)

--select ROW_NUMBER() over (order by o.Octave, n.NoteName) Id, n.NoteName,o.Octave
--from #notes n 
--join #octaves o 
--on 1=1

merge MusicNote as t
using 
(
	select ROW_NUMBER() over (order by o.Octave, n.Id) Id, n.NoteName,o.Octave
	from #notes n 
	join #octaves o 
	on 1=1
) as s (Id,NoteName,Octave)
on t.Id = s.Id
when not matched then
insert (Id,NoteName,Octave)
values (s.Id,s.NoteName,Octave);

drop table if exists #notes
drop table if exists #octaves

--select * from MusicNote


merge MusicKey as t
using 
(
	values 
	('Major'),
	('Minor'),
	('Gypsy Major'),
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
	('Melodic Minor'),
	('Harmonic Minor'),
	('Gypsy Major'),
	('Gypsy Minor'),
	('Pentatonic Minor'),
	('Pentatonic Major'),
	('Pentatonic Blues')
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

insert into #scaleNotes 
values
('Melodic Minor',2),
('Melodic Minor',1),
('Melodic Minor',2),
('Melodic Minor',2),
('Melodic Minor',2),
('Melodic Minor',2),
('Melodic Minor',1) 

insert into #scaleNotes values
('Harmonic Minor',2),
('Harmonic Minor',1),
('Harmonic Minor',2),
('Harmonic Minor',2),
('Harmonic Minor',1),
('Harmonic Minor',3),
('Harmonic Minor',1)

insert into #scaleNotes values
('Gypsy Major',1),
('Gypsy Major',3),
('Gypsy Major',1),
('Gypsy Major',2),
('Gypsy Major',1),
('Gypsy Major',3),
('Gypsy Major',1)

insert into #scaleNotes values
('Gypsy Minor',2),
('Gypsy Minor',1),
('Gypsy Minor',3),
('Gypsy Minor',1),
('Gypsy Minor',1),
('Gypsy Minor',3),
('Gypsy Minor',1)

insert into #scaleNotes values
('Pentatonic Major',2),
('Pentatonic Major',2),
('Pentatonic Major',3),
('Pentatonic Major',2),
('Pentatonic Major',3)

insert into #scaleNotes values
('Pentatonic Minor',3),
('Pentatonic Minor',2),
('Pentatonic Minor',2),
('Pentatonic Minor',3),
('Pentatonic Minor',2)

insert into #scaleNotes values
('Pentatonic Blues',3),
('Pentatonic Blues',2),
('Pentatonic Blues',1),
('Pentatonic Blues',1),
('Pentatonic Blues',3),
('Pentatonic Blues',2)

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
	('Minor'),
	('Diminished'),
	('Augmented')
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

insert into #chordNotes values
('Diminished',3),
('Diminished',3)

insert into #chordNotes values
('Augmented',4),
('Augmented',4)

merge ChordNote as t
using 
(
	select c.Id, cn.ChordName, cn.Interval
	from #chordNotes cn
	join Chord c on cn.ChordName = c.ChordName
) as s
on t.ChordId = s.Id 
when not matched then insert
(
	ChordId,
	Interval
)
values (s.Id,
	s.Interval);

drop table if exists #chordNotes




