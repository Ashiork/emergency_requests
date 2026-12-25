<script setup>
defineProps({
  items: { type: Array, required: true },
  role: { type: String, default: null },
  currentUserId: { type: Number, default: null }
})

const emit = defineEmits(['assign', 'in-progress'])
const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена'
}
</script>

<template>
  <table border="1" cellpadding="8" cellspacing="0">
    <thead>
      <tr>
        <th>ID</th>
        <th>Номер</th>
        <th>Тема</th>
        <th>Объект</th>
        <th>Статус</th>
        <th>Исполнитель</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td>
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.siteId }}</td>
        <td>{{ statusLabels[item.status] || item.status }}</td>
        <td>{{ item.assigneeUserId ?? '—' }}</td>
        <td>
          <button
            v-if="role === 'Dispatcher' && !item.assigneeUserId"
            type="button"
            @click="emit('assign', item.id)"
          >
            Назначить
          </button>
          <button
            v-if="role === 'Brigadier' && item.assigneeUserId === currentUserId && item.status === 'New'"
            type="button"
            @click="emit('in-progress', item.id)"
          >
            В работу
          </button>
        </td>
      </tr>
    </tbody>
  </table>
</template>