<script setup lang="ts">
import {
  computed,
  onMounted,
  ref,
} from 'vue'
import { useRoute, useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'

import pedidoService, {
  type Pedido,
} from '../services/pedidoService'

import { useModalStore } from '../stores/modalStore'

import pagamentoService, {
  type Pagamento,
} from '../services/pagamentoService'

const route = useRoute()
const router = useRouter()
const modalStore = useModalStore()

const pedido = ref<Pedido | null>(null)
const pagamento = ref<Pagamento | null>(null)

const carregando = ref(true)

const pedidoId = computed(() => {
  const valor = Number(
    route.query.pedidoId
  )

  return Number.isInteger(valor) &&
    valor > 0
    ? valor
    : null
})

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
  return new Date(data).toLocaleDateString(
    'pt-BR',
    {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    }
  )
}

function voltarParaInicio() {
  router.push('/')
}

function verPedidos() {
  router.push('/pedidos')
}

function irParaCatalogo() {
  router.push('/catalogo')
}

onMounted(async () => {
  if (!pedidoId.value) {
    carregando.value = false

    modalStore.alerta(
      'Não foi possível identificar o pedido. Você será direcionado para a loja.',
      'aviso',
      'Pedido não identificado'
    )

    router.push('/')

    return
  }

  try {
    const [pedidoResultado, pagamentoResultado] =
      await Promise.all([
        pedidoService.obterPorId(
          pedidoId.value
        ),
        pagamentoService.obterPorPedidoId(
          pedidoId.value
        ),
      ])

    pedido.value = pedidoResultado
    pagamento.value = pagamentoResultado
  } catch (error: any) {
    console.error(
      'Erro ao carregar pedido confirmado:',
      error
    )

    modalStore.alerta(
      error?.response?.data?.mensagem ||
        'Não foi possível carregar os dados do pedido.',
      'erro',
      'Erro ao carregar pedido'
    )
  } finally {
    carregando.value = false
  }
})
</script>

