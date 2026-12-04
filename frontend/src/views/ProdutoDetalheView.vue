<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import produtoService from '../services/produtoService'
import type { Produto } from '../types/produto'
import { useCarrinhoStore } from '../stores/carrinhoStore'
import { useModalStore } from '../stores/modalStore'

const route = useRoute()
const router = useRouter()
const carrinhoStore = useCarrinhoStore()
const modalStore = useModalStore()

const produto = ref<Produto | null>(null)
const carregando = ref(true)
const erroCarregamento = ref(false)
const imagemSelecionada = ref('')
const varianteSelecionadaId = ref<number | null>(null)
const quantidade = ref(1)
const adicionando = ref(false)

const imagens = computed(() => {
  if (!produto.value) return []

  const galeria = [...(produto.value.imagens ?? [])]
    .filter(imagem => imagem.imagemUrl)
    .sort((a, b) => a.ordem - b.ordem)
    .map(imagem => imagem.imagemUrl)

  const todas = [
    ...(produto.value.imagemUrl ? [produto.value.imagemUrl] : []),
    ...galeria,
  ]

  return [...new Set(todas)]
})

const variantesAtivas = computed(() =>
  (produto.value?.variantes ?? []).filter(variante => variante.ativo)
)

const varianteSelecionada = computed(() =>
  variantesAtivas.value.find(
    variante => variante.id === varianteSelecionadaId.value
  ) ?? null
)

const possuiVariantes = computed(() =>
  variantesAtivas.value.length > 0
)

const precoExibido = computed(() =>
  varianteSelecionada.value?.preco ?? produto.value?.preco ?? 0
)

const estoqueExibido = computed(() => {
  if (possuiVariantes.value) {
    return varianteSelecionada.value?.estoque ?? 0
  }

  return produto.value?.estoque ?? 0
})

const podeAdicionar = computed(() => {
  if (!produto.value || !produto.value.ativo) return false
  if (estoqueExibido.value <= 0) return false
  if (quantidade.value < 1 || quantidade.value > estoqueExibido.value) return false

  if (possuiVariantes.value && !varianteSelecionada.value) {
    return false
  }

  return true
})

function formatarPreco(preco: number): string {
  return preco.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}

async function carregarProduto() {
  carregando.value = true
  erroCarregamento.value = false
  produto.value = null
  imagemSelecionada.value = ''
  varianteSelecionadaId.value = null
  quantidade.value = 1

  const id = Number(route.params.id)

  if (!Number.isInteger(id) || id <= 0) {
    erroCarregamento.value = true
    carregando.value = false
    return
  }

  try {
    const resultado = await produtoService.obterPorId(id)

    if (!resultado.ativo) {
      erroCarregamento.value = true
      return
    }

    produto.value = resultado
    imagemSelecionada.value =
      resultado.imagemUrl ||
      [...(resultado.imagens ?? [])]
        .sort((a, b) => a.ordem - b.ordem)[0]?.imagemUrl ||
      ''
  } catch (error) {
    console.error('Erro ao carregar produto:', error)
    erroCarregamento.value = true
  } finally {
    carregando.value = false
  }
}

function selecionarVariante(id: number) {
  varianteSelecionadaId.value = id
  quantidade.value = 1
}

function alterarQuantidade(valor: number) {
  quantidade.value = Math.min(
    Math.max(1, valor),
    Math.max(1, estoqueExibido.value)
  )
}

async function adicionarAoCarrinho() {
  if (!produto.value || !podeAdicionar.value) return

  adicionando.value = true
  carrinhoStore.limparErro()

  try {
    const sucesso = await carrinhoStore.adicionarAoCarrinho(
      produto.value.id,
      quantidade.value,
      varianteSelecionadaId.value
    )

    if (sucesso) {
      modalStore.alerta(
        'Produto adicionado ao carrinho com sucesso!',
        'sucesso',
        'Adicionado ao carrinho'
      )
    } else if (carrinhoStore.erro) {
      modalStore.alerta(
        carrinhoStore.erro,
        'erro',
        'Não foi possível adicionar'
      )
    }
  } finally {
    adicionando.value = false
  }
}

