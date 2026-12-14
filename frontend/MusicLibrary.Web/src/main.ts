import { createApp } from 'vue';
import { createPinia } from 'pinia';
// import Toast from "vue-toastification";
import Toast, { type PluginOptions } from 'vue-toastification';
import 'vue-toastification/dist/index.css';

import App from './App.vue';
import router from './router';
import './assets/base.css';
import './assets/components.css';
import './assets/layout.css';

const app = createApp(App);
app.use(createPinia());
app.use(router);
const options: PluginOptions = {
  // You can set your default options here
};
app.use(Toast, options);
app.mount('#app');
