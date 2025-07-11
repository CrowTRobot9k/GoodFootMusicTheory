<script lang="ts">
  import { defineComponent } from 'vue';

  type Fretboard = {}[];

  interface Data {
    loading: boolean
  }

  export default defineComponent({
    data(): Data
    {
      const fretboard = {};

      return {
        loading: true,
        fretboard: fretboard,
        numStringsOptions: [4, 5, 6, 7, 8, 9, 10, 11, 12],
        numFretsOptions:[12,24]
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
      }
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
                    :items="fretBoard.allNotes"
                    item-title="noteName"
                    item-value="id"
                    variant="underlined"></v-select>
        </v-col>
        <v-col cols="2">
          <v-select label="Select Scale"
                    :items="fretBoard.allScaleNames"
                    variant="underlined"></v-select>
        </v-col>
        <v-col cols="2">
          <v-select label="Select Chord"
                    :items="fretBoard.allChordNames"
                    variant="underlined"></v-select>
        </v-col>
        <v-col cols="2">
          <v-select label="Select # Of Strings"
                    :items="numStringsOptions"
                    variant="underlined"></v-select>
        </v-col>
        <v-col cols="2">
          <v-select label="Select # Of Frets"
                    :items="numFretsOptions"
                    variant="underlined"></v-select>
        </v-col>
        <v-col cols="2">
          <v-btn size="large">View</v-btn>
        </v-col>
      </v-row>
      <!--<v-row>
        <v-col cols="12">-->
          <!-- Render the fretboard here -->
          <!-- Example: -->
          <!--<pre>{{ fretboard }}</pre>
        </v-col>
      </v-row>-->
    </v-container>
  </div>
</template>
