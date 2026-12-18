<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { getCurrentUser, logout } from '../api/auth.js'

const router = useRouter()
const user = computed(() => getCurrentUser())

function onLogout() {
  logout()
  router.push('/login')
}
</script>

<template>
  <header>
    <h1>Аварийные заявки</h1>
    <nav>
      <router-link to="/">Список</router-link> |
      <router-link to="/new">Создать</router-link> |
      <router-link v-if="!user" to="/login">Вход</router-link>
      <span v-else>
        {{ user.login }} ({{ user.role }})
        <button type="button" @click="onLogout" style="margin-left: 8px;">Выйти</button>
      </span>
    </nav>
  </header>
</template>

<style scoped>
header {
  margin-bottom: 20px;
  padding-bottom: 10px;
  border-bottom: 2px solid #ccc;
}
nav a {
  margin-right: 12px;
  text-decoration: none;
  color: blue;
}
nav a.router-link-active {
  font-weight: bold;
  color: black;
}
</style>