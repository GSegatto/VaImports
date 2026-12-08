<script setup lang="ts">
import {
  computed,
  onMounted,
  ref,
  watch,
} from 'vue'
import { useRoute, useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import backgroundGreen from '../assets/img/background/backgroundgreen.png'
import ProdutoCard from '../components/ProdutoCard.vue'
import { useModalStore } from '../stores/modalStore'
import { useProdutoStore } from '../stores/produtoStore'

const route = useRoute()
const router = useRouter()
const produtoStore = useProdutoStore()
const modalStore = useModalStore()

const falhaCarregamento = ref(false)

const busca = ref('')
const categoriaSelecionada =
  ref<string | null>(null)
const ordenacao = ref('relevancia')

const categorias = computed(() => {
  const nomes = produtoStore.produtosAtivos
    .map(produto => produto.categoriaNome)
    .filter(Boolean)

  return [...new Set(nomes)]
})

const produtosFiltrados = computed(() => {
  let produtos = [
    ...produtoStore.produtosAtivos,
  ]

  const termoBusca = busca.value
    .trim()
    .toLowerCase()

  if (termoBusca) {
    produtos = produtos.filter(produto =>
      produto.nome
        .toLowerCase()
        .includes(termoBusca)
    )
  }

  if (categoriaSelecionada.value) {
    produtos = produtos.filter(produto =>
      produto.categoriaNome
        .toLowerCase()
        .includes(
          categoriaSelecionada.value!
            .toLowerCase()
        )
    )
  }

  switch (ordenacao.value) {
    case 'nome-asc':
      produtos.sort((a, b) =>
        a.nome.localeCompare(b.nome)
      )
      break

    case 'nome-desc':
      produtos.sort((a, b) =>
        b.nome.localeCompare(a.nome)
      )
      break

    case 'preco-asc':
      produtos.sort(
        (a, b) => a.preco - b.preco
      )
      break

    case 'preco-desc':
      produtos.sort(
        (a, b) => b.preco - a.preco
      )
      break
  }

  return produtos
})

async function carregarProdutos() {
  falhaCarregamento.value = false

  await produtoStore.carregarProdutos()

  if (produtoStore.erro) {
    falhaCarregamento.value = true

    modalStore.alerta(
      produtoStore.erro,
      'erro',
      'Erro ao carregar catálogo'
    )


  }
}

function aplicarBuscaDaUrl() {
  const buscaUrl = route.query.busca
  const categoriaUrl = route.query.categoria

  busca.value = typeof buscaUrl === 'string' ? buscaUrl : ''

  categoriaSelecionada.value =
    typeof categoriaUrl === 'string' ? categoriaUrl : null
}

function limparFiltros() {
  busca.value = ''
  categoriaSelecionada.value = null
  ordenacao.value = 'relevancia'

  router.replace({
    path: '/catalogo',
  })
}

onMounted(async () => {
  aplicarBuscaDaUrl()

  await carregarProdutos()
})

watch(
  () => route.query.busca,
  () => {
    aplicarBuscaDaUrl()
  }
)

watch(
  () => route.query.categoria,
  () => {
    aplicarBuscaDaUrl()
  }
)

// Mantém a categoria selecionada sincronizada com a URL.
watch(categoriaSelecionada, categoria => {
  const categoriaAtual =
    typeof route.query.categoria === 'string'
      ? route.query.categoria
      : null

  if (categoriaAtual !== categoria) {
    router.replace({
      query: {
        ...route.query,
        categoria: categoria || undefined,
      },
    })
  }
})
</script>

<template>
  <div class="min-h-screen bg-slate-50">
    <AppHeader />

    <!-- Cabeçalho -->
    <section
      class="bg-cover bg-center px-6 py-16 text-white" :style="{ backgroundImage: `linear-gradient(rgba(0, 35, 15, 0.68), rgba(0, 35, 15, 0.68)), url(${backgroundGreen})` }"
    >
      <div
        class="mx-auto max-w-7xl"
      >
        <p
          class="mb-3 text-sm font-semibold uppercase tracking-[0.2em] text-white/70"
        >
          VaImports
        </p>

        <h1
          class="text-4xl font-bold tracking-tight sm:text-5xl"
        >
          Catálogo
        </h1>

        <p
          class="mt-4 max-w-2xl text-base leading-7 text-white/80"
        >
          Encontre o produto Apple ideal para
          você.
        </p>
      </div>
    </section>

    <!-- Conteúdo -->
    <main
      class="mx-auto max-w-7xl px-6 py-10"
    >
      <!-- Filtros -->
      <section
        class="mb-10 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm"
      >
        <div
          class="grid gap-4 lg:grid-cols-[1fr_220px_220px_auto]"
        >
          <!-- Busca -->
          <div>
            <label
              for="busca"
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Buscar produto
            </label>

            <div
              class="flex items-center rounded-xl border border-slate-200 px-4 transition focus-within:border-[#045322]"
            >
              <i
                class="bi bi-search text-slate-400"
              ></i>

              <input
                id="busca"
                v-model="busca"
                type="text"
                placeholder="Ex.: iPhone 17"
                class="w-full border-0 bg-transparent px-3 py-3 text-sm text-slate-700 outline-none"
              />
            </div>
          </div>

          <!-- Categoria -->
          <div>
            <label
              for="categoria"
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Categoria
            </label>

            <select
              id="categoria"
              v-model="categoriaSelecionada"
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm text-slate-700 outline-none focus:border-[#045322]"
            >
              <option :value="null">
                Todas
              </option>

              <option
                v-for="categoria in categorias"
                :key="categoria"
                :value="categoria"
              >
                {{ categoria }}
              </option>
            </select>
          </div>

          <!-- Ordenação -->
          <div>
            <label
              for="ordenacao"
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Ordenar por
            </label>

            <select
              id="ordenacao"
              v-model="ordenacao"
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm text-slate-700 outline-none focus:border-[#045322]"
            >
              <option value="relevancia">
                Relevância
              </option>

              <option value="nome-asc">
                Nome: A → Z
              </option>

              <option value="nome-desc">
                Nome: Z → A
              </option>

              <option value="preco-asc">
                Menor preço
              </option>

              <option value="preco-desc">
                Maior preço
              </option>
            </select>
          </div>

          <!-- Limpar -->
          <div
            class="flex items-end"
          >
            <button
              type="button"
              class="w-full rounded-xl border border-slate-200 px-5 py-3 text-sm font-semibold text-slate-600 transition hover:border-[#045322] hover:text-[#045322] lg:w-auto"
              @click="limparFiltros"
            >
              Limpar
            </button>
          </div>
        </div>
      </section>

      <!-- Resultado -->
      <div
        class="mb-6 flex items-center justify-between gap-4"
      >
        <div>
          <h2
            class="text-xl font-bold text-slate-900"
          >
            Produtos
          </h2>

          <p
            class="mt-1 text-sm text-slate-500"
          >
            {{
              produtosFiltrados.length
            }}
            {{
              produtosFiltrados.length === 1
                ? 'produto encontrado'
                : 'produtos encontrados'
            }}
          </p>
        </div>
      </div>

      <!-- Carregando -->
      <div
        v-if="produtoStore.carregando"
        class="py-20 text-center"
      >
        <i
          class="bi bi-arrow-repeat animate-spin text-3xl text-[#045322]"
        ></i>

        <p
          class="mt-4 text-sm text-slate-500"
        >
          Carregando produtos...
        </p>
      </div>

      <!-- Erro -->
      <div
        v-else-if="falhaCarregamento"
        class="rounded-2xl border border-red-200 bg-red-50 p-6 text-center"
      >
        <i
          class="bi bi-exclamation-circle text-2xl text-red-500"
        ></i>

        <p
          class="mt-3 text-sm font-medium text-red-700"
        >
          {{ produtoStore.erro }}
        </p>
      </div>

      <!-- Nenhum produto -->
      <div
        v-else-if="
          produtosFiltrados.length === 0
        "
        class="rounded-2xl border border-slate-200 bg-white px-6 py-16 text-center"
      >
        <i
          class="bi bi-search text-4xl text-slate-300"
        ></i>

        <h3
          class="mt-4 text-lg font-bold text-slate-800"
        >
          Nenhum produto encontrado
        </h3>

        <p
          class="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-500"
        >
          Tente pesquisar por outro nome ou
          remover algum filtro.
        </p>

        <button
          type="button"
          class="mt-6 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#06652a]"
          @click="limparFiltros"
        >
          Limpar filtros
        </button>
      </div>

      <!-- Produtos -->
      <div
        v-else
        class="grid grid-cols-2 gap-3 sm:grid-cols-3 sm:gap-5 xl:grid-cols-4 xl:gap-6"
      >
        <ProdutoCard
          v-for="produto in produtosFiltrados"
          :key="produto.id"
          :produto="produto"
        />
      </div>
    </main>
  </div>
</template>
