<script setup>
import { ref, onMounted, computed } from 'vue'
import { getTickets, assignTicket, changeTicketStatus } from '../api/tickets.js'
import { getCurrentUser } from '../api/auth.js'
import TicketTable from '../components/TicketTable.vue'

const items = ref([])
const screen = ref('loading')
const errorMessage = ref('')
const lastCreatedId = ref(localStorage.getItem('lastCreatedId') || '')

const user = computed(() => getCurrentUser())

async function loadData() {
  screen.value = 'loading'
  try {
    const res = await getTickets()
    if (res.ok) {
      items.value = res.data
      screen.value = items.value.length === 0 ? 'empty' : 'data'
    } else {
      screen.value = 'error'
      errorMessage.value =
        res.status === 401
          ? 'Нужно войти (401). Откройте /login'
          : `Сервер вернул ошибку: ${res.status}`
    }
  } catch {
    screen.value = 'error'
    errorMessage.value = 'Нет связи с сервером. Проверьте API :5000 и CORS.'
  }
}

async function onAssign(id) {
  const brigadierId = Number(prompt('ID исполнителя (brigadier userId):', '2'))
  if (!brigadierId) return

  const res = await assignTicket(id, brigadierId)
  if (!res.ok) {
    alert(`Не удалось назначить: ${res.status}`)
    return
  }
  await loadData()
}

async function onInProgress(id) {
  const res = await changeTicketStatus(id, 'InProgress')
  if (!res.ok) {
    alert(`Не удалось сменить статус: ${res.status}`)
    return
  }
  await loadData()
}

onMounted(loadData)
</script>

<template>
  <main>
    <h2>Список заявок</h2>

    <div v-if="screen === 'loading'">Загрузка...</div>
    <div v-else-if="screen === 'error'" style="color: red;">{{ errorMessage }}</div>
    <div v-else-if="screen === 'empty'">Заявок пока нет</div>
    <TicketTable
      v-else
      :items="items"
      :role="user?.role"
      :current-user-id="user?.userId"
      @assign="onAssign"
      @in-progress="onInProgress"
    />

    <button type="button" style="margin-top: 12px;" @click="loadData">Обновить</button>
  </main>
</template>