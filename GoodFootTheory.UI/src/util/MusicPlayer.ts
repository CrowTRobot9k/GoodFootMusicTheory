import * as Tone from 'tone'
import { InstrumentNames } from '../types/constants/InstrumentNames'
import { distinct } from '../util/util.js'
import type { MusicNote } from '../types/MusicNote'
import type { FretNote } from '../types/FretNote'
import { NoteLength, NoteLengthValues } from '../types/constants/NoteLengths.js'

export default class MusicPlayer
{
  instrumentName: string = "piano";
  pathToSamples: string = "../assets/instrument-samples/";
  audioUrls: string[] = [];
  noteMapping: [];
  fretPlayInterval: number | undefined;
  constructor(instrumentName: string, bpm: number)
  {
    this.setInstrument(instrumentName);
    this.setBpm(bpm);
  }
  setInstrument(instrumentName: string)
  {
    this.instrumentName = instrumentName;
    const audioFiles = this.getAudioUrls(instrumentName);
    const audioUrls = Object.values(audioFiles).map(module => module.default);
    this.noteMapping = this.mapUrlsToNotes(audioUrls);
  }
  setBpm(bpm: number)
  {
    Tone.getTransport().bpm.value = bpm;
  }
  getBpm():number
  {
    return Tone.getTransport().bpm.value;
  }
  getLengthOfNotePlayback(noteLength: NoteLength): number
  {
    const bpm = this.getBpm();
    const msPerBeat = (60 / bpm) * 1000;
    const beatsInNote = 4 / NoteLengthValues[noteLength];
    const lengthOfNote = msPerBeat * beatsInNote;

    return lengthOfNote;
  }
  getLengthOfNotesPlayback(notes: MusicNote[], noteLength: NoteLength): number
  {
    const lengthOfNote = this.getLengthOfNotePlayback(noteLength);
    const msOfNotes = lengthOfNote * notes.length;
    return msOfNotes;
  }
  playNote(note: string, duration: string): void
  {
    const sampler = new Tone.Sampler({
      urls: this.noteMapping,
      release: 1,
    }).toDestination();

    Tone.loaded().then(() => {
      sampler.triggerAttackRelease(note, duration);
    });
  }
  playFretNote(note: MusicNote, noteLength: NoteLength): void
  {
    const sampler = new Tone.Sampler({
      urls: this.noteMapping,
      release: 1,
    }).toDestination();

    const duration = NoteLengthValues[noteLength] + "n";

    Tone.loaded().then(() => {
      sampler.triggerAttackRelease(this.getFormatedNote(note), duration);
    });
  }
  playNotesTogether(notes: MusicNote[], duration: string, callBack?: () => void):void
  {
    const sampler = new Tone.Sampler({
      urls: this.noteMapping,
      release: 1,
    }).toDestination();

    const formattedNotes = notes.map(n => {
      return this.getFormatedNote(n);
    });

    Tone.loaded().then(() => {
      sampler.triggerAttackRelease(formattedNotes, duration);
      if (callBack) {
        callBack();
      }
    });
  }
  getFormatedNote(note: MusicNote): string
  {
    let noteName = note.noteName;
    if (noteName.indexOf("/") > -0) {
      noteName = noteName.split("/")[0];
    }
    return `${noteName}${note.octave}`;
  }
  playFretNotes(notes: FretNote[], noteLength: NoteLength, fretBoard, callBack?: () => void): void {

    const lengthOfNote = this.getLengthOfNotePlayback(noteLength);

    let i = 0;
    this.fretPlayInterval = setInterval(() => {
      if (i <= notes.length && i > 0) {
        const p = notes[i - 1];
        fretBoard.guitar.guitarStrings[p.str].frets[p.fret].isActive = false;
      }

      if (i < notes.length) {
        const f = notes[i];
        fretBoard.guitar.guitarStrings[f.str].frets[f.fret].isActive = true;
        this.playFretNote(notes[i],noteLength)
      }

      i++;
      if (i > notes.length) {
        clearInterval(this.fretPlayInterval);
        this.fretPlayInterval = undefined;
        if (callBack) {
          callBack();
        }
      }
    }, lengthOfNote)
  }
  playNotes(notes: MusicNote[], noteLength: NoteLength): void
  {
    const sampler = new Tone.Sampler({
      urls: this.noteMapping,
      release: 1,
    }).toDestination();

    const formattedNotes = notes.map(n => {
      return this.getFormatedNote(n);
    });

    const duration = NoteLengthValues[noteLength] + "n";

    Tone.loaded().then(() =>
    {

      const seq = new Tone.Sequence((time, note) => {
        sampler.triggerAttackRelease(note, duration, time);
      }, formattedNotes, duration);

      seq.loop = false;
      seq.start(0);
      Tone.getTransport().start();

      const playBackLength = this.getLengthOfNotesPlayback(notes, noteLength);

      setTimeout(() => {
        seq.clear();
        Tone.getTransport().stop();
      }, playBackLength); 

    });
  }
  stopPlayback(callBack?: () => void): void {
    Tone.getTransport().stop();
    Tone.getTransport().position = 0;
    Tone.getTransport().cancel();
    if (this.fretPlayInterval) {
      clearInterval(this.fretPlayInterval);
      this.fretPlayInterval = undefined;
    }
    if (callBack) {
      callBack();
    }
  }
  getAudioUrls(instrumentName: string)
  {
    let audioFiles: Record<string, string> = {};
    switch (instrumentName)
    {
      case InstrumentNames.GUITAR_ACOUSTIC:
        audioFiles = import.meta.glob('../assets/instrument-samples/guitar-acoustic/*.mp3', { eager: true });
        break;
      case InstrumentNames.GUITAR_ELECTRIC:
        audioFiles = import.meta.glob('../assets/instrument-samples/guitar-electric/*.mp3', { eager: true });
        break;
      case InstrumentNames.GUITAR_NYLON:
        audioFiles = import.meta.glob('../assets/instrument-samples/guitar-nylon/*.mp3', { eager: true });
        break;
      case InstrumentNames.BASS:
        audioFiles = import.meta.glob('../assets/instrument-samples/bass-electric/*.mp3', { eager: true });
        break;
      case InstrumentNames.PIANO:
        audioFiles = import.meta.glob('../assets/instrument-samples/piano/*.mp3', { eager: true });
        break;
      default:
        audioFiles = import.meta.glob('../assets/instrument-samples/guitar-acoustic/*.mp3', { eager: true });
        break;
    }

    return audioFiles;
  }
  mapUrlsToNotes(urls: string[])
  {
    let noteMapping = {};

    let distinctNotes = urls.map(m => m.split('/').pop().split('.')[0]).filter(distinct);
    let fullUrl = urls[0].split('/');
    fullUrl.pop();
    let baseUrl = fullUrl.join("/");

    distinctNotes.forEach(f => {
      noteMapping[f.replace("s","#")] = baseUrl + `/${f}.mp3`;
    });

    return noteMapping;
  }


}
