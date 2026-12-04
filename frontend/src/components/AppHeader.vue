
<script setup lang="ts">
import {
  onBeforeUnmount,
  onMounted,
  ref,
} from 'vue'
import { useRouter } from 'vue-router'

import logoVa from '../assets/img/logo/logo-va.png'
import authService from '../services/authService'
import { useAuthStore } from '../stores/authStore'
import { useCarrinhoStore } from '../stores/carrinhoStore'

const router = useRouter()
const authStore = useAuthStore()
const carrinhoStore = useCarrinhoStore()

const menuAberto = ref(false)
const perfilAberto = ref(false)
const pesquisaAberta = ref(false)
const pesquisa = ref('')

const pesquisaContainer = ref<HTMLElement | null>(null)

function fecharMenu() {
  menuAberto.value = false
}

function fecharPerfil() {
  perfilAberto.value = false
}

function alternarPerfil() {
  perfilAberto.value = !perfilAberto.value

  if (perfilAberto.value) {
    pesquisaAberta.value = false
  }
}

function alternarPesquisa() {
  pesquisaAberta.value = !pesquisaAberta.value
  perfilAberto.value = false

  if (!pesquisaAberta.value) {
    pesquisa.value = ''
  }
}

function fecharPesquisaAoClicarFora(event: MouseEvent) {
  if (
    pesquisaContainer.value &&
    !pesquisaContainer.value.contains(event.target as Node)
  ) {
    pesquisaAberta.value = false
  }
}

function realizarPesquisa() {
  const termo = pesquisa.value.trim()

  if (!termo) return

  router.push({
    path: '/catalogo',
    query: { busca: termo },
  })

  pesquisaAberta.value = false
  fecharMenu()
}

async function sair() {
  fecharPerfil()
  fecharMenu()

  try {
    await authService.logout()
  } catch (error) {
    console.error('Erro ao encerrar sessão no servidor:', error)
  } finally {
    authStore.logout()
    carrinhoStore.carrinho = null
    await router.push('/')
  }
}

function primeiroNome(nome: string | undefined) {
  if (!nome) return ''
  return nome.trim().split(' ')[0]
}

onMounted(() => {
  document.addEventListener('click', fecharPesquisaAoClicarFora)

  if (!authStore.administrador) {
    carrinhoStore.carregarCarrinho()
  }
})

onBeforeUnmount(() => {
  document.removeEventListener('click', fecharPesquisaAoClicarFora)
})
</script>

