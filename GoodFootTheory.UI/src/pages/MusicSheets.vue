<style scoped>

</style>

<script lang="ts">
  import { defineComponent } from 'vue';
  import { ref } from 'vue';
  import { reactive } from 'vue';
  import VexFlowRenderer from '../components/VexFlowRenderer.vue'

  export default defineComponent({
    components:{
      VexFlowRenderer
    },
    data()
    {
      return
      {
      }
    }
  })
</script>

<template>
  <h1>Coming Soon!</h1>
  <VexFlowRenderer />
</template>
