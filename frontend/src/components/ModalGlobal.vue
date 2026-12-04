<script setup lang="ts">
import { useModalStore } from '../stores/modalStore'

const modalStore = useModalStore()
</script>

<template>
  <Teleport to="body">
    <Transition name="modal">
      <div
        v-if="modalStore.aberto"
        class="fixed inset-0 z-[9999] flex items-center justify-center bg-black/50 px-4 py-6 backdrop-blur-sm"
        @click.self="modalStore.fechar(false)"
      >
        <section
          class="w-full max-w-md overflow-hidden rounded-2xl bg-white shadow-2xl"
          role="dialog"
          aria-modal="true"
          :aria-labelledby="'modal-titulo'"
        >
          <div class="p-6 sm:p-7">
            <div
              class="mx-auto flex h-14 w-14 items-center justify-center rounded-full"
              :class="{
                'bg-green-100 text-[#045322]': modalStore.tipo === 'sucesso',
                'bg-red-100 text-red-600': modalStore.tipo === 'erro',
                'bg-amber-100 text-amber-600': modalStore.tipo === 'aviso',
                'bg-[#045322]/10 text-[#045322]': modalStore.tipo === 'confirmacao',
              }"
            >
              <i
                class="text-2xl"
                :class="{
                  'bi bi-check-lg': modalStore.tipo === 'sucesso',
                  'bi bi-x-lg': modalStore.tipo === 'erro',
                  'bi bi-exclamation-triangle': modalStore.tipo === 'aviso',
                  'bi bi-question-lg': modalStore.tipo === 'confirmacao',
                }"
              ></i>
            </div>

            <h2
              id="modal-titulo"
              class="mt-5 text-center text-xl font-bold text-gray-900"
            >
              {{ modalStore.titulo }}
            </h2>

            <p class="mt-3 whitespace-pre-line text-center text-sm leading-6 text-gray-600">
              {{ modalStore.mensagem }}
            </p>

            <div class="mt-7 flex flex-col-reverse gap-3 sm:flex-row sm:justify-center">
              <button
                v-if="modalStore.tipo === 'confirmacao'"
                type="button"
                class="rounded-xl border border-gray-200 px-6 py-3 text-sm font-semibold text-gray-700 transition hover:bg-gray-50"
                @click="modalStore.fechar(false)"
              >
                {{ modalStore.textoCancelar }}
              </button>

              <button
                type="button"
                class="rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
                @click="modalStore.fechar(true)"
              >
                {{ modalStore.textoConfirmar }}
              </button>
            </div>
          </div>
        </section>
      </div>
    </Transition>
  </Teleport>
</template>

<style scoped>
.modal-enter-active,
.modal-leave-active {
  transition: opacity 0.2s ease;
}

.modal-enter-active section,
.modal-leave-active section {
  transition: transform 0.2s ease;
}

.modal-enter-from,
.modal-leave-to {
  opacity: 0;
}

.modal-enter-from section,
.modal-leave-to section {
  transform: translateY(12px) scale(0.98);
}
</style>
