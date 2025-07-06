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

select 'Major',s.* into #scaleNotes
from 
(
	select 2,2,1,2,2,2,1	
)s

select 'Minor',s.* into #scaleNotes
from 
(
	select 2,1,2,2,1,2,2	
)s

select 'HarmonicMinor',s.* into #scaleNotes
from 
(
	select 2,1,2,2,1,3,2	
)s

select 'Minor',s.* into #scaleNotes
from 
(
	select 3,2,1,1,3,2	
)s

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

select 'Major',s.* into #chordNotes
from 
(
	select 4,3	
)s

select 'Minor',s.* into #chordNotes
from 
(
	select 4,3	
)s

merge ChordNote as t
using 
(
	select s.Id, cn.ChordName, cn.Interval
	from #chordNotes cn
	join Chord c on cn.ChordName = s.ChordName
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




