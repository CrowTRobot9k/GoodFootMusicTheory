import { createRouter, createWebHistory } from 'vue-router';
import HomePage from './src/pages/HomePage.vue';
import GuitarFretboard from './src/pages/GuitarFretboard.vue';
import DrumSheets from './src/pages/DrumSheets.vue';

const routes = [
  {
    path: '/',
    name: 'home',
    component: HomePage,
  },
  {
    path: '/guitarfretboard',
    name: 'guitarfretboard',
    component: GuitarFretboard,
  },
  {
    path: '/drumsheets',
    name: 'drumsheets',
    component: DrumSheets,
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;
