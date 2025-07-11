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
        fretboard: fretboard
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
  <div>Guitar Fretboard</div>
</template>
