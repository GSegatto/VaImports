<script setup lang="ts">
import {
  onMounted,
  ref,
} from 'vue'
import { useRouter } from 'vue-router'
import { useModalStore } from '../stores/modalStore'

import AppHeader from '../components/AppHeader.vue'

import pedidoService, {
  type Pedido,
} from '../services/pedidoService'

const router = useRouter()
const modalStore = useModalStore()

const pedidos = ref<Pedido[]>([])

const carregando = ref(true)

function formatarMoeda(valor: number) {
  return valor.toLocaleString(
    'pt-BR',
    {
      style: 'currency',
      currency: 'BRL',
    }
  )
}

function formatarData(data: string) {
  return new Date(data).toLocaleString(
    'pt-BR',
    {
      timeZone: 'America/Sao_Paulo',
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    }
  )
}

function classeStatus(status: string) {
  switch (status.toLowerCase()) {
    case 'pago':
      return 'bg-green-100 text-green-800'

    case 'pendente':
      return 'bg-yellow-100 text-yellow-800'

    case 'cancelado':
      return 'bg-red-100 text-red-800'

    case 'enviado':
      return 'bg-blue-100 text-blue-800'

    case 'entregue':
      return 'bg-emerald-100 text-emerald-800'

    default:
      return 'bg-slate-100 text-slate-700'
  }
}

function irParaCatalogo() {
  router.push('/catalogo')
}

function voltarInicio() {
  router.push('/')
}

function abrirPedido(pedidoId: number) {
  router.push({
    path: '/pedido-confirmado',
    query: {
      pedidoId: pedidoId.toString(),
    },
  })
}

async function carregarPedidos() {
  carregando.value = true

  try {
    pedidos.value =
      await pedidoService.listar()
  } catch (error: any) {
    console.error(
      'Erro ao carregar pedidos:',
      error
    )

    modalStore.alerta(
      error?.response?.data?.mensagem ||
        'Não foi possível carregar seus pedidos.',
      'erro',
      'Erro ao carregar pedidos'
    )
  } finally {
    carregando.value = false
  }
}

onMounted(() => {
  carregarPedidos()
})
</script>

