<script>
  import NavBar from '../src/components/NavBar.vue';
  
  export default {
    components: {
      NavBar, // Register the component here
    },
    // ... other options
  };
</script>

<template>
  <v-app>
    <div>test</div>
      <NavBar/>
      <v-main>
        <router-view></router-view>
      </v-main>
  </v-app>
</template>

