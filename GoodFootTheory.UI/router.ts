import { createRouter, createWebHistory } from 'vue-router';
import HomePage from './src/pages/HomePage.vue';
import GuitarFretboard from './src/pages/GuitarFretboard.vue';
import MusicSheets from './src/pages/MusicSheets.vue';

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
    path: '/musicsheets',
    name: 'musicsheets',
    component: MusicSheets,
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;
