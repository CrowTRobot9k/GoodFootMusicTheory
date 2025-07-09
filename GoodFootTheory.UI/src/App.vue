<script setup>
  import { ref, computed, unref } from 'vue';
  import { useDisplay } from 'vuetify';


  const drawer = ref(false);
  const display = useDisplay();
  const isMobile = computed(() => unref(display.mobile));
  //export default {
  //  setup() {
  //    const drawer = ref(false)
  //    const group = ref(null)

  //    watch(group, () => {
  //      drawer.value = false
  //    })

  //    return {
  //      drawer,
  //      group
  //    };
  //  }
  //}
</script>

<template>
  <v-app>
      <v-app-bar>
        <v-app-bar-nav-icon class="menu-icon"
                            @click.stop="drawer = !drawer"
                            v-if="isMobile"></v-app-bar-nav-icon>
        <v-app-bar-title>Good Foot Music Theory</v-app-bar-title>
        <div v-if="!isMobile" class="menu-items">
          <v-btn value="guitarFretBoard">
            <v-icon icon="mdi-guitar-electric"></v-icon>
            <span>Guitar Fretboard</span>
          </v-btn>
          <v-btn value="recent">
            <v-icon icon="mdi-timer-music"></v-icon>
            <span>Drum Sheets</span>
          </v-btn>
        </div>
      </v-app-bar>
      <v-navigation-drawer v-model="drawer"
                           absolute
                           temporary>
        <v-list-item link title="Guitar Fretboard" prepend-icon="mdi-guitar-electric">
        </v-list-item>
        <v-list-item link title="Drum Sheets" prepend-icon="mdi-timer-music">
        </v-list-item>
      </v-navigation-drawer>
      <v-main>
        <router-view></router-view>
      </v-main>
  </v-app>
</template>

