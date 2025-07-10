<script lang="ts">
  import { defineComponent } from 'vue';

  type Forecasts = {
    date: string,
    temperatureC: string,
    temperatureF: string,
    summary: string
  }[];

  interface Data {
        loading: boolean,
        post: null | Forecasts
  }

  export default defineComponent({
    data(): Data {
      return {
        loading: true,
        post: null
      };
    },
    async created() {
      // fetch the data when the view is created and the data is
      // already being observed
      await this.fetchData();
    },
    watch: {
      // call again the method if the route changes
      '$route': 'fetchData'
    },
    methods: {
      async fetchData() {
        this.post = null;
        this.loading = true;

        var response = await fetch('weatherforecast');
        if (response.ok) {
          this.post = await response.json();
          this.loading = false;
        }
      }
    },
  });
</script>

<template>
  <div v-if="loading" class="text-center">
    <v-progress-circular color="primary"
                         indeterminate>
    </v-progress-circular>
    </div>
</template>

