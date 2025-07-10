import { createRouter, createWebHistory } from 'vue-router';
import Home from './src/pages/Home.vue';
import HelloWorld from './src/pages/HelloWorld.vue';
import DrumSheets from './src/pages/DrumSheets.vue';

const routes = [
  {
    path: '/',
    name: 'home',
    component: Home,
  },
  {
    path: '/guitarfretboard',
    name: 'guitarfretboard',
    component: HelloWorld,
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