<template>
  <div
    class="min-h-screen bg-slate-50 text-slate-900"
  >
    <AppHeader />

    <main
      class="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8"
    >
      <div
        class="mb-8 flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between"
      >
        <div>
          <p
            class="text-sm font-semibold uppercase tracking-[0.18em] text-[#045322]"
          >
            Minha conta
          </p>

          <h1
            class="mt-2 text-3xl font-bold tracking-tight text-slate-900"
          >
            Meus pedidos
          </h1>

          <p
            class="mt-2 text-sm text-slate-600"
          >
            Acompanhe suas compras realizadas na VaImports.
          </p>
        </div>

        <button
          type="button"
          class="inline-flex items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
          @click="irParaCatalogo"
        >
          <i class="bi bi-bag"></i>
          Continuar comprando
        </button>
      </div>

      <!-- Carregando -->
      <div
        v-if="carregando"
        class="rounded-2xl border border-slate-200 bg-white p-10 text-center shadow-sm"
      >
        <i
          class="bi bi-arrow-repeat animate-spin text-3xl text-[#045322]"
        ></i>

        <p
          class="mt-4 text-sm text-slate-600"
        >
          Carregando seus pedidos...
        </p>
      </div>

      <!-- Nenhum pedido -->
      <div
        v-else-if="pedidos.length === 0"
        class="rounded-2xl border border-slate-200 bg-white p-10 text-center shadow-sm"
      >
        <div
          class="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-slate-100"
        >
          <i
            class="bi bi-box-seam text-3xl text-slate-400"
          ></i>
        </div>

        <h2
          class="mt-5 text-xl font-bold text-slate-900"
        >
          Você ainda não fez nenhum pedido
        </h2>

        <p
          class="mx-auto mt-2 max-w-md text-sm leading-6 text-slate-600"
        >
          Quando você realizar uma compra, seus pedidos aparecerão aqui.
        </p>

        <button
          type="button"
          class="mt-6 rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
          @click="irParaCatalogo"
        >
          Explorar produtos
        </button>
      </div>

      <!-- Lista -->
      <div
        v-else
        class="space-y-5"
      >
        <article
          v-for="pedido in pedidos"
          :key="pedido.id"
          class="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm"
        >
          <!-- Cabeçalho -->
          <div
            class="flex flex-col gap-4 border-b border-slate-100 p-5 sm:flex-row sm:items-center sm:justify-between"
          >
            <div>
              <div
                class="flex flex-wrap items-center gap-3"
              >
                <h2
                  class="font-bold text-slate-900"
                >
                  Pedido #{{ pedido.id }}
                </h2>

                <span
                  class="rounded-full px-3 py-1 text-xs font-semibold"
                  :class="
                    classeStatus(
                      pedido.status
                    )
                  "
                >
                  {{ pedido.status }}
                </span>
              </div>

              <p
                class="mt-2 text-sm text-slate-500"
              >
                Realizado em
                {{ formatarData(
                  pedido.dataCriacao
                ) }}
              </p>
            </div>

            <div
              class="text-left sm:text-right"
            >
              <p
                class="text-xs text-slate-500"
              >
                Total
              </p>

              <p
                class="mt-1 text-xl font-bold text-[#045322]"
              >
                {{
                  formatarMoeda(
                    pedido.total
                  )
                }}
              </p>
            </div>
          </div>

          <!-- Produtos -->
          <div class="p-5">
            <div
              class="space-y-4"
            >
              <div
                v-for="item in pedido.itens.slice(0, 3)"
                :key="item.id"
                class="flex gap-4"
              >
                <div
                  class="h-16 w-16 shrink-0 overflow-hidden rounded-xl bg-slate-100"
                >
                  <img
                    v-if="item.imagemUrl"
                    :src="item.imagemUrl"
                    :alt="item.nomeProduto"
                    class="h-full w-full object-cover"
                  />

                  <div
                    v-else
                    class="flex h-full w-full items-center justify-center text-slate-400"
                  >
                    <i
                      class="bi bi-image"
                    ></i>
                  </div>
                </div>

                <div
                  class="min-w-0 flex-1"
                >
                  <p
                    class="font-semibold text-slate-900"
                  >
                    {{ item.nomeProduto }}
                  </p>

                  <p
                    class="mt-1 text-sm text-slate-500"
                  >
                    {{ item.quantidade }}x
                    {{
                      formatarMoeda(
                        item.precoUnitario
                      )
                    }}
                  </p>
                </div>

                <p
                  class="text-sm font-semibold text-slate-800"
                >
                  {{
                    formatarMoeda(
                      item.subtotal
                    )
                  }}
                </p>
              </div>
            </div>

            <p
              v-if="pedido.itens.length > 3"
              class="mt-4 text-sm text-slate-500"
            >
              + {{ pedido.itens.length - 3 }}
              outro(s) produto(s)
            </p>
          </div>

          <!-- Rodapé -->
          <div
            class="flex flex-col gap-3 border-t border-slate-100 bg-slate-50 p-5 sm:flex-row sm:items-center sm:justify-between"
          >
            <div
              class="text-sm text-slate-600"
            >
              <span
                v-if="pedido.codigoCupom"
              >
                Cupom:
                <strong>
                  {{ pedido.codigoCupom }}
                </strong>
              </span>

              <span v-else>
                Frete:
                <strong>
                  {{
                    formatarMoeda(
                      pedido.frete
                    )
                  }}
                </strong>
              </span>
            </div>

            <button
              type="button"
              class="inline-flex items-center justify-center gap-2 rounded-xl border border-slate-200 bg-white px-5 py-2.5 text-sm font-semibold text-slate-700 transition hover:border-[#045322] hover:text-[#045322]"
              @click="
                abrirPedido(pedido.id)
              "
            >
              Ver pedido
              <i
                class="bi bi-arrow-right"
              ></i>
            </button>
          </div>
        </article>
      </div>

      <div
        class="mt-8 text-center"
      >
        <button
          type="button"
          class="text-sm font-medium text-slate-500 transition hover:text-[#045322]"
          @click="voltarInicio"
        >
          <i class="bi bi-arrow-left"></i>
          Voltar para a página inicial
        </button>
      </div>
    </main>
  </div>
</template>