<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { RouterLink } from 'vue-router'
import type { Produto } from '../types/produto'
import { useCarrinhoStore } from '../stores/carrinhoStore'

const props = defineProps<{
  produto: Produto
}>()

const carrinhoStore = useCarrinhoStore()

const imagemIndisponivel = ref(false)
const adicionando = ref(false)
const mensagemSucesso = ref(false)
const mostrarVariantes = ref(false)
const mensagemErro = ref('')
const varianteSelecionadaId = ref<number | null>(null)

const variantesAtivas = computed(() =>
  (props.produto.variantes ?? []).filter(
    variante => variante.ativo
  )
)

const varianteSelecionada = computed(() =>
  variantesAtivas.value.find(
    variante => variante.id === varianteSelecionadaId.value
  ) ?? null
)

const precoExibido = computed(() =>
  varianteSelecionada.value?.preco ?? props.produto.preco
)

const estoqueExibido = computed(() => {
  if (variantesAtivas.value.length > 0) {
    return varianteSelecionada.value?.estoque ?? 0
  }

  return props.produto.estoque
})

watch(
  () => props.produto.imagemUrl,
  () => {
    imagemIndisponivel.value = false
  }
)

watch(
  variantesAtivas,
  variantes => {
    if (
      !variantes.some(
        variante => variante.id === varianteSelecionadaId.value
      )
    ) {
      varianteSelecionadaId.value = null
    }

    if (variantes.length === 0) {
      mostrarVariantes.value = false
    }
  }
)

function formatarPreco(preco: number): string {
  return preco.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}

function abrirSeletor() {
  mensagemErro.value = ''
  mensagemSucesso.value = false

  if (adicionando.value) return

  if (variantesAtivas.value.length > 0) {
    varianteSelecionadaId.value = null
    mostrarVariantes.value = !mostrarVariantes.value
    return
  }

  if (props.produto.estoque <= 0) return

  adicionarAoCarrinho()
}

async function adicionarAoCarrinho() {
  if (adicionando.value) return

  if (
    variantesAtivas.value.length > 0 &&
    varianteSelecionadaId.value === null
  ) {
    mensagemErro.value = 'Selecione uma capacidade.'
    return
  }

  if (estoqueExibido.value <= 0) {
    mensagemErro.value = 'Esta opção está esgotada.'
    return
  }

  adicionando.value = true
  mensagemErro.value = ''
  mensagemSucesso.value = false
  carrinhoStore.limparErro()

  try {
    const sucesso = await carrinhoStore.adicionarAoCarrinho(
      props.produto.id,
      1,
      varianteSelecionadaId.value
    )

    if (sucesso) {
      mensagemSucesso.value = true
      mostrarVariantes.value = false
      varianteSelecionadaId.value = null

      setTimeout(() => {
        mensagemSucesso.value = false
      }, 2500)
    } else {
      mensagemErro.value =
        carrinhoStore.erro || 'Não foi possível adicionar ao carrinho.'
    }
  } catch {
    mensagemErro.value = 'Não foi possível adicionar ao carrinho.'
  } finally {
    adicionando.value = false
  }
}
</script>