<template>
  <header class="sticky top-0 z-50 w-full border-b border-slate-200 bg-white/95 backdrop-blur-md">
    <div class="mx-auto flex min-h-[86px] max-w-7xl items-center justify-between gap-4 px-6">

      <!-- Logo -->
      <RouterLink
        :to="authStore.administrador ? '/admin' : '/'"
        class="flex shrink-0 items-center gap-3"
        @click="fecharMenu"
      >
        <img
          :src="logoVa"
          alt="Logo VA Imports"
          class="h-12 w-auto object-contain"
        />

        <span class="text-xl font-bold tracking-tight text-[#045322]">
          VaImports
        </span>
      </RouterLink>

      <!-- Navegação desktop: administrador -->
      <nav
        v-if="authStore.administrador"
        class="hidden items-center gap-3 lg:flex"
      >
        <RouterLink to="/admin" class="rounded-lg px-4 py-2 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'">
          Home
        </RouterLink>

        <RouterLink to="/admin/produtos" class="rounded-lg px-4 py-2 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin/produtos' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'">
          Gerenciar produtos
        </RouterLink>

        <RouterLink to="/admin/cupons" class="rounded-lg px-4 py-2 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin/cupons' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'">
          Gerenciar cupons
        </RouterLink>

        <RouterLink to="/admin/clientes" class="rounded-lg px-4 py-2 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin/clientes' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'">
          Clientes
        </RouterLink>

        <RouterLink to="/" class="flex items-center gap-2 rounded-lg px-4 py-2 text-sm font-medium transition-colors duration-200" :class="$route.path === '/' ? 'bg-[#E6F2E9] text-[#045322]' : 'bg-slate-100 text-slate-700 hover:bg-[#E6F2E9] hover:text-[#045322]'">
          <i class="bi bi-shop"></i>
          Ver loja
        </RouterLink>
      </nav>

      <!-- Navegação desktop: cliente e visitante -->
      <nav
        v-else
        class="hidden items-center gap-8 lg:flex"
      >
        <a
          href="/#como-comprar"
          class="text-sm font-medium text-slate-600 transition hover:text-[#045322]"
        >
          Como comprar
        </a>

        <RouterLink
          to="/catalogo"
          class="text-sm font-medium text-slate-600 transition hover:text-[#045322]"
        >
          Catálogo
        </RouterLink>

        <a
          href="/#curadoria"
          class="text-sm font-medium text-slate-600 transition hover:text-[#045322]"
        >
          Curadoria
        </a>

        <a
          href="/#feedbacks"
          class="text-sm font-medium text-slate-600 transition hover:text-[#045322]"
        >
          Feedbacks
        </a>

        <a
          href="/#contato"
          class="text-sm font-medium text-slate-600 transition hover:text-[#045322]"
        >
          Contato
        </a>
      </nav>

      <!-- Ações -->
      <div class="relative flex items-center gap-2">

        <!-- Pesquisa -->
        <div
          v-if="!authStore.administrador"
          ref="pesquisaContainer"
          class="relative"
        >
          <button
            type="button"
            class="flex h-10 w-10 items-center justify-center rounded-full text-lg text-slate-700 transition hover:bg-slate-100 hover:text-[#045322]"
            aria-label="Pesquisar"
            :aria-expanded="pesquisaAberta"
            @click="alternarPesquisa"
          >
            <i class="bi bi-search"></i>
          </button>

          <div
            v-if="pesquisaAberta"
            class="absolute right-0 top-12 z-50 w-[280px] rounded-xl border border-slate-200 bg-white p-3 shadow-lg"
          >
            <form
              class="flex items-center gap-2"
              @submit.prevent="realizarPesquisa"
            >
              <div class="flex flex-1 items-center rounded-lg border border-slate-200 px-3">
                <i class="bi bi-search text-sm text-slate-400"></i>

                <input
                  v-model="pesquisa"
                  type="text"
                  placeholder="Pesquisar produto..."
                  class="w-full border-0 bg-transparent px-2 py-2 text-sm text-slate-700 outline-none placeholder:text-slate-400"
                  autofocus
                />
              </div>

              <button
                type="submit"
                class="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-[#045322] text-white transition hover:bg-[#06652a]"
                aria-label="Pesquisar"
              >
                <i class="bi bi-arrow-right"></i>
              </button>
            </form>
          </div>
        </div>

        <!-- Perfil -->
        <div class="relative">
          <button
            type="button"
            class="flex h-10 w-10 items-center justify-center rounded-full text-lg text-slate-700 transition hover:bg-slate-100 hover:text-[#045322]"
            aria-label="Perfil"
            :aria-expanded="perfilAberto"
            @click="alternarPerfil"
          >
            <template v-if="authStore.autenticado">
              <span class="flex h-8 w-8 items-center justify-center rounded-full bg-[#045322] text-sm font-bold text-white">
                {{ authStore.usuario?.nome?.charAt(0).toUpperCase() }}
              </span>
            </template>

            <template v-else>
              <i class="bi bi-person"></i>
            </template>
          </button>

          <!-- Menu do perfil -->
          <div
            v-if="perfilAberto"
            class="absolute right-0 top-12 z-50 w-60 overflow-hidden rounded-xl border border-slate-200 bg-white shadow-lg"
          >
            <template v-if="authStore.autenticado">
              <div class="border-b border-slate-100 px-4 py-4">
                <p class="text-sm font-semibold text-slate-800">
                  Olá, {{ primeiroNome(authStore.usuario?.nome) }}
                </p>

                <p class="mt-1 truncate text-xs text-slate-500">
                  {{ authStore.usuario?.email }}
                </p>

                <span
                  v-if="authStore.administrador"
                  class="mt-2 inline-flex rounded-full bg-[#E6F2E9] px-2 py-1 text-xs font-semibold text-[#045322]"
                >
                  Administrador
                </span>
              </div>

              <RouterLink
                v-if="!authStore.administrador"
                to="/pedidos"
                class="flex items-center gap-3 px-4 py-3 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
                @click="fecharPerfil"
              >
                <i class="bi bi-box-seam"></i>
                Meus pedidos
              </RouterLink>

              <RouterLink
                v-if="authStore.administrador"
                to="/admin/produtos"
                class="flex items-center gap-3 border-t border-slate-100 px-4 py-3 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
                @click="fecharPerfil"
              >
                <i class="bi bi-phone"></i>
                Gerenciar produtos
              </RouterLink>

              <RouterLink
                v-if="authStore.administrador"
                to="/admin/cupons"
                class="flex items-center gap-3 border-t border-slate-100 px-4 py-3 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
                @click="fecharPerfil"
              >
                <i class="bi bi-ticket-perforated"></i>
                Gerenciar cupons
              </RouterLink>

              <RouterLink
                v-if="authStore.administrador"
                to="/admin/clientes"
                class="flex items-center gap-3 border-t border-slate-100 px-4 py-3 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
                @click="fecharPerfil"
              >
                <i class="bi bi-people"></i>
                Clientes
              </RouterLink>

              <button
                type="button"
                class="flex w-full items-center gap-3 border-t border-slate-100 px-4 py-3 text-left text-sm font-medium text-slate-600 transition hover:bg-red-50 hover:text-red-600"
                @click="sair"
              >
                <i class="bi bi-box-arrow-right"></i>
                Sair
              </button>
            </template>

            <!-- Visitante -->
            <template v-else>
              <RouterLink
                to="/login"
                class="flex items-center gap-3 px-4 py-3 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
                @click="fecharPerfil"
              >
                <i class="bi bi-box-arrow-in-right"></i>
                Entrar
              </RouterLink>

              <RouterLink
                to="/cadastro"
                class="flex items-center gap-3 px-4 py-3 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
                @click="fecharPerfil"
              >
                <i class="bi bi-person-plus"></i>
                Criar conta
              </RouterLink>
            </template>
          </div>
        </div>

        <!-- Carrinho -->
        <RouterLink
          v-if="!authStore.administrador"
          to="/carrinho"
          class="relative flex h-10 w-10 items-center justify-center rounded-full text-lg text-slate-700 transition hover:bg-slate-100 hover:text-[#045322]"
          aria-label="Carrinho"
          @click="fecharMenu"
        >
          <i class="bi bi-bag"></i>

          <span
            v-if="carrinhoStore.quantidadeTotal > 0"
            class="absolute -right-1 -top-1 flex h-5 min-w-5 items-center justify-center rounded-full bg-[#045322] px-1 text-[10px] font-bold text-white"
          >
            {{ carrinhoStore.quantidadeTotal > 99 ? '99+' : carrinhoStore.quantidadeTotal }}
          </span>
        </RouterLink>

        <!-- Botão do menu mobile -->
        <button
          type="button"
          class="flex h-10 w-10 items-center justify-center rounded-lg text-xl text-slate-700 transition hover:bg-slate-100 lg:hidden"
          :aria-expanded="menuAberto"
          aria-label="Abrir menu"
          @click="menuAberto = !menuAberto"
        >
          <i :class="menuAberto ? 'bi bi-x-lg' : 'bi bi-list'"></i>
        </button>
      </div>
    </div>

    <!-- Menu mobile -->
    <nav
      v-if="menuAberto"
      class="border-t border-slate-100 bg-white px-6 py-4 lg:hidden"
    >
      <div class="mx-auto flex max-w-7xl flex-col gap-3">

        <!-- Administrador -->
        <template v-if="authStore.administrador">
          <RouterLink to="/admin" class="rounded-lg px-3 py-3 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'" @click="fecharMenu">
            <i class="bi bi-house-door mr-2"></i>
            Home
          </RouterLink>

          <RouterLink to="/admin/produtos" class="rounded-lg px-3 py-3 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin/produtos' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'" @click="fecharMenu">
            Gerenciar produtos
          </RouterLink>

          <RouterLink to="/admin/cupons" class="rounded-lg px-3 py-3 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin/cupons' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'" @click="fecharMenu">
            Gerenciar cupons
          </RouterLink>

          <RouterLink to="/admin/clientes" class="rounded-lg px-3 py-3 text-sm font-medium transition-colors duration-200" :class="$route.path === '/admin/clientes' ? 'bg-[#E6F2E9] text-[#045322]' : 'text-slate-600 hover:bg-[#F0F7F1] hover:text-[#045322]'" @click="fecharMenu">
            <i class="bi bi-people mr-2"></i>
            Clientes
          </RouterLink>

          <RouterLink to="/" class="flex items-center gap-2 rounded-lg px-3 py-3 text-sm font-medium transition-colors duration-200" :class="$route.path === '/' ? 'bg-[#E6F2E9] text-[#045322]' : 'bg-slate-100 text-slate-700 hover:bg-[#E6F2E9] hover:text-[#045322]'" @click="fecharMenu">
            <i class="bi bi-shop"></i>
            Ver loja
          </RouterLink>
        </template>

        <!-- Clientes e visitantes -->
        <template v-else>
          <a
            href="/#como-comprar"
            class="rounded-lg px-3 py-2 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
            @click="fecharMenu"
          >
            Como comprar
          </a>

          <RouterLink
            to="/catalogo"
            class="rounded-lg px-3 py-2 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
            @click="fecharMenu"
          >
            Catálogo
          </RouterLink>

          <a
            href="/#curadoria"
            class="rounded-lg px-3 py-2 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
            @click="fecharMenu"
          >
            Curadoria
          </a>

          <a
            href="/#feedbacks"
            class="rounded-lg px-3 py-2 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
            @click="fecharMenu"
          >
            Feedbacks
          </a>

          <a
            href="/#contato"
            class="rounded-lg px-3 py-2 text-sm font-medium text-slate-600 transition hover:bg-[#F0F7F1] hover:text-[#045322]"
            @click="fecharMenu"
          >
            Contato
          </a>

          <RouterLink
            to="/carrinho"
            class="flex items-center gap-3 border-t border-slate-100 px-3 pt-4 text-sm font-medium text-slate-600 transition hover:text-[#045322]"
            @click="fecharMenu"
          >
            <i class="bi bi-bag"></i>
            Carrinho

            <span
              v-if="carrinhoStore.quantidadeTotal > 0"
              class="rounded-full bg-[#E6F2E9] px-2 py-0.5 text-xs font-bold text-[#045322]"
            >
              {{ carrinhoStore.quantidadeTotal }}
            </span>
          </RouterLink>
        </template>
      </div>
    </nav>
  </header>
</template>
