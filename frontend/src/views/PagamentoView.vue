<script setup lang="ts">
import {
  computed,
  onMounted,
  ref,
} from 'vue'
import { useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'

import pedidoService, {
  type Pedido,
} from '../services/pedidoService'

import pagamentoService from '../services/pagamentoService'

import cupomService, {
  type ValidarCupomResponse,
} from '../services/cupomService'

import { useAuthStore } from '../stores/authStore'
import { useEnderecoStore } from '../stores/enderecoStore'
import { useModalStore } from '../stores/modalStore'
import { useCarrinhoStore } from '../stores/carrinhoStore'
import { useDemonstracaoStore } from '../stores/demonstracaoStore'

const router = useRouter()

const authStore = useAuthStore()
const enderecoStore = useEnderecoStore()
const carrinhoStore = useCarrinhoStore()
const demonstracaoStore = useDemonstracaoStore()
const modalStore = useModalStore()

const pedido = ref<Pedido | null>(null)

const metodoPagamento = ref<'Pix'>('Pix')
const codigoCupom = ref('')

const cupomAplicado = ref<ValidarCupomResponse | null>(null)
const validandoCupom = ref(false)
const mensagemCupom = ref('')
const erroCupom = ref('')

const carregando = ref(true)
const processando = ref(false)


const enderecoId = ref<number | null>(null)

const pedidoCriado = computed(
  () => pedido.value !== null
)

const itensExibidos = computed(
  () => pedido.value?.itens ?? carrinhoStore.itens
)

const cupomValidoParaCarrinho = computed(
  () =>
    cupomAplicado.value !== null &&
    (
      authStore.demonstracao ||
      cupomAplicado.value.subtotal === carrinhoStore.total
    )
)

const subtotalAtual = computed(
  () =>
    pedido.value?.subtotal ??
    (
      cupomValidoParaCarrinho.value
        ? cupomAplicado.value!.subtotal
        : carrinhoStore.total
    )
)

const descontoAtual = computed(
  () =>
    pedido.value?.desconto ??
    (
      cupomValidoParaCarrinho.value
        ? cupomAplicado.value!.desconto
        : 0
    )
)

function calcularFrete(estado?: string | null): number {
  const uf = estado?.trim().toUpperCase()

  switch (uf) {
    case 'SP':
      return 19.90

    case 'RJ':
    case 'MG':
    case 'ES':
      return 29.90

    case 'PR':
    case 'SC':
    case 'RS':
      return 34.90

    case 'DF':
    case 'GO':
    case 'MT':
    case 'MS':
      return 39.90

    case 'BA':
    case 'SE':
    case 'AL':
    case 'PE':
    case 'PB':
    case 'RN':
    case 'CE':
    case 'PI':
    case 'MA':
      return 49.90

    case 'AC':
    case 'AP':
    case 'AM':
    case 'PA':
    case 'RO':
    case 'RR':
    case 'TO':
      return 59.90

    default:
      return 59.90
  }
}

const enderecoSelecionado = computed(() => {
  if (authStore.demonstracao) {
    return demonstracaoStore.endereco
  }

  if (!enderecoId.value) {
    return null
  }

  return (
    enderecoStore.enderecos.find(
      endereco => endereco.id === enderecoId.value
    ) ?? null
  )
})

const freteCalculado = computed(() =>
  calcularFrete(enderecoSelecionado.value?.estado)
)

const freteAtual = computed(
  () => pedido.value?.frete ?? freteCalculado.value
)

const totalAtual = computed(
  () =>
    pedido.value?.total ??
    subtotalAtual.value -
      descontoAtual.value +
      freteAtual.value
)

const subtotalFormatado = computed(() =>
  formatarMoeda(subtotalAtual.value)
)

const descontoFormatado = computed(() =>
  formatarMoeda(descontoAtual.value)
)

const freteFormatado = computed(() =>
  formatarMoeda(freteAtual.value)
)

const totalFormatado = computed(() =>
  formatarMoeda(totalAtual.value)
)

function formatarMoeda(valor: number) {
  return valor.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}

function voltarParaEndereco() {
  router.push('/enderecos')
}

function aoAlterarCupom() {
  codigoCupom.value = codigoCupom.value.toUpperCase()

  cupomAplicado.value = null
  mensagemCupom.value = ''
  erroCupom.value = ''
}

async function aplicarCupom() {
  const codigo = codigoCupom.value.trim()

  mensagemCupom.value = ''
  erroCupom.value = ''
  cupomAplicado.value = null

  if (!codigo) {
    erroCupom.value = 'Digite o código do cupom.'
    return
  }

  if (carrinhoStore.itens.length === 0) {
    erroCupom.value = 'Seu carrinho está vazio.'
    return
  }

  validandoCupom.value = true

  try {
    const resultado = authStore.demonstracao
      ? await cupomService.validarParaDemonstracao(
          codigo,
          carrinhoStore.itens.map(item => ({
            produtoId: item.produtoId,
            varianteProdutoId: item.varianteProdutoId ?? null,
            quantidade: item.quantidade,
          }))
        )
      : await cupomService.validarParaCliente(codigo)

    cupomAplicado.value = resultado
    codigoCupom.value =
      resultado.codigo.toUpperCase()

    mensagemCupom.value =
      resultado.mensagem ||
      'Cupom aplicado com sucesso!'
  } catch (error: any) {
    console.error(
      'Erro ao validar cupom:',
      error
    )

    erroCupom.value =
      error?.response?.data?.mensagem ||
      'Não foi possível validar esse cupom. Confira o código e tente novamente.'
  } finally {
    validandoCupom.value = false
  }
}

async function criarPedido() {
  if (!enderecoId.value || !enderecoSelecionado.value) {
    modalStore.alerta(
      'Selecione um endereço antes de continuar.',
      'aviso',
      'Endereço não selecionado'
    )

    return
  }

  if (itensExibidos.value.length === 0) {
    modalStore.alerta(
      'Seu carrinho está vazio.',
      'aviso',
      'Carrinho vazio'
    )

    return
  }

  processando.value = true

  try {
    const codigo =
      cupomValidoParaCarrinho.value
        ? codigoCupom.value.trim()
        : ''

    if (authStore.demonstracao) {
      const endereco = demonstracaoStore.endereco

      if (!endereco) {
        throw new Error('Endereço temporário não encontrado.')
      }

      const agora = new Date().toISOString()
      const pedidoId = -Date.now()

      const novoPedido: Pedido = {
        id: pedidoId,
        clienteId: 0,
        codigoCupom: codigo.length > 0 ? codigo : null,
        cep: endereco.cep,
        estado: endereco.estado,
        cidade: endereco.cidade,
        bairro: endereco.bairro,
        rua: endereco.rua,
        numero: endereco.numero,
        complemento: endereco.complemento,
        itens: carrinhoStore.itens.map(item => ({
          id: item.id,
          produtoId: item.produtoId,
          varianteProdutoId: item.varianteProdutoId ?? null,
          nomeVariante: item.nomeVariante ?? null,
          nomeProduto: item.nomeProduto,
          imagemUrl: item.imagemUrl,
          quantidade: item.quantidade,
          precoUnitario: item.precoUnitario,
          subtotal: item.subtotal,
        })),
        subtotal: subtotalAtual.value,
        desconto: descontoAtual.value,
        frete: freteAtual.value,
        total: totalAtual.value,
        status: 'Pendente',
        dataCriacao: agora,
        dataModificacao: null,
      }

      demonstracaoStore.definirPedido(novoPedido)
      pedido.value = novoPedido

      return
    }

    const novoPedido = await pedidoService.criar({
      enderecoId: enderecoId.value,
      codigoCupom:
        codigo.length > 0
          ? codigo
          : null,
    })

    pedido.value = novoPedido
  } catch (error: any) {
    console.error(
      'Erro ao criar pedido:',
      error
    )

    modalStore.alerta(
      error?.response?.data?.mensagem ||
        error?.message ||
        'Não foi possível criar o pedido. Verifique o endereço, o carrinho, o estoque e o cupom informado.',
      'erro',
      'Erro ao criar pedido'
    )
  } finally {
    processando.value = false
  }
}
async function finalizarPagamento() {
  if (!pedido.value) {
    await criarPedido()

    if (!pedido.value) {
      return
    }
  }

  processando.value = true

  try {
    if (authStore.demonstracao) {
      const agora = new Date().toISOString()

      const pagamentoDemonstrativo = {
        id: Math.abs(pedido.value.id),
        pedidoId: pedido.value.id,
        metodo: 'Pix',
        valor: pedido.value.total,
        status: 'Pendente',
        codigoTransacao: `DEMO-${Math.abs(pedido.value.id)}`,
        pixCopiaECola:
          `VAIMPORTS-DEMO|PEDIDO-${Math.abs(pedido.value.id)}|VALOR-${pedido.value.total.toFixed(2)}`,
        dataCriacao: agora,
        dataModificacao: null,
      }

      demonstracaoStore.definirPagamento(
        pagamentoDemonstrativo
      )

      carrinhoStore.limparCarrinhoVisitante()

      await router.push({
        path: '/pedido-confirmado',
        query: {
          pedidoId: pedido.value.id.toString(),
        },
      })

      return
    }

    await pagamentoService.criar(
      pedido.value.id,
      {
        metodo: 'Pix',
      }
    )

    localStorage.setItem(
      'vaimports_ultimo_pedido',
      String(pedido.value.id)
    )

    localStorage.removeItem(
      'vaimports_endereco_checkout'
    )

    await router.push({
      path: '/pedido-confirmado',
      query: {
        pedidoId: pedido.value.id.toString(),
      },
    })
  } catch (error: any) {
    console.error(
      'Erro ao gerar pagamento Pix:',
      error
    )

    modalStore.alerta(
      error?.response?.data?.mensagem ||
        'Não foi possível gerar o Pix. Tente novamente.',
      'erro',
      'Erro ao gerar Pix'
    )
  } finally {
    processando.value = false
  }
}
onMounted(async () => {
  if (authStore.demonstracao) {
    try {
      await carrinhoStore.carregarCarrinho()

      const endereco = demonstracaoStore.endereco

      if (!endereco || carrinhoStore.itens.length === 0) {
        router.replace(
          !endereco ? '/enderecos' : '/carrinho'
        )
        return
      }

      enderecoId.value = endereco.id
    } catch (error) {
      console.error(
        'Erro ao carregar dados da demonstração:',
        error
      )

      modalStore.alerta(
        'Não foi possível carregar os dados da compra demonstrativa.',
        'erro',
        'Erro ao carregar pagamento'
      )
    } finally {
      carregando.value = false
    }

    return
  }

  const enderecoSalvo =
    localStorage.getItem(
      'vaimports_endereco_checkout'
    )

  if (!enderecoSalvo) {
    router.replace('/enderecos')
    return
  }

  const id = Number(enderecoSalvo)

  if (
    !Number.isInteger(id) ||
    id <= 0
  ) {
    localStorage.removeItem(
      'vaimports_endereco_checkout'
    )

    router.replace('/enderecos')
    return
  }

  enderecoId.value = id

  try {
    await Promise.all([
      enderecoStore.carregarEnderecos(),
      carrinhoStore.carregarCarrinho(),
    ])

    const enderecoExiste =
      enderecoStore.enderecos.some(
        endereco =>
          endereco.id === id
      )

    if (!enderecoExiste) {
      localStorage.removeItem(
        'vaimports_endereco_checkout'
      )

      router.replace('/enderecos')
      return
    }
  } catch (error) {
    console.error(
      'Erro ao carregar dados do pagamento:',
      error
    )

    modalStore.alerta(
      'Não foi possível carregar os dados da compra.',
      'erro',
      'Erro ao carregar pagamento'
    )
  } finally {
    carregando.value = false
  }
})
</script>

<template>
  <div class="min-h-screen bg-slate-50 text-slate-900">
    <AppHeader />

    <main
      class="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8"
    >
      <div class="mb-8">
        <button
          type="button"
          class="mb-4 inline-flex items-center gap-2 text-sm font-medium text-slate-600 transition hover:text-[#045322]"
          @click="voltarParaEndereco"
        >
          <i class="bi bi-arrow-left"></i>
          Voltar para endereço
        </button>

        <h1
          class="mt-2 text-3xl font-bold tracking-tight text-slate-900"
        >
          Pagamento
        </h1>

        <p
          class="mt-2 text-sm text-slate-600"
        >
          Confira seu pedido e escolha a forma de pagamento.
        </p>
      </div>

      <div
        v-if="carregando"
        class="rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-sm"
      >
        <i
          class="bi bi-arrow-repeat animate-spin text-2xl text-[#045322]"
        ></i>

        <p
          class="mt-3 text-sm text-slate-600"
        >
          Preparando seu pagamento...
        </p>
      </div>

      <div
        v-else
        class="grid gap-6 lg:grid-cols-[1fr_380px]"
      >
        <section class="space-y-6">

          <!-- Endereço -->
          <div
            class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
          >
            <div
              class="flex items-start justify-between gap-4"
            >
              <div>
                <p
                  class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
                >
                  1. Endereço de entrega
                </p>

                <h2
                  class="mt-1 text-lg font-bold text-slate-900"
                >
                  Onde vamos entregar?
                </h2>
              </div>

              <button
                type="button"
                class="text-sm font-semibold text-[#045322] hover:underline"
                @click="voltarParaEndereco"
              >
                Alterar
              </button>
            </div>

            <div
              v-if="enderecoSelecionado"
              class="mt-5 rounded-xl border border-slate-200 bg-slate-50 p-4"
            >
              <div
                class="flex items-center gap-2"
              >
                <i
                  class="bi bi-geo-alt-fill text-[#045322]"
                ></i>

                <p
                  class="font-semibold text-slate-900"
                >
                  {{ enderecoSelecionado.rua }},
                  {{ enderecoSelecionado.numero }}
                </p>
              </div>

              <p
                class="mt-1 pl-6 text-sm text-slate-600"
              >
                {{ enderecoSelecionado.bairro }}
                -
                {{ enderecoSelecionado.cidade }}
                /
                {{ enderecoSelecionado.estado }}
              </p>

              <p
                v-if="enderecoSelecionado.complemento"
                class="mt-1 pl-6 text-sm text-slate-600"
              >
                {{ enderecoSelecionado.complemento }}
              </p>

              <p
                class="mt-1 pl-6 text-sm text-slate-500"
              >
                CEP: {{ enderecoSelecionado.cep }}
              </p>

              <div
                class="mt-4 flex items-center gap-2 rounded-lg border border-green-100 bg-green-50 px-3 py-2 text-sm text-green-800"
              >
                <i class="bi bi-truck"></i>

                <span>
                  Frete para este endereço:
                  <strong>
                    {{ freteFormatado }}
                  </strong>
                </span>
              </div>
            </div>
          </div>

          <!-- Produtos -->
          <div
            class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
          >
            <div>
              <p
                class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
              >
                2. Pedido
              </p>

              <h2
                class="mt-1 text-lg font-bold text-slate-900"
              >
                Resumo dos produtos
              </h2>
            </div>

            <div
              v-if="itensExibidos.length > 0"
              class="mt-5 space-y-4"
            >
              <div
                v-for="item in itensExibidos"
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
                    Quantidade:
                    {{ item.quantidade }}
                  </p>

                  <p
                    class="mt-1 text-sm font-semibold text-slate-700"
                  >
                    {{ formatarMoeda(item.subtotal) }}
                  </p>
                </div>
              </div>
            </div>

            <div
              v-else
              class="mt-5 rounded-xl bg-slate-50 p-5 text-sm text-slate-600"
            >
              Seu carrinho está vazio.

              <button
                type="button"
                class="ml-1 font-semibold text-[#045322] hover:underline"
                @click="router.push('/catalogo')"
              >
                Ver catálogo
              </button>
            </div>
          </div>

          <!-- Cupom -->
          <div
            class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
          >
            <div>
              <p
                class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
              >
                Cupom de desconto
              </p>

              <h2
                class="mt-1 text-lg font-bold text-slate-900"
              >
                Você tem um cupom?
              </h2>

              <p
                class="mt-1 text-sm text-slate-500"
              >
                Informe o código para aplicar o desconto ao pedido.
              </p>
            </div>

            <div
              class="mt-5 flex flex-col gap-3 sm:flex-row"
            >
              <div
                class="relative flex-1"
              >
                <i
                  class="bi bi-ticket-perforated absolute left-4 top-1/2 -translate-y-1/2 text-slate-400"
                ></i>

                <input
                  v-model="codigoCupom"
                  type="text"
                  maxlength="50"
                  placeholder="Digite seu cupom"
                  :disabled="
                    processando ||
                    pedidoCriado ||
                    validandoCupom
                  "
                  class="w-full rounded-xl border border-slate-200 bg-white py-3 pl-11 pr-4 text-sm uppercase text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10 disabled:bg-slate-100"
                  @input="aoAlterarCupom"
                />
              </div>

              <button
                type="button"
                class="inline-flex items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-50"
                :disabled="
                  processando ||
                  pedidoCriado ||
                  validandoCupom
                "
                @click="aplicarCupom"
              >
                <i
                  v-if="validandoCupom"
                  class="bi bi-arrow-repeat animate-spin"
                ></i>

                <i
                  v-else
                  class="bi bi-check2"
                ></i>

                {{
                  validandoCupom
                    ? 'Validando...'
                    : 'Aplicar'
                }}
              </button>
            </div>

            <p
              v-if="mensagemCupom"
              class="mt-3 flex items-center gap-2 text-sm font-medium text-green-700"
            >
              <i
                class="bi bi-check-circle-fill"
              ></i>

              {{ mensagemCupom }}
            </p>

            <p
              v-if="erroCupom"
              class="mt-3 flex items-center gap-2 text-sm font-medium text-red-600"
            >
              <i
                class="bi bi-exclamation-circle-fill"
              ></i>

              {{ erroCupom }}
            </p>

            <p
              v-if="
                cupomAplicado &&
                cupomValidoParaCarrinho
              "
              class="mt-3 text-xs text-slate-500"
            >
              Desconto de
              {{ descontoFormatado }}
              aplicado ao seu pedido.
            </p>

            <p
              v-if="pedido?.codigoCupom"
              class="mt-3 text-xs font-medium text-green-700"
            >
              Cupom
              {{ pedido?.codigoCupom }}
              confirmado no pedido.
            </p>
          </div>

          <!-- Pagamento -->
          <div
            class="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
          >
            <div>
              <p
                class="text-xs font-semibold uppercase tracking-[0.15em] text-slate-500"
              >
                3. Pagamento
              </p>

              <h2
                class="mt-1 text-lg font-bold text-slate-900"
              >
                Escolha como pagar
              </h2>
            </div>

            <div
              class="mt-5 grid gap-4 sm:grid-cols-2"
            >
              <button
                type="button"
                class="rounded-2xl border p-5 text-left transition"
                :class="
                  metodoPagamento === 'Pix'
                    ? 'border-[#045322] bg-[#045322]/5 ring-2 ring-[#045322]/20'
                    : 'border-slate-200 hover:border-slate-300'
                "
                :disabled="processando"
                @click="
                  metodoPagamento = 'Pix'
                "
              >
                <div
                  class="flex items-center justify-between"
                >
                  <div
                    class="flex h-11 w-11 items-center justify-center rounded-xl bg-[#045322]/10"
                  >
                    <i
                      class="bi bi-qr-code text-xl text-[#045322]"
                    ></i>
                  </div>

                  <i
                    v-if="
                      metodoPagamento === 'Pix'
                    "
                    class="bi bi-check-circle-fill text-xl text-[#045322]"
                  ></i>
                </div>

                <h3
                  class="mt-4 font-bold text-slate-900"
                >
                  Pix
                </h3>

                <p
                  class="mt-1 text-sm text-slate-500"
                >
                  Pagamento rápido e seguro.
                </p>
              </button>

              <div
  class="cursor-not-allowed rounded-2xl border border-slate-200 bg-slate-50 p-5 opacity-70"
  aria-disabled="true"
>
  <div
    class="flex h-11 w-11 items-center justify-center rounded-xl bg-slate-200"
  >
    <i
      class="bi bi-credit-card text-xl text-slate-500"
    ></i>
  </div>

  <h3 class="mt-4 font-bold text-slate-700">
    Cartão
  </h3>

  <p class="mt-1 text-sm text-slate-500">
    Indisponível nesta versão.
  </p>
</div>
            </div>

          </div>
        </section>

        <!-- Resumo da compra -->
        <aside>
          <div
            class="sticky top-24 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
          >
            <h2
              class="text-lg font-bold text-slate-900"
            >
              Resumo da compra
            </h2>

            <div
              class="mt-6 space-y-3"
            >
              <div
                class="flex items-center justify-between text-sm text-slate-600"
              >
                <span>
                  Produtos
                  ({{ itensExibidos.length }})
                </span>

                <span>
                  {{ subtotalFormatado }}
                </span>
              </div>

              <div
                v-if="descontoAtual > 0"
                class="flex items-center justify-between text-sm text-green-700"
              >
                <span>
                  Desconto
                </span>

                <span>
                  - {{ descontoFormatado }}
                </span>
              </div>

              <div
                class="flex items-center justify-between text-sm text-slate-600"
              >
                <span>
                  Frete
                </span>

                <span>
                  {{ freteFormatado }}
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
                    Total
                  </span>

                  <span
                    class="text-2xl font-bold text-[#045322]"
                  >
                    {{ totalFormatado }}
                  </span>
                </div>
              </div>
            </div>

            <button
              type="button"
              class="mt-6 flex w-full items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-50"
              :disabled="
                processando ||
                itensExibidos.length === 0
              "
              @click="finalizarPagamento"
            >
              <i
                v-if="processando"
                class="bi bi-arrow-repeat animate-spin"
              ></i>

              <span>
                {{
                  processando
                    ? 'Processando...'
                    : 'Finalizar pagamento'
                }}
              </span>

              <i
                v-if="!processando"
                class="bi bi-check2"
              ></i>
            </button>

            <p
              class="mt-4 text-center text-xs leading-5 text-slate-500"
            >
              Ao continuar, será gerado um QR Code demonstrativo para a simulação do pagamento Pix.
            </p>
          </div>
        </aside>
      </div>
    </main>
  </div>
</template>
