<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import { useAuthStore } from '../stores/authStore'
import { useCarrinhoStore } from '../stores/carrinhoStore'
import { useModalStore } from '../stores/modalStore'

const router = useRouter()
const route = useRoute()

const authStore = useAuthStore()
const carrinhoStore = useCarrinhoStore()
const modalStore = useModalStore()

onMounted(() => {
  if (
    route.query.motivo === 'sessao-expirada' &&
    !modalStore.aberto
  ) {
    modalStore.alerta(
      'Sua sessão expirou. Entre novamente para continuar.',
      'aviso',
      'Sessão expirada'
    )
  }
})

const email = ref('')
const senha = ref('')

async function acessarDemonstracao() {
  const sucesso = await authStore.acessarDemonstracao()

  if (!sucesso) {
    modalStore.alerta(
      authStore.erro || 'Não foi possível iniciar a demonstração.',
      'erro',
      'Demonstração indisponível'
    )

    authStore.erro = ''
    return
  }

  const destino = route.query.redirect

  const rotaDestino =
    typeof destino === 'string' &&
    destino.startsWith('/') &&
    !destino.startsWith('//')
      ? destino
      : '/'

  await router.push(rotaDestino)
}
async function entrar() {
  if (!email.value || !senha.value) {
    authStore.erro = 'Preencha o e-mail e a senha.'
    return
  }

  const sucesso = await authStore.login({
    email: email.value,
    senha: senha.value,
  })

  if (!sucesso && authStore.erro) {
    modalStore.alerta(
      authStore.erro,
      'erro',
      'Não foi possível entrar'
    )

    authStore.erro = ''
  }

  if (sucesso) {
    if (!authStore.administrador && !authStore.demonstracao) {
      const carrinhoTransferido =
        await carrinhoStore.migrarCarrinhoVisitante()

      if (!carrinhoTransferido) {
        modalStore.alerta(
  carrinhoStore.erro ||
    'Não foi possível recuperar seu carrinho.',
  'erro',
  'Não foi possível recuperar seu carrinho'
)

authStore.erro = ''
return
      }
    }

    const destino = route.query.redirect

    const rotaDestino =
      typeof destino === 'string' &&
      destino.startsWith('/') &&
      !destino.startsWith('//')
        ? destino
        : authStore.administrador
          ? '/admin'
          : '/'

    await router.push(rotaDestino)
  }
}
</script>

<template>
  <div class="min-h-screen bg-slate-50">
    <AppHeader />

    <main
      class="flex min-h-[calc(100vh-80px)] items-center justify-center px-6 py-12"
    >
      <div class="w-full max-w-md">
        <div
          class="rounded-2xl border border-slate-200 bg-white p-8 shadow-sm"
        >
          <div class="text-center">
            <span
              class="text-sm font-semibold uppercase tracking-[0.2em] text-[#045322]"
            >
              VaImports
            </span>

            <h1
              class="mt-3 text-3xl font-bold tracking-tight text-slate-900"
            >
              Entrar
            </h1>

            <p class="mt-2 text-sm text-slate-500">
              Acesse sua conta para continuar.
            </p>
          </div>

          <form
            class="mt-8 space-y-5"
            @submit.prevent="entrar"
          >
            <div>
              <label
                for="email"
                class="mb-2 block text-sm font-semibold text-slate-700"
              >
                E-mail
              </label>

              <input
                id="email"
                v-model="email"
                type="email"
                autocomplete="email"
                placeholder="seu@email.com"
                class="w-full rounded-xl border border-slate-200 bg-slate-50 px-4 py-3.5 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:bg-white focus:ring-2 focus:ring-[#045322]/10"
              />
            </div>

            <div>
              <label
                for="senha"
                class="mb-2 block text-sm font-semibold text-slate-700"
              >
                Senha
              </label>

              <input
                id="senha"
                v-model="senha"
                type="password"
                autocomplete="current-password"
                placeholder="Digite sua senha"
                class="w-full rounded-xl border border-slate-200 bg-slate-50 px-4 py-3.5 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:bg-white focus:ring-2 focus:ring-[#045322]/10"
              />
            </div>



            <button
              type="submit"
              :disabled="authStore.carregando"
              class="w-full rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-bold text-white transition hover:bg-[#06652a] disabled:cursor-not-allowed disabled:opacity-60"
            >
              {{
                authStore.carregando
                  ? 'Entrando...'
                  : 'Entrar'
              }}
            </button>
          </form>

          <div class="mt-6">
            <div class="relative flex items-center">
              <div class="flex-1 border-t border-slate-200"></div>
              <span class="px-3 text-xs font-medium text-slate-400">
                OU
              </span>
              <div class="flex-1 border-t border-slate-200"></div>
            </div>

            <button
              type="button"
              :disabled="authStore.carregando"
              class="mt-6 w-full rounded-xl border-2 border-[#045322] bg-white px-5 py-3.5 text-sm font-bold text-[#045322] transition hover:bg-[#E6F2E9] disabled:cursor-not-allowed disabled:opacity-60"
              @click="acessarDemonstracao"
            >
              {{
                authStore.carregando
                  ? 'Preparando demonstração...'
                  : 'Acessar demonstração'
              }}
            </button>

            <p class="mt-3 text-center text-xs leading-relaxed text-slate-500">
              Explore a loja com uma conta de visitante. Os dados são temporários e nenhuma compra ou cobrança real será realizada.
            </p>
          </div>

          <div
            class="mt-8 border-t border-slate-100 pt-6 text-center"
          >
            <p class="text-sm text-slate-500">
              Ainda não possui uma conta?
            </p>

            <RouterLink
              :to="{
                name: 'cadastro',
                query: route.query.redirect
                  ? { redirect: route.query.redirect }
                  : {},
              }"
              class="mt-2 inline-block text-sm font-bold text-[#045322] hover:text-[#06652a]"
            >
              Criar uma conta
            </RouterLink>
          </div>
        </div>
      </div>
    </main>
  </div>
</template>