<template>
  <div
    class="min-h-screen bg-slate-50 text-slate-900"
  >
    <AppHeader />

    <main
      class="mx-auto max-w-5xl px-4 py-12 sm:px-6 lg:px-8"
    >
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
          Carregando os dados do seu pedido...
        </p>
      </div>

      <!-- Erro -->

      <!-- Sucesso -->
      <div
        v-else-if="pedido && pagamento"
      >
        <!-- Cabeçalho -->
        <section
          class="rounded-3xl border border-slate-200 bg-white px-6 py-10 text-center shadow-sm sm:px-10"
        >
          <div
            class="mx-auto flex h-20 w-20 items-center justify-center rounded-full bg-green-100"
          >
            <i
              class="bi bi-check-lg text-4xl text-[#045322]"
            ></i>
          </div>

          <p
            class="mt-6 text-sm font-semibold uppercase tracking-[0.18em] text-[#045322]"
          >
            Compra realizada
          </p>

          <h1
            class="mt-2 text-3xl font-bold tracking-tight text-slate-900 sm:text-4xl"
          >
            Pedido confirmado!
          </h1>

          <p
            class="mx-auto mt-4 max-w-2xl text-sm leading-6 text-slate-600"
          >
            Obrigado pela sua compra na VaImports.
            Seu pagamento foi aprovado e seu pedido já foi registrado.
          </p>

          <div
            class="mx-auto mt-6 flex max-w-md flex-wrap items-center justify-center gap-3"
          >
            <span
              class="rounded-full bg-green-100 px-4 py-2 text-sm font-semibold text-green-800"
            >
              Pedido #{{ pedido.id }}
            </span>

            <span
              class="rounded-full bg-slate-100 px-4 py-2 text-sm font-semibold text-slate-700"
            >
              {{ pagamento.metodo }}
            </span>

            <span
              class="rounded-full bg-green-100 px-4 py-2 text-sm font-semibold text-green-800"
            >
              {{ pagamento.status }}
            </span>
          </div>
        </section>

        <!-- Informações -->
        <div
          class="mt-6 grid gap-6 lg:grid-cols-[1fr_340px]"
        >
          <section class="space-y-6">
            <!-- Produtos -->
            <div
              class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
            >
              <div>
                <p
                  class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
                >
                  Pedido #{{ pedido.id }}
                </p>

                <h2
                  class="mt-1 text-lg font-bold text-slate-900"
                >
                  Produtos
                </h2>
              </div>

              <div
                class="mt-5 space-y-4"
              >
                <div
                  v-for="item in pedido.itens"
                  :key="item.id"
                  class="flex gap-4 border-b border-slate-100 pb-4 last:border-b-0 last:pb-0"
                >
                  <div
                    class="h-20 w-20 shrink-0 overflow-hidden rounded-xl bg-slate-100"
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
                        class="bi bi-image text-xl"
                      ></i>
                    </div>
                  </div>

                  <div
                    class="min-w-0 flex-1"
                  >
                    <h3
                      class="font-semibold text-slate-900"
                    >
                      {{ item.nomeProduto }}
                    </h3>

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
                    class="font-semibold text-slate-900"
                  >
                    {{
                      formatarMoeda(
                        item.subtotal
                      )
                    }}
                  </p>
                </div>
              </div>
            </div>

            <!-- Endereço -->
            <div
              class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
            >
              <p
                class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
              >
                Entrega
              </p>

              <h2
                class="mt-1 text-lg font-bold text-slate-900"
              >
                Endereço de entrega
              </h2>

              <div
                class="mt-5 rounded-xl bg-slate-50 p-4"
              >
                <div
                  class="flex items-start gap-3"
                >
                  <i
                    class="bi bi-geo-alt-fill mt-0.5 text-[#045322]"
                  ></i>

                  <div>
                    <p
                      class="font-semibold text-slate-900"
                    >
                      {{ pedido.rua }},
                      {{ pedido.numero }}
                    </p>

                    <p
                      class="mt-1 text-sm text-slate-600"
                    >
                      {{ pedido.bairro }}
                      -
                      {{ pedido.cidade }}
                      /
                      {{ pedido.estado }}
                    </p>

                    <p
                      v-if="pedido.complemento"
                      class="mt-1 text-sm text-slate-600"
                    >
                      {{ pedido.complemento }}
                    </p>

                    <p
                      class="mt-1 text-sm text-slate-500"
                    >
                      CEP: {{ pedido.cep }}
                    </p>
                  </div>
                </div>
              </div>
            </div>

            <!-- Pagamento -->
            <div
              class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
            >
              <p
                class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
              >
                Pagamento
              </p>

              <h2
                class="mt-1 text-lg font-bold text-slate-900"
              >
                Pagamento aprovado
              </h2>

              <div
                class="mt-5 grid gap-3 sm:grid-cols-2"
              >
                <div
                  class="rounded-xl bg-slate-50 p-4"
                >
                  <p
                    class="text-xs text-slate-500"
                  >
                    Método
                  </p>

                  <p
                    class="mt-1 font-semibold text-slate-900"
                  >
                    {{ pagamento.metodo }}
                  </p>
                </div>

                <div
                  class="rounded-xl bg-slate-50 p-4"
                >
                  <p
                    class="text-xs text-slate-500"
                  >
                    Status
                  </p>

                  <p
                    class="mt-1 font-semibold text-green-700"
                  >
                    {{ pagamento.status }}
                  </p>
                </div>

                <div
                  class="rounded-xl bg-slate-50 p-4 sm:col-span-2"
                >
                  <p
                    class="text-xs text-slate-500"
                  >
                    Código da transação
                  </p>

                  <p
                    class="mt-1 break-all font-mono text-sm font-semibold text-slate-900"
                  >
                    {{
                      pagamento.codigoTransacao ||
                      'Não informado'
                    }}
                  </p>
                </div>

                <div
                  class="rounded-xl bg-slate-50 p-4 sm:col-span-2"
                >
                  <p
                    class="text-xs text-slate-500"
                  >
                    Data do pagamento
                  </p>

                  <p
                    class="mt-1 font-semibold text-slate-900"
                  >
                    {{
                      formatarData(
                        pagamento.dataCriacao
                      )
                    }}
                  </p>
                </div>
              </div>
            </div>
          </section>

          <!-- Resumo -->
          <aside>
            <div
              class="sticky top-24 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
            >
              <h2
                class="text-lg font-bold text-slate-900"
              >
                Resumo
              </h2>

              <div
                class="mt-6 space-y-3"
              >
                <div
                  class="flex justify-between text-sm text-slate-600"
                >
                  <span>Subtotal</span>

                  <span>
                    {{
                      formatarMoeda(
                        pedido.subtotal
                      )
                    }}
                  </span>
                </div>

                <div
                  v-if="pedido.desconto > 0"
                  class="flex justify-between text-sm text-green-700"
                >
                  <span>Desconto</span>

                  <span>
                    -
                    {{
                      formatarMoeda(
                        pedido.desconto
                      )
                    }}
                  </span>
                </div>

                <div
                  class="flex justify-between text-sm text-slate-600"
                >
                  <span>Frete</span>

                  <span>
                    {{
                      formatarMoeda(
                        pedido.frete
                      )
                    }}
                  </span>
                </div>

                <div
                  class="border-t border-slate-200 pt-4"
                >
                  <div
                    class="flex items-end justify-between gap-4"
                  >
                    <span
                      class="font-semibold text-slate-900"
                    >
                      Total pago
                    </span>

                    <span
                      class="text-2xl font-bold text-[#045322]"
                    >
                      {{
                        formatarMoeda(
                          pedido.total
                        )
                      }}
                    </span>
                  </div>
                </div>
              </div>

              <div
                class="mt-6 rounded-xl bg-green-50 p-4"
              >
                <div
                  class="flex gap-3"
                >
                  <i
                    class="bi bi-shield-check mt-0.5 text-lg text-[#045322]"
                  ></i>

                  <p
                    class="text-xs leading-5 text-green-900"
                  >
                    Seu pagamento foi aprovado e seu pedido está confirmado.
                  </p>
                </div>
              </div>

              <button
                type="button"
                class="mt-6 flex w-full items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-semibold text-white transition hover:bg-[#03421b]"
                @click="irParaCatalogo"
              >
                Continuar comprando
                <i
                  class="bi bi-arrow-right"
                ></i>
              </button>

              <button
                type="button"
                class="mt-3 flex w-full items-center justify-center gap-2 rounded-xl border border-slate-200 px-5 py-3.5 text-sm font-semibold text-slate-700 transition hover:bg-slate-50"
                @click="verPedidos"
              >
                <i
                  class="bi bi-box-seam"
                ></i>
                Meus pedidos
              </button>

              <button
                type="button"
                class="mt-3 w-full text-center text-sm font-medium text-slate-500 hover:text-[#045322]"
                @click="voltarParaInicio"
              >
                Voltar para a página inicial
              </button>
            </div>
          </aside>
        </div>
      </div>
    </main>
  </div>
</template>
