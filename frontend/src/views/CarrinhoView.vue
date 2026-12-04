
<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import { useCarrinhoStore } from '../stores/carrinhoStore'
import { useModalStore } from '../stores/modalStore'

const router = useRouter()
const carrinhoStore = useCarrinhoStore()
const modalStore = useModalStore()

const falhaCarregamento = ref(false)

async function carregarCarrinho() {
  falhaCarregamento.value = false

  await carrinhoStore.carregarCarrinho()

  if (carrinhoStore.erro) {
    falhaCarregamento.value = true

    modalStore.alerta(
      carrinhoStore.erro,
      'erro',
      'Erro ao carregar carrinho'
    )

    carrinhoStore.limparErro()
  }
}

async function verificarErroCarrinho() {
  if (carrinhoStore.erro) {
    modalStore.alerta(
      carrinhoStore.erro,
      'erro',
      'Não foi possível atualizar o carrinho'
    )

    carrinhoStore.limparErro()
  }
}

onMounted(carregarCarrinho)

function irParaCatalogo() {
  router.push('/catalogo')
}

function finalizarCompra() {
  if (carrinhoStore.itens.length === 0) {
    return
  }

  router.push('/enderecos')
}

async function diminuirQuantidade(
  itemId: number,
  quantidadeAtual: number
) {
  if (quantidadeAtual <= 1) {
    return
  }

  await carrinhoStore.atualizarQuantidade(
    itemId,
    quantidadeAtual - 1
  )

  await verificarErroCarrinho()
}

async function aumentarQuantidade(
  itemId: number,
  quantidadeAtual: number
) {
  await carrinhoStore.atualizarQuantidade(
    itemId,
    quantidadeAtual + 1
  )

  await verificarErroCarrinho()
}

async function removerItem(itemId: number) {
  await carrinhoStore.removerDoCarrinho(itemId)
  await verificarErroCarrinho()
}