<template>
  <article
    class="group relative overflow-visible rounded-2xl border border-slate-200/80 bg-white transition duration-300 hover:-translate-y-1 hover:border-[#045322]/25 hover:shadow-xl"
  >
    <RouterLink
      :to="{ name: 'produto-detalhe', params: { id: produto.id } }"
      class="block overflow-hidden rounded-t-2xl"
    >
      <div
        class="relative flex aspect-square items-center justify-center overflow-hidden bg-slate-50 p-6"
      >
        <img
          v-if="produto.imagemUrl && !imagemIndisponivel"
          :src="produto.imagemUrl"
          :alt="produto.nome"
          loading="lazy"
          class="h-full w-full object-contain transition duration-500 group-hover:scale-105"
          @error="imagemIndisponivel = true"
        />

        <div
          v-else
          class="flex h-full w-full flex-col items-center justify-center gap-3 text-slate-300"
        >
          <i class="bi bi-image text-5xl"></i>
          <span class="text-xs font-medium text-slate-400">
            Imagem indisponível
          </span>
        </div>

        <span
          v-if="produto.destaque"
          class="absolute left-3 top-3 rounded-full bg-white/90 px-3 py-1 text-[10px] font-bold uppercase tracking-wider text-[#045322] shadow-sm"
        >
          Destaque
        </span>
      </div>
    </RouterLink>

    <div class="p-4 sm:p-5">
      <p class="text-[10px] font-semibold uppercase tracking-[0.16em] text-slate-400">
        {{ produto.categoriaNome }}
      </p>

      <RouterLink
        :to="{ name: 'produto-detalhe', params: { id: produto.id } }"
        class="mt-2 block min-h-12 text-sm font-semibold leading-6 text-slate-900 transition hover:text-[#045322] sm:text-base"
      >
        {{ produto.nome }}
      </RouterLink>

      <div class="mt-4 flex items-end justify-between gap-2">
        <div class="min-w-0">
          <p class="text-[10px] text-slate-400">
            {{ variantesAtivas.length > 0 && varianteSelecionada
              ? varianteSelecionada.nome
              : 'Preço' }}
          </p>

          <p class="mt-1 text-base font-bold text-[#045322] sm:text-lg">
            {{ formatarPreco(precoExibido) }}
          </p>

          <p
            v-if="variantesAtivas.length === 0 && produto.estoque > 0"
            class="mt-1 text-[10px] text-slate-400"
          >
            {{ produto.estoque }} disponíveis
          </p>

          <p
            v-else-if="variantesAtivas.length === 0"
            class="mt-1 text-[10px] font-medium text-red-500"
          >
            Esgotado
          </p>

          <p
            v-else-if="varianteSelecionada"
            class="mt-1 text-[10px] text-slate-400"
          >
            {{ varianteSelecionada.estoque }} disponíveis
          </p>

          <p
            v-else
            class="mt-1 text-[10px] text-slate-400"
          >
            {{ variantesAtivas.length }} opções disponíveis
          </p>
        </div>

        <button
          type="button"
          :disabled="
            adicionando ||
            (variantesAtivas.length === 0 && produto.estoque <= 0)
          "
          :aria-label="
            variantesAtivas.length > 0
              ? 'Escolher capacidade e adicionar ao carrinho'
              : 'Adicionar ao carrinho'
          "
          :title="
            variantesAtivas.length > 0
              ? 'Escolher capacidade'
              : 'Adicionar ao carrinho'
          "
          class="flex h-11 w-11 shrink-0 items-center justify-center rounded-full transition duration-200"
          :class="
            mensagemSucesso
              ? 'bg-green-100 text-[#045322]'
              : 'bg-[#045322] text-white hover:bg-[#06652a] disabled:cursor-not-allowed disabled:bg-slate-200 disabled:text-slate-400'
          "
          @click="abrirSeletor"
        >
          <i
            v-if="adicionando"
            class="bi bi-arrow-repeat animate-spin text-lg"
          ></i>
          <i
            v-else-if="mensagemSucesso"
            class="bi bi-check-lg text-lg"
          ></i>
          <i
            v-else
            class="bi bi-bag-plus text-lg"
          ></i>
        </button>
      </div>

      <div
        v-if="mostrarVariantes"
        class="mt-4 rounded-xl border border-slate-200 bg-slate-50 p-3"
      >
        <p class="mb-2 text-xs font-semibold text-slate-700">
          Escolha a capacidade
        </p>

        <div class="flex flex-wrap gap-2">
          <button
            v-for="variante in variantesAtivas"
            :key="variante.id"
            type="button"
            :disabled="variante.estoque <= 0"
            class="rounded-lg border px-3 py-2 text-xs font-medium transition"
            :class="
              varianteSelecionadaId === variante.id
                ? 'border-[#045322] bg-[#045322] text-white'
                : 'border-slate-200 bg-white text-slate-700 hover:border-[#045322]'
            "
            @click="
              varianteSelecionadaId = variante.id;
              mensagemErro = ''
            "
          >
            {{ variante.nome }}
            <span v-if="variante.estoque <= 0"> (Esgotado)</span>
          </button>
        </div>

        <p
          v-if="varianteSelecionada"
          class="mt-3 text-xs font-semibold text-[#045322]"
        >
          {{ formatarPreco(varianteSelecionada.preco) }}
        </p>

        <div class="mt-3 flex gap-2">
          <button
            type="button"
            class="flex-1 rounded-lg border border-slate-200 bg-white px-3 py-2 text-xs font-semibold text-slate-600 transition hover:bg-slate-100"
            @click="
              mostrarVariantes = false;
              varianteSelecionadaId = null;
              mensagemErro = ''
            "
          >
            Cancelar
          </button>

          <button
            type="button"
            :disabled="
              !varianteSelecionada ||
              varianteSelecionada.estoque <= 0 ||
              adicionando
            "
            class="flex-1 rounded-lg bg-[#045322] px-3 py-2 text-xs font-semibold text-white transition hover:bg-[#06652a] disabled:cursor-not-allowed disabled:bg-slate-300"
            @click="adicionarAoCarrinho"
          >
            {{ adicionando ? 'Adicionando...' : 'Adicionar' }}
          </button>
        </div>
      </div>

      <p
        v-if="mensagemErro"
        class="mt-2 text-xs text-red-500"
      >
        {{ mensagemErro }}
      </p>

      <p
        v-if="mensagemSucesso"
        class="mt-2 text-xs font-medium text-[#045322]"
      >
        Adicionado ao carrinho!
      </p>
    </div>
  </article>
</template>
