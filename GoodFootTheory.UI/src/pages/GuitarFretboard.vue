
<style scoped>
  .v-text-field.v-text-field--solo .v-input__control {
    min-height: 10px !important;
  }

  .v-label {
    font-size: 10px !important;
  }

  .v-btn {
    padding: 2px !important;
    min-width:10px;
  }
</style>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { ref } from 'vue';
  import { reactive } from 'vue';

  type Fretboard = {}[];

  interface GetGuitarFretboardModel {
    currentNoteName: string;
    currentChordName: string;
    currentScaleName: string;
    openStringNoteNames: [];
    numberOfStrings: number;
    numberOfFrets: number;
  }

  export default defineComponent({
    data()
    {
      const fretboard = {};

      const errorMessage = ref(null);

      // Create a reactive object
      const getParams: GetGuitarFretboardModel = reactive({
        currentNoteName: 'E',
        currentChordName: 'Major',
        currentScaleName: 'Major',
        openStringNoteNames: [],
        numberOfStrings: 6,
        numberOfFrets: 12
      });

      const fretWidth = ref(100 / (getParams.numberOfFrets+4));
      let fretStyle = 'width:' + fretWidth.value.toFixed(2) + '%; margin:2px;';

      return {
        loading: true,
        fretboard: fretboard,
        getParams: getParams,
        numStringsOptions: [4, 5, 6, 7, 8, 9, 10, 11, 12],
        numFretsOptions: [12, 24],
        errorMessage: errorMessage,
        fretStyle: fretStyle
      };
    },
    async created() {
      // fetch the data when the view is created and the data is
      // already being observed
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
            this.fretBoard = await response.json();
            let fretWidth = ref(100 / (this.getParams.numberOfFrets + 4));
            let fretStyle = 'width:' + fretWidth.value.toFixed(2) + '%; margin:2px;';
            this.fretStyle = fretStyle;
            this.loading = false;
          }
        } catch (e) {
          this.errorMessage=e.message;
        } 

      },

    },
  })

</script>

<template>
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
                    v-model="getParams.currentNoteName"
                    :items="fretBoard.allNotes"
                    item-title="noteName"
                    item-value="id"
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
        <v-col cols="2">
          <v-btn size="large" @click="viewFretboard">View</v-btn>
        </v-col>
      </v-row>
      <v-row>
        <div v-for="n in fretBoard.numberOfFrets" :style="fretStyle" :key="n">{{ n-1 }}</div>
      </v-row>
      <v-row v-for="(guitarStr, strIx) in fretBoard.guitar.guitarStrings">
        <div v-for="(fret, fretIx) in guitarStr.frets" :style="fretStyle">
          <v-btn :class="fret.cssClass" variant="tonal" style="width:100%">
            {{fret.fretNote.noteName}}
          </v-btn>
        </div>
        <!--<div :style="fretStyle">
          <v-select v-model="guitarStr.stringRootNote"
                class="small-select"
                :items="fretBoard.allNotes"
                item-title="noteName"
                item-value="id"
                variant="outlined"></v-select>
        </div>-->
      </v-row>
    </v-container>
  </div>
</template>
