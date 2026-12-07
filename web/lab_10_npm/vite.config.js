import { defineConfig } from 'vite';

export default defineConfig({
    base: './',
    resolve: {
        // The app and TodoItem load their templates from index.html at runtime.
        alias: [{ find: /^vue$/, replacement: 'vue/dist/vue.esm-bundler.js' }],
    },
});
