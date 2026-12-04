<script setup lang="ts">
import { onBeforeUnmount, onMounted } from 'vue'
import { useRouter } from 'vue-router'

import ModalGlobal from './components/ModalGlobal.vue'
import { useAuthStore } from './stores/authStore'
import { useModalStore } from './stores/modalStore'

const router = useRouter()
const authStore = useAuthStore()
const modalStore = useModalStore()

function tratarSessaoExpirada() {
  authStore.logout()

  void router.replace({
    name: 'login',
    query: {
      motivo: 'sessao-expirada',
    },
  })

  modalStore.alerta(
    'Sua sessão expirou. Entre novamente para continuar.',
    'aviso',
    'Sessão expirada'
  )
}

onMounted(() => {
  window.addEventListener(
    'vaimports:sessao-expirada',
    tratarSessaoExpirada
  )
})

onBeforeUnmount(() => {
  window.removeEventListener(
    'vaimports:sessao-expirada',
    tratarSessaoExpirada
  )
})
</script>

<template>
  <RouterView />
  <ModalGlobal />
</template>