function formatarPreco(valor: number) {
  return valor.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <AppHeader />

    <main>
      <!-- Cabeçalho -->
      <section class="bg-[#045322] text-white">
        <div
          class="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8"
        >
          <p class="mb-2 text-sm font-medium text-white/80">
            Seu pedido
          </p>

          <h1
            class="text-3xl font-bold tracking-tight sm:text-4xl"
          >
            Meu carrinho
          </h1>

          <p class="mt-2 text-sm text-white/80 sm:text-base">
            Confira seus produtos antes de finalizar
            a compra.
          </p>
        </div>
      </section>

      <div
        class="mx-auto max-w-6xl px-4 py-8 sm:px-6 lg:px-8"
      >
        <!-- Carregando -->
        <section
          v-if="carrinhoStore.carregando"
          class="flex min-h-64 items-center justify-center rounded-2xl border border-gray-200 bg-white shadow-sm"
        >
          <div
            class="flex items-center gap-3 text-sm text-gray-500"
          >
            <i
              class="bi bi-arrow-repeat animate-spin text-xl text-[#045322]"
            ></i>

            Carregando seu carrinho...
          </div>
        </section>

        <!-- Falha ao carregar -->
        <section
          v-else-if="falhaCarregamento"
          class="rounded-2xl border border-gray-200 bg-white px-6 py-14 text-center shadow-sm"
        >
          <div
            class="mx-auto flex h-14 w-14 items-center justify-center rounded-full bg-gray-100"
          >
            <i
              class="bi bi-arrow-clockwise text-2xl text-[#045322]"
            ></i>
          </div>

          <h2 class="mt-4 text-lg font-bold text-gray-900">
            Não foi possível carregar seu carrinho
          </h2>

          <p class="mt-2 text-sm text-gray-500">
            Tente carregar seus produtos novamente.
          </p>

          <button
            type="button"
            class="mt-5 inline-flex items-center gap-2 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
            @click="carregarCarrinho"
          >
            <i class="bi bi-arrow-clockwise"></i>
            Tentar novamente
          </button>
        </section>

        <!-- Carrinho vazio -->
        <section
          v-else-if="carrinhoStore.itens.length === 0"
          class="rounded-2xl border border-gray-200 bg-white px-6 py-14 text-center shadow-sm"
        >
          <div
            class="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-[#045322]/10"
          >
            <i
              class="bi bi-cart3 text-2xl text-[#045322]"
            ></i>
          </div>

          <h2 class="mt-5 text-xl font-bold text-gray-900">
            Seu carrinho está vazio
          </h2>

          <p
            class="mx-auto mt-2 max-w-md text-sm leading-6 text-gray-500"
          >
            Adicione produtos ao carrinho para começar
            sua compra.
          </p>

          <button
            type="button"
            class="mt-6 inline-flex items-center gap-2 rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
            @click="irParaCatalogo"
          >
            <i class="bi bi-bag"></i>
            Ver catálogo
          </button>
        </section>

        <!-- Carrinho com produtos -->
        <section
          v-else
          class="grid grid-cols-1 gap-6 lg:grid-cols-[1fr_360px]"
        >
          <!-- Produtos -->
          <div class="space-y-4">
            <article
              v-for="item in carrinhoStore.itens"
              :key="item.id"
              class="rounded-2xl border border-gray-200 bg-white p-4 shadow-sm sm:p-5"
            >
              <div class="flex flex-col gap-5 sm:flex-row">
                <!-- Imagem -->
                <div
                  class="flex h-32 w-full shrink-0 items-center justify-center overflow-hidden rounded-xl bg-gray-50 sm:h-32 sm:w-32"
                >
                  <img
                    v-if="item.imagemUrl"
                    :src="item.imagemUrl"
                    :alt="item.nomeProduto"
                    class="h-full w-full object-contain p-3"
                  />

                  <i
                    v-else
                    class="bi bi-image text-3xl text-gray-300"
                  ></i>
                </div>

                <!-- Informações -->
                <div class="min-w-0 flex-1">
                  <div
                    class="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between"
                  >
                    <div>
                      <h2 class="text-base font-bold text-gray-900">
                        {{ item.nomeProduto }}
                      </h2>

                      <!-- Capacidade selecionada -->
                      <p
                        v-if="item.nomeVariante"
                        class="mt-1 inline-flex items-center rounded-md bg-[#045322]/10 px-2.5 py-1 text-xs font-semibold text-[#045322]"
                      >
                        {{ item.nomeVariante }}
                      </p>

                      <p class="mt-2 text-sm text-gray-500">
                        {{ formatarPreco(item.precoUnitario) }}
                        por unidade
                      </p>
                    </div>

                    <p class="text-lg font-bold text-gray-900">
                      {{ formatarPreco(item.subtotal) }}
                    </p>
                  </div>

                  <div
                    class="mt-5 flex flex-wrap items-center justify-between gap-4"
                  >
                    <!-- Quantidade -->
                    <div
                      class="flex items-center overflow-hidden rounded-xl border border-gray-200"
                    >
                      <button
                        type="button"
                        class="flex h-10 w-10 items-center justify-center text-gray-600 transition hover:bg-gray-50 disabled:cursor-not-allowed disabled:opacity-40"
                        :disabled="
                          item.quantidade <= 1 ||
                          carrinhoStore.carregando
                        "
                        @click="
                          diminuirQuantidade(
                            item.id,
                            item.quantidade
                          )
                        "
                      >
                        <i class="bi bi-dash"></i>
                      </button>

                      <span
                        class="flex h-10 min-w-10 items-center justify-center border-x border-gray-200 px-3 text-sm font-semibold text-gray-900"
                      >
                        {{ item.quantidade }}
                      </span>

                      <button
                        type="button"
                        class="flex h-10 w-10 items-center justify-center text-gray-600 transition hover:bg-gray-50 disabled:cursor-not-allowed disabled:opacity-40"
                        :disabled="carrinhoStore.carregando"
                        @click="
                          aumentarQuantidade(
                            item.id,
                            item.quantidade
                          )
                        "
                      >
                        <i class="bi bi-plus"></i>
                      </button>
                    </div>

                    <!-- Remover -->
                    <button
                      type="button"
                      class="inline-flex items-center gap-2 text-sm font-semibold text-red-600 transition hover:text-red-700 disabled:cursor-not-allowed disabled:opacity-50"
                      :disabled="carrinhoStore.carregando"
                      @click="removerItem(item.id)"
                    >
                      <i class="bi bi-trash3"></i>
                      Remover
                    </button>
                  </div>
                </div>
              </div>
            </article>

            <!-- Continuar comprando -->
            <button
              type="button"
              class="inline-flex items-center gap-2 text-sm font-semibold text-[#045322] transition hover:text-[#03421b]"
              @click="irParaCatalogo"
            >
              <i class="bi bi-arrow-left"></i>
              Continuar comprando
            </button>
          </div>

          <!-- Resumo -->
          <aside
            class="h-fit rounded-2xl border border-gray-200 bg-white p-5 shadow-sm sm:p-6 lg:sticky lg:top-24"
          >
            <h2 class="text-lg font-bold text-gray-900">
              Resumo do pedido
            </h2>

            <div
              class="mt-5 space-y-4 border-b border-gray-100 pb-5"
            >
              <div
                class="flex items-center justify-between gap-4 text-sm"
              >
                <span class="text-gray-500">
                  Produtos
                </span>

                <span class="font-medium text-gray-900">
                  {{ carrinhoStore.quantidadeTotal }}
                  {{
                    carrinhoStore.quantidadeTotal === 1
                      ? 'item'
                      : 'itens'
                  }}
                </span>
              </div>

              <div
                class="flex items-center justify-between gap-4 text-sm"
              >
                <span class="text-gray-500">
                  Subtotal
                </span>

                <span class="font-medium text-gray-900">
                  {{ formatarPreco(carrinhoStore.total) }}
                </span>
              </div>

              <div
                class="flex items-center justify-between gap-4 text-sm"
              >
                <span class="text-gray-500">
                  Frete
                </span>

                <span class="font-medium text-[#045322]">
                  A calcular
                </span>
              </div>
            </div>

            <div
              class="mt-5 flex items-end justify-between gap-4"
            >
              <span class="text-sm font-semibold text-gray-600">
                Total
              </span>

              <span class="text-2xl font-bold text-gray-900">
                {{ formatarPreco(carrinhoStore.total) }}
              </span>
            </div>

            <button
              type="button"
              class="mt-6 flex w-full items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-50"
              :disabled="
                carrinhoStore.itens.length === 0 ||
                carrinhoStore.carregando
              "
              @click="finalizarCompra"
            >
              Continuar para endereço
              <i class="bi bi-arrow-right"></i>
            </button>

            <div
              class="mt-4 flex items-start gap-3 rounded-xl bg-gray-50 p-3"
            >
              <i
                class="bi bi-shield-check mt-0.5 text-[#045322]"
              ></i>

              <p class="text-xs leading-5 text-gray-500">
                Seus dados são protegidos durante todo
                o processo de compra.
              </p>
            </div>
          </aside>
        </section>
      </div>
    </main>
  </div>
</template>