watch(
  () => route.params.id,
  () => carregarProduto()
)

onMounted(() => carregarProduto())
</script>

<template>
  <div class="min-h-screen bg-slate-50">
    <AppHeader />

    <main class="mx-auto max-w-7xl px-6 py-10">
      <button
        type="button"
        class="mb-8 inline-flex items-center gap-2 text-sm font-semibold text-slate-500 transition hover:text-[#045322]"
        @click="router.back()"
      >
        <i class="bi bi-arrow-left"></i>
        Voltar
      </button>

      <div v-if="carregando" class="py-24 text-center">
        <i class="bi bi-arrow-repeat animate-spin text-4xl text-[#045322]"></i>
        <p class="mt-4 text-sm text-slate-500">Carregando produto...</p>
      </div>

      <div
        v-else-if="erroCarregamento || !produto"
        class="rounded-2xl border border-slate-200 bg-white px-6 py-20 text-center"
      >
        <i class="bi bi-box-seam text-5xl text-slate-300"></i>
        <h1 class="mt-5 text-2xl font-bold text-slate-900">
          Produto não encontrado
        </h1>
        <p class="mt-2 text-sm text-slate-500">
          Este produto pode estar indisponível ou não existir mais.
        </p>
        <RouterLink
          to="/catalogo"
          class="mt-7 inline-flex rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#06652a]"
        >
          Voltar ao catálogo
        </RouterLink>
      </div>

      <div
        v-else
        class="grid gap-10 lg:grid-cols-2 lg:gap-16"
      >
        <!-- Galeria -->
        <section>
          <div class="flex aspect-square items-center justify-center overflow-hidden rounded-2xl border border-slate-200 bg-white p-8">
            <img
              v-if="imagemSelecionada"
              :src="imagemSelecionada"
              :alt="produto.nome"
              class="h-full w-full object-contain"
            />
            <div v-else class="text-center text-slate-300">
              <i class="bi bi-image text-6xl"></i>
              <p class="mt-3 text-sm">Imagem indisponível</p>
            </div>
          </div>

          <div
            v-if="imagens.length > 1"
            class="mt-4 grid grid-cols-5 gap-3 sm:grid-cols-6"
          >
            <button
              v-for="(imagem, indice) in imagens"
              :key="`${imagem}-${indice}`"
              type="button"
              class="flex aspect-square items-center justify-center overflow-hidden rounded-xl border-2 bg-white p-2 transition"
              :class="imagemSelecionada === imagem
                ? 'border-[#045322]'
                : 'border-slate-200 hover:border-slate-400'"
              @click="imagemSelecionada = imagem"
            >
              <img
                :src="imagem"
                :alt="`${produto.nome} - imagem ${indice + 1}`"
                class="h-full w-full object-contain"
              />
            </button>
          </div>
        </section>

        <!-- Informações e compra -->
        <section class="lg:py-5">
          <p class="text-xs font-bold uppercase tracking-[0.2em] text-[#045322]">
            {{ produto.categoriaNome }}
          </p>

          <h1 class="mt-3 text-3xl font-bold leading-tight text-slate-900 sm:text-4xl">
            {{ produto.nome }}
          </h1>

          <p class="mt-5 whitespace-pre-line text-sm leading-7 text-slate-600">
            {{ produto.descricao }}
          </p>

          <div class="mt-8 border-y border-slate-200 py-6">
            <p class="text-xs font-medium uppercase tracking-wide text-slate-400">
              Preço
            </p>
            <p class="mt-2 text-3xl font-bold text-[#045322]">
              {{ formatarPreco(precoExibido) }}
            </p>
            <p class="mt-2 text-xs text-slate-400">
              Consulte as condições disponíveis no checkout.
            </p>
          </div>

          <div v-if="possuiVariantes" class="mt-7">
            <h2 class="mb-3 text-sm font-bold text-slate-800">
              Escolha a capacidade
            </h2>

            <div class="grid grid-cols-2 gap-3 sm:grid-cols-3">
              <button
                v-for="variante in variantesAtivas"
                :key="variante.id"
                type="button"
                :disabled="variante.estoque <= 0"
                class="rounded-xl border px-4 py-3 text-left transition disabled:cursor-not-allowed disabled:opacity-40"
                :class="varianteSelecionadaId === variante.id
                  ? 'border-[#045322] bg-[#045322]/5 ring-1 ring-[#045322]'
                  : 'border-slate-200 bg-white hover:border-[#045322]'"
                @click="selecionarVariante(variante.id)"
              >
                <span class="block text-sm font-bold text-slate-800">
                  {{ variante.nome }}
                </span>
                <span class="mt-1 block text-xs text-slate-500">
                  {{ variante.estoque > 0 ? `${variante.estoque} disponíveis` : 'Esgotado' }}
                </span>
                <span class="mt-2 block text-sm font-semibold text-[#045322]">
                  {{ formatarPreco(variante.preco) }}
                </span>
              </button>
            </div>
          </div>

          <div class="mt-7">
            <p class="text-sm font-semibold text-slate-700">
              Disponibilidade:
              <span :class="estoqueExibido > 0 ? 'text-green-700' : 'text-red-600'">
                {{ estoqueExibido > 0
                  ? `${estoqueExibido} em estoque`
                  : possuiVariantes && !varianteSelecionada ? 'Selecione uma capacidade' : 'Esgotado' }}
              </span>
            </p>
          </div>

          <div class="mt-7">
            <label for="quantidade-produto" class="mb-2 block text-sm font-semibold text-slate-700">
              Quantidade
            </label>

            <div class="flex w-fit items-center overflow-hidden rounded-xl border border-slate-200 bg-white">
              <button
                type="button"
                class="px-4 py-3 text-slate-600 transition hover:bg-slate-100"
                :disabled="quantidade <= 1"
                @click="alterarQuantidade(quantidade - 1)"
              >
                <i class="bi bi-dash-lg"></i>
              </button>

              <input
                id="quantidade-produto"
                :value="quantidade"
                type="number"
                min="1"
                :max="Math.max(1, estoqueExibido)"
                class="w-14 border-x border-slate-200 py-3 text-center text-sm font-semibold text-slate-800 outline-none"
                @change="alterarQuantidade(Number(($event.target as HTMLInputElement).value))"
              />

              <button
                type="button"
                class="px-4 py-3 text-slate-600 transition hover:bg-slate-100"
                :disabled="quantidade >= estoqueExibido || estoqueExibido <= 0"
                @click="alterarQuantidade(quantidade + 1)"
              >
                <i class="bi bi-plus-lg"></i>
              </button>
            </div>
          </div>

          <button
            type="button"
            :disabled="!podeAdicionar || adicionando"
            class="mt-8 flex w-full items-center justify-center gap-3 rounded-xl bg-[#045322] px-6 py-4 text-sm font-bold text-white transition hover:bg-[#06652a] disabled:cursor-not-allowed disabled:bg-slate-300"
            @click="adicionarAoCarrinho"
          >
            <i
              :class="adicionando
                ? 'bi bi-arrow-repeat animate-spin'
                : 'bi bi-bag-plus'"
            ></i>
            {{ adicionando ? 'Adicionando...' : 'Adicionar ao carrinho' }}
          </button>

          <p
            v-if="possuiVariantes && !varianteSelecionada"
            class="mt-3 text-center text-xs text-slate-500"
          >
            Selecione uma capacidade para continuar.
          </p>

          <div class="mt-6 flex items-center gap-3 rounded-xl bg-white p-4 text-sm text-slate-500">
            <i class="bi bi-shield-check text-xl text-[#045322]"></i>
            Produtos Apple novos e lacrados.
          </div>
        </section>
      </div>
    </main>
  </div>
</template>
