<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import { useAuthStore } from '../stores/authStore'
import { useModalStore } from '../stores/modalStore'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const modalStore = useModalStore()

const nome = ref('')
const email = ref('')
const telefone = ref('')
const senha = ref('')
const confirmarSenha = ref('')
const senhaValida = computed(() =>
  senha.value.length >= 12 &&
  /[A-Z]/.test(senha.value) &&
  /[a-z]/.test(senha.value) &&
  /[0-9]/.test(senha.value) &&
  /[^A-Za-z0-9]/.test(senha.value)
)

const erroLocal = ref('')

async function cadastrar() {
  erroLocal.value = ''

  if (
    !nome.value ||
    !email.value ||
    !telefone.value ||
    !senha.value ||
    !confirmarSenha.value
  ) {
    erroLocal.value = 'Preencha todos os campos.'
    return
  }

  if (!senhaValida.value) {
    erroLocal.value = 'A senha ainda não atende a todos os requisitos.'
    return
  }
  if (senha.value !== confirmarSenha.value) {
    erroLocal.value = 'As senhas não coincidem.'
    return
  }

  const sucesso = await authStore.cadastrar({
    nome: nome.value,
    email: email.value,
    telefone: telefone.value,
    senha: senha.value,
    confirmarSenha: confirmarSenha.value,
  })

  if (!sucesso && authStore.erro) {
    modalStore.alerta(
      authStore.erro,
      'erro',
      'Não foi possível criar sua conta'
    )
  }

  if (sucesso) {
    const destino = route.query.redirect

    modalStore.alerta(
      'Sua conta foi criada com sucesso. Agora você pode entrar.',
      'sucesso',
      'Cadastro realizado'
    )

    await router.push({
      name: 'login',
      query:
        typeof destino === 'string'
          ? { redirect: destino }
          : {},
    })
  }
}
</script>

<template>
  <div class="min-h-screen bg-slate-50">
    <AppHeader />

    <main
      class="flex min-h-[calc(100vh-80px)] items-center justify-center px-6 py-12"
    >
      <div class="w-full max-w-lg">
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
              Criar conta
            </h1>

            <p class="mt-2 text-sm text-slate-500">
              Cadastre-se para começar suas compras.
            </p>
          </div>

          <form
            class="mt-8 space-y-5"
            @submit.prevent="cadastrar"
          >
            <div>
              <label
                for="nome"
                class="mb-2 block text-sm font-semibold text-slate-700"
              >
                Nome completo
              </label>

              <input
                id="nome"
                v-model="nome"
                type="text"
                autocomplete="name"
                placeholder="Seu nome completo"
                class="w-full rounded-xl border border-slate-200 bg-slate-50 px-4 py-3.5 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:bg-white focus:ring-2 focus:ring-[#045322]/10"
              />
            </div>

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
                for="telefone"
                class="mb-2 block text-sm font-semibold text-slate-700"
              >
                Telefone
              </label>

              <input
                id="telefone"
                v-model="telefone"
                type="tel"
                autocomplete="tel"
                placeholder="(11) 99999-9999"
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
                autocomplete="new-password"
                placeholder="Crie uma senha"
                class="w-full rounded-xl border border-slate-200 bg-slate-50 px-4 py-3.5 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:bg-white focus:ring-2 focus:ring-[#045322]/10"
              />

              <p
                v-if="!senhaValida"
                class="mt-2 text-xs text-slate-400"
              >
                Mínimo de 12 caracteres, com letras maiúsculas, minúsculas, número e símbolo.
              </p>

              <p
                v-else
                class="mt-2 flex items-center gap-1.5 text-xs font-medium text-[#045322]"
              >
                <i class="bi bi-check-circle-fill"></i>
                Senha atende aos requisitos
              </p>
            </div>

            <div>
              <label
                for="confirmarSenha"
                class="mb-2 block text-sm font-semibold text-slate-700"
              >
                Confirmar senha
              </label>

              <input
                id="confirmarSenha"
                v-model="confirmarSenha"
                type="password"
                autocomplete="new-password"
                placeholder="Digite a senha novamente"
                class="w-full rounded-xl border border-slate-200 bg-slate-50 px-4 py-3.5 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:bg-white focus:ring-2 focus:ring-[#045322]/10"
              />
            </div>

            <div
              v-if="erroLocal"
              class="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700"
            >
              {{ erroLocal }}
            </div>

            <button
              type="submit"
              :disabled="authStore.carregando"
              class="w-full rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-bold text-white transition hover:bg-[#06652a] disabled:cursor-not-allowed disabled:opacity-60"
            >
              {{
                authStore.carregando
                  ? 'Criando conta...'
                  : 'Criar conta'
              }}
            </button>
          </form>

          <div
            class="mt-8 border-t border-slate-100 pt-6 text-center"
          >
            <p class="text-sm text-slate-500">
              Já possui uma conta?
            </p>

            <RouterLink
              to="/login"
              class="mt-2 inline-block text-sm font-bold text-[#045322] hover:text-[#06652a]"
            >
              Entrar na minha conta
            </RouterLink>
          </div>
        </div>
      </div>
    </main>
  </div>
</template>