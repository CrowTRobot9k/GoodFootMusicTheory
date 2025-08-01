<script >
  import { ref, computed, unref } from 'vue';
  import { useDisplay } from 'vuetify';
  import { defineComponent } from 'vue'

  export default defineComponent({
    setup() {
      const drawer = ref(false);
      const display = useDisplay();
      const isMobile = computed(() => unref(display.mobile));

      return {
        drawer,
        display,
        isMobile
      }
    }
  })
</script>

<template>
  <v-app-bar>
    <v-app-bar-nav-icon class="menu-icon"
                        @click.stop="drawer = !drawer"
                        v-if="isMobile"></v-app-bar-nav-icon>
    <v-app-bar-title><router-link to="/">Good Foot Music Theory</router-link></v-app-bar-title>
    <div v-if="!isMobile" class="menu-items">
      <v-btn value="guitarFretBoard">
        <v-icon icon="mdi-guitar-electric"></v-icon>
        <router-link to="/guitarfretboard">Guitar Fretboard</router-link>
      </v-btn>
      <v-btn value="recent">
        <v-icon icon="mdi-music-box-multiple-outline"></v-icon>
        <router-link to="/musicsheets">Music Sheets</router-link>
      </v-btn>
    </div>
  </v-app-bar>
  <v-navigation-drawer v-model="drawer"
                       absolute
                       temporary>
    <v-list-item prepend-icon="mdi-guitar-electric">
      <router-link to="/guitarfretboard">Guitar Fretboard</router-link>
    </v-list-item>
    <v-list-item prepend-icon="mdi-music-box-multiple-outline">
      <router-link to="/musicsheets">Music Sheets</router-link>
    </v-list-item>
  </v-navigation-drawer>
</template>
