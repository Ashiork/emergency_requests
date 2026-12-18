<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth.js'

const router = useRouter()
const form = ref({ login: '', password: '' })
const error = ref('')
const loading = ref(false)

async function onSubmit() {
  error.value = ''
  loading.value = true
  try {
    const res = await login(form.value.login, form.value.password)
    if (res.ok) {
      router.push('/')
    } else {
      error.value = res.data?.title || `Ошибка входа: ${res.status}`
    }
  } catch {
    error.value = 'Нет связи с сервером (проверьте API на :5000 и CORS)'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>

    <div v-if="error" style="color: red; margin-bottom: 12px;">
      {{ error }}
    </div>

    <form @submit.prevent="onSubmit">
      <div class="form-group">
        <label for="login">Логин</label>
        <input id="login" v-model="form.login" type="text" autocomplete="username" />
      </div>

      <div class="form-group">
        <label for="password">Пароль</label>
        <input id="password" v-model="form.password" type="password" autocomplete="current-password" />
      </div>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Входим...' : 'Войти' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
.form-group {
  margin-bottom: 15px;
  display: flex;
  flex-direction: column;
}
.form-group input {
  margin-top: 5px;
  padding: 8px;
  width: 100%;
  max-width: 400px;
}
button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>