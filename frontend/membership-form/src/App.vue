<template>
  <router-view />
</template>
<script>
export default {
  watch: {
    // eslint-disable-next-line no-unused-vars
    // $route(to, from) {
    //   document.title = to?.meta?.title || '位元堂會員系統';
    // }
  }
}
</script>
<style>
/* #app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  text-align: center;
  color: #2c3e50;
} */

#app {
  font-family: Arial, sans-serif;
  background-color: #F6821F;
  padding: 20px;
  min-height: 100vh;
}
</style>
