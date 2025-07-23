import * as Tone from 'tone'
import { InstrumentNames } from '../types/constants/InstrumentNames'
import { distinct } from '../util/util.js'
export default class MusicPlayer
{
  instrumentName: string = "piano";
  pathToSamples: string = "../assets/instrument-samples/";
  audioUrls: string[] = [];
  noteMapping: []
  constructor(instrumentName: string)
  {
    this.instrumentName = instrumentName;
    const audioFiles = this.getAudioUrls(instrumentName);
    const audioUrls = Object.values(audioFiles).map(module => module.default);
    this.noteMapping = this.mapUrlsToNotes(audioUrls);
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
      case InstrumentNames.PIANO:
        audioFiles = import.meta.glob('../assets/instrument-samples/piano/*.mp3', { eager: true });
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
