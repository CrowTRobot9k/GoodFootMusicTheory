
<style >
  @import url('https://fonts.googleapis.com/css?family=Lato:100,300,400');

  .guitar-fretboard {
    --fretboard-height: 300;
    --number-of-strings: 6;
    --string-height: 5;
    --half-string-height: calc(var(--string-height) / 2);
    --string-top-position: calc(var(--fretboard-height) / var(--number-of-strings) / 2 - var(--half-string-height));
    --double-fretmark-position-1: calc(var(--fretboard-height) * 0.25);
    --double-fretmark-position-2: calc(var(--fretboard-height) * 0.75);
    --noteDotOpacity: 1;
  }

  * {
    margin: 0;
    padding: 0;
  }

  body {
    background: #353535;
    font-family: Lato, sans-serif;
  } 

  .settings {
    display: flex;
    color: #fff;
    padding: 20px;
    border-bottom: 1px solid #444;
    background: #282828;
  }

  .accidental-selector {
    margin-left: 20px;
  }

  input[type=number]::-webkit-inner-spin-button, input[type=number]::-webkit-outer-spin-button {
    opacity: 1;
  }

  label {
    margin: 0 10px;
  }

  .fretboard {
/*    flex:1;
*/    display: flex;
    flex-direction: column;
    background: #be975b url(.././src/assets/wood-pattern.png);
/*    width: 100%;
*/    min-width: 1500px;
    height: calc(var(--fretboard-height) * 1px);
  }


  .string {
    width: 100%;
    height: 100%;
    display: flex;
    position: relative;
  }

    .string:before {
      content: '';
      width: 100%;
      height: calc(var(--string-height) * 1px);
      background: linear-gradient(#625d5d, #aaaaaa);
      box-shadow: 76px 3px 10px #ba765e;
      z-index: 1;
      position: absolute;
      top: 22px;
      top: calc(var(--string-top-position) * 1px);
    }

  .fnum-container {
    display: flex; /* Enables flexbox */
    width: 100%; /* Optional: Ensures container takes full width */
  }

  .fnum-spacer {
    display: flex;
    justify-content: space-around;
    width: 10%;
  }
  .fret-numbers {
    display: flex;
    justify-content: space-around;
    width: 90%;
    min-width: 1500px;
    height: 30px;
  }
  .fret-number {
    display: flex;
    flex: 1;
    justify-content: center;
    align-items: center;
    position: relative;
  }
  .fret-number:first-child {
    display: flex;
    min-width: 76px;
    flex-grow: 0;
    flex-shrink: 0;
  }

  .note-fret {
    display: flex;
    flex: 1;
    border-right: 10px solid;
    border-image: linear-gradient(to left, #777, #bbb, #777) 1 100%;
    justify-content: center;
    align-items: center;
    position: relative;
  }

    .note-fret:first-child {
      display: flex;
      flex: 1;
      background: #161717;
      min-width: 76px;
      border-right: 12px solid;
      flex-grow: 0;
      flex-shrink: 0;
      border-image: linear-gradient(to left, #bbb, #fff, #bbb) 1 100%;
    }

    .note-fret:before {
      content: attr(data-note);
      width: 33px;
      height: 33px;
      border-radius: 50%;
      line-height: 33px;
      text-align: center;
      /*background: #0066ff;*/
      z-index: 2;
      color: #ffffff;
      opacity: var(--noteDotOpacity);
    }



  .scale-note:before {
    background: #0066ff;
  }

  .chord-note:before {
    background: red;
  }

  .active-note:before {
      background:green;
  }

  .is-active:before {
      background: yellow;
  }

  .single-fretmark:after, .double-fretmark:before, .double-fretmark:after {
    content: "";
    position: absolute;
    height: 20px;
    width: 20px;
    border-radius: 50%;
    background: #806233;
  }

  .single-fretmark:after {
    top: calc(var(--fretboard-height) / 2 * 1px);
    transform: translate(0, -50%);
  }

  .double-fretmark:before {
    top: calc(var(--double-fretmark-position-1) * 1px);
    transform: translate(-140%, -50%);
  }

  .double-fretmark:after {
    top: calc(var(--double-fretmark-position-2) * 1px);
    transform: translate(-140%, -50%);
  }

  .note-name-section {
    width: 100%;
    color: #fff;
    font-weight: 100;
    font-size: 2.5em;
    display: flex;
    justify-content: center;
  }

    .note-name-section span {
      padding: 10px;
      cursor: pointer;
    }

      .note-name-section span:hover {
        color: #00baba;
      }
 

  .g-container {
    display: flex; /* Enables flexbox */
    width: 100%; /* Optional: Ensures container takes full width */
  }

  .guitar-neck {
    width: 90%; 
  }

  .tuners {
    display: flex;
    flex-direction: column;
    width: 10%;
    height: calc(var(--fretboard-height) * 1px);
  }

  .tuner {
    display: flex;
    flex-direction: row;
    width: 100%;
    height: 100%;
    /* font-size: 10px;*/
  }

  .note-tuner {
      width:50%;
  }
  

/*  .small-select {
    min-height: 10px;
  }*/

  .tuners .v-input__control {
    height: 0px;
  }
</style>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { ref } from 'vue';
  import { reactive } from 'vue';
  import * as Tone from "tone";
  import MusicPlayer from '../util/MusicPlayer'
  import { InstrumentNames } from '../types/constants/InstrumentNames'
  import { NoteLength, NoteLengthValues } from '../types/constants/NoteLengths.js'
  import { getPropValues } from '../util/util.js'

  type Fretboard = {}[];

  interface GetFretBoardModel {
    currentKeyName: string;
    currentChordName: string;
    currentScaleName: string;
    openStringNoteNames: [];
    numberOfStrings: number;
    numberOfFrets: number;
    currentString?: number;
    currentNote?: string;
    currentFret?: number;
  }

  export default defineComponent({
    data()
    {
      const fretboard = reactive
      ({ });

      const errorMessage = ref(null);

      const getParams: GetFretBoardModel = reactive({
        instrument: 'Guitar',
        resetTuning:false,
        currentKeyName: 'E',
        currentChordName: 'Major',
        currentScaleName: 'Major',
        openStringNoteNames: ['E', 'B', 'G', 'D', 'A', 'E'],
        openStringNotes:[],
        numberOfStrings: 6,
        numberOfFrets: 12,
        currentString: null,
        currentNote: null,
        currentFret: null
      });

      const musicOctaves = ref(['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '10']);
      const musicDurations = ref(
        {
          'whole': 1,
          'half': 2,
        })
      const instruments = ['Guitar', 'Bass'];

      const singleFretMarkPositions = [3, 5, 7, 9, 15, 17, 19, 21];
      const doubleFretMarkPositions = [12, 24];
      //const tuning = ['E', 'B', 'G', 'D', 'A', 'E'];

      const noteLengths = getPropValues(NoteLength);

      const musicPlayer: MusicPlayer = reactive(new MusicPlayer(InstrumentNames.GUITAR_NYLON));

      return {
        loading: true,
        scalePlaying: false,
        chordPlaying: false,
        fretboard: fretboard,
        getParams: getParams,
        numStringsOptions: [6, 7, 8, 12],
        numFretsOptions: [12, 24],
        errorMessage: errorMessage,
        singleFretMarkPositions: singleFretMarkPositions,
        doubleFretMarkPositions: doubleFretMarkPositions,
        musicPlayer: musicPlayer,
        instruments: instruments,
        musicOctaves: musicOctaves,
        noteLengths: noteLengths,
        noteLength: NoteLength.Quarter,
        bpm:60
      };
    },
    async created() {

      await this.getGuitarFretboard();
    },
    watch: {
      // call again the method if the route changes
      '$route': 'getGuitarFretboard'
    },
    methods: {
      async getGuitarFretboard() {
        this.loading = true;

        var response = await fetch('/api/GuitarTheory/GetGuitarFretboard');
        if (response.ok) {
          this.fretBoard = await response.json();
          this.loading = false;
          this.getParams.openStringNotes = this.fretBoard.guitar.guitarStrings.map(str => str.stringRootNote);
        }
      },
      async viewFretboard() {
        this.loading = true;

        try {
          const response = await fetch('/api/GuitarTheory/ViewGuitarFretboard', {
            method: 'POST',
            headers: {
              'Content-Type': 'application/json'
            },
            body: JSON.stringify(this.getParams)
          });

          if (!response.ok) {
            throw new Error(await response.json());
          }

          if (response.status == 200) {
            this.fretBoard = reactive(await response.json());
            this.getParams.openStringNoteNames = this.fretBoard.guitar.guitarStrings.map(str => str.stringRootNote.noteName);
            this.getParams.openStringNotes = this.fretBoard.guitar.guitarStrings.map(str => str.stringRootNote);
            this.loading = false;
            this.getParams.resetTuning=false;
          }
        } catch (e) {
          this.errorMessage=e.message;
        } 

      },
      async resetFretboard()
      {
        this.getParams.resetTuning = true;
        await this.viewFretboard();
      },
      inputBpm(e)
      {
        this.musicPlayer.setBpm(e.target.value);
      },
      selectInstrument(value)
      {
        this.getParams.resetTuning = true;
        switch (value)
        {
          case "Guitar":
            this.getParams.numberOfStrings = 6;
            this.numStringsOptions = [6, 7, 8];
            this.musicPlayer.setInstrument("guitar-acoustic")
            break;
          case "Bass":
            this.getParams.numberOfStrings = 4;
            this.numStringsOptions = [4, 5, 6];
            this.musicPlayer.setInstrument("bass-electric")
            break;
        }
      },
      hasSingleFretmark(strIx,fretIx)
      {
        return (strIx==0  && this.singleFretMarkPositions.indexOf(fretIx) > -1)
      },
      hasDoubleFretmark(strIx,fretIx)
      {
        return (strIx==0 && this.doubleFretMarkPositions.indexOf(fretIx) > -1);
      },
      handleClickFret(event, strIx, fretIx, fretNote) {

        const elements = document.querySelectorAll('.active-note');
        // 'elements' is a NodeList, which can be iterated using forEach or a for loop
        elements.forEach(element => {
          element.classList.remove('active-note');
        });
        event.target.classList.add('active-note');
        this.getParams.currentString = strIx;
        this.getParams.currentNote = fretNote.noteName;
        this.getParams.currentFret = fretIx;

        let noteName = fretNote.noteName;
        if (noteName.indexOf("/") > -0)
        {
          noteName = fretNote.noteName.split("/")[0];
        }

        this.musicPlayer.playNote(`${noteName}${fretNote.octave}`, `${NoteLengthValues[this.noteLength]}n`)

      },
      showPlayingNotes(activeNotes)
      {
        let bpm = this.musicPlayer.getBpm();
        let msPerBeat = (60 / bpm) *1000;
        let beatsInNote = 4 / NoteLengthValues[this.noteLength];
        let lengthOfNote = msPerBeat * beatsInNote;

        let i = 0; 
        setInterval(() =>
        {
          if (i > activeNotes.length+1 || i >0) {
            let p = activeNotes[i - 1];
            this.fretBoard.guitar.guitarStrings[p.str].frets[p.fret].isActive = false;
          }

          if (i < activeNotes.length)
          {
            let f = activeNotes[i];
            this.fretBoard.guitar.guitarStrings[f.str].frets[f.fret].isActive = true;
            i++;
          }

        }, lengthOfNote )        
      },
      async playScale()
      {
        this.scalePlaying = !this.scalePlaying;
        if (this.scalePlaying) {
          let notesInScale = [];
          let startFret = this.getParams.currentFret || 0;
          for (let s = this.fretBoard.guitar.guitarStrings.length-1; s >= 0; s--)
          {
            let str = this.fretBoard.guitar.guitarStrings[s];
            for (let i = startFret; i < str.frets.length; i++) {
              if (i == startFret + 5) {
                break;
              }

              let fretNote = str.frets[i].fretNote;
              if (str.frets[i].cssClass.indexOf("scale-note") > -1 && !notesInScale.some(s => s.noteName == fretNote.noteName && s.octave == fretNote.octave)) {
                fretNote.str = s;
                fretNote.fret = i;
                notesInScale.push(fretNote);
              }
            }
          };

          let vueObj = this;
          this.musicPlayer.playFretNotes(notesInScale, this.noteLength, this.fretBoard, function ()
          {
            vueObj.scalePlaying = !vueObj.scalePlaying;
          });
        }
        else
        {
          this.musicPlayer.stopPlayback();
        }
      },
      playChord()
      {
        this.chordPlaying = !this.chordPlaying;
        if (this.chordPlaying) {
          this.chordPlaying = !this.chordPlaying;
          let notesInChord = this.fretBoard.guitar.guitarStrings.flatMap(s => s.frets).filter(f => f.cssClass.indexOf("chord-note") > -1);
          if (notesInChord && notesInChord.length > 0) {
            let fretNotes = notesInChord.map(m => m.fretNote);
            this.musicPlayer.playNotesTogether(fretNotes, `${NoteLengthValues[this.noteLength]}n`);
            this.chordPlaying = !this.chordPlaying;
          }
        }
        else {
          this.musicPlayer.stopPlayback();
        }
      }
    },
  })

</script>

<template>
  <div class="guitar-fretboard">
    <div v-if="loading" class="text-center">
      <v-container class="">
        <v-row>
          <v-col cols="12">
            <v-col align-self="center">
              <v-progress-circular color="primary"
                                   indeterminate>
              </v-progress-circular>
            </v-col>
          </v-col>
        </v-row>
      </v-container>
    </div>
    <div v-else>
      <v-container class="">
        <v-row>
          <v-col cols="2">
            <v-select label="Select Key"
                      v-model="getParams.currentKeyName"
                      :items="fretBoard.allNoteNames"
                      variant="underlined"></v-select>
          </v-col>
          <v-col cols="2">
            <v-select label="Select Scale"
                      v-model="getParams.currentScaleName"
                      :items="fretBoard.allScaleNames"
                      variant="underlined"></v-select>
          </v-col>
          <v-col cols="2">
            <v-select label="Select Chord"
                      v-model="getParams.currentChordName"
                      :items="fretBoard.allChordNames"
                      variant="underlined"></v-select>
          </v-col>
          <v-col cols="2">
            <v-select label="Select Instrument"
                      v-model="getParams.instrument"
                      :items="instruments"
                      @update:modelValue="selectInstrument"
                      variant="underlined"></v-select>
          </v-col>
          <v-col cols="2">
            <v-select label="Select # Of Strings"
                      v-model="getParams.numberOfStrings"
                      :items="numStringsOptions"
                      variant="underlined"></v-select>
          </v-col>
          <v-col cols="2">
            <v-select label="Select # Of Frets"
                      v-model="getParams.numberOfFrets"
                      :items="numFretsOptions"
                      variant="underlined"></v-select>
          </v-col>
        </v-row>
        <v-row>
          <v-col cols="2">
            <v-select label="Select Note Length"
                      v-model="noteLength"
                      :items="noteLengths"
                      variant="underlined"></v-select>
          </v-col>
          <v-col cols="2" class="text-left">
            <v-number-input label="BPM"
                            v-model="bpm"
                            @input="inputBpm"
                            control-variant="stacked"
                            reverse></v-number-input>
          </v-col>
          <v-col cols="2" class="text-left">
            <v-btn size="large" @click="playScale">
            <v-icon>{{scalePlaying ?'mdi-stop':'mdi-play'}}</v-icon>
            Play Scale
            </v-btn>
          </v-col>
          <v-col cols="2" class="text-left">
            <v-btn size="large" @click="playChord">
              <v-icon>{{chordPlaying ?'mdi-stop':'mdi-play'}}</v-icon>
              Play Chord
            </v-btn>
          </v-col>
          <v-col cols="2" class="text-right">
            <v-btn size="large" @click="viewFretboard">View</v-btn>
          </v-col>
          <v-col cols="2" class="text-right">
            <v-btn size="large" @click="resetFretboard">Reset</v-btn>
          </v-col>
        </v-row>
        <v-row>
          <v-col cols="12" class="text-left">
            <v-label>* Click a fret to choose a starting note.</v-label>
          </v-col>
        </v-row>
      </v-container>
      <div class="fnum-container">
        <div class="fnum-spacer">
          <v-label>
            Note
          </v-label>
          <v-label>
            Octave
          </v-label>
        </div>
        <div class="fret-numbers">
          <div v-for="n in fretBoard.numberOfFrets" class="fret-number">{{ n-1 }}</div>
        </div>
      </div>
      <div class="g-container">
        <div class="tuners">
            <div v-for="(guitarStr, strIx) in fretBoard.guitar.guitarStrings" class="tuner">
              <div class="note-tuner">
                <v-select v-model="getParams.openStringNotes[strIx].noteName"
                          class="small-select"
                          :items="fretBoard.allNoteNames">
                </v-select>
              </div>
              <div class="note-tuner">
                <v-select v-model="getParams.openStringNotes[strIx].octave"
                          class="small-select"
                          :items="musicOctaves">
                </v-select>
              </div>
          </div>
        </div>
        <div class="guitar-neck">
          <div class="fretboard">
            <div v-for="(guitarStr, strIx) in fretBoard.guitar.guitarStrings" class="string">
              <div v-for="(fret, fretIx) in guitarStr.frets"
                   :class="['note-fret', { 'single-fretmark': hasSingleFretmark(strIx,fretIx)},{ 'is-active': fret.isActive }, fret.cssClass]"
                   :data-note="fret.fretNote.noteName"
                   @click="handleClickFret($event,strIx,fretIx,fret.fretNote)">
                <div v-if="hasDoubleFretmark(strIx,fretIx)" class="double-fretmark">
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
