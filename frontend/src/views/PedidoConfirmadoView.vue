<script setup lang="ts">
import {
  computed,
  onMounted,
  ref,
} from 'vue'
import { useRoute, useRouter } from 'vue-router'
import QRCode from 'qrcode'

import AppHeader from '../components/AppHeader.vue'

import pedidoService, {
  type Pedido,
} from '../services/pedidoService'

import { useModalStore } from '../stores/modalStore'
import { useCarrinhoStore } from '../stores/carrinhoStore'
import { useAuthStore } from '../stores/authStore'
import { useDemonstracaoStore } from '../stores/demonstracaoStore'

import pagamentoService, {
  type Pagamento,
} from '../services/pagamentoService'

const route = useRoute()
const router = useRouter()
const modalStore = useModalStore()
const carrinhoStore = useCarrinhoStore()
const authStore = useAuthStore()
const demonstracaoStore = useDemonstracaoStore()

const pedido = ref<Pedido | null>(null)
const pagamento = ref<Pagamento | null>(null)

const carregando = ref(true)
const confirmandoPagamento = ref(false)
const cancelandoPedido = ref(false)
const restaurandoCarrinho = ref(false)
const qrCodeDataUrl = ref('')
const mensagemPagamento = ref('')

const pagamentoAprovado = computed(
  () => pagamento.value?.status?.toLowerCase() === 'aprovado'
)

const pagamentoCancelado = computed(
  () =>
    pagamento.value?.status?.toLowerCase() === 'cancelado' ||
    pedido.value?.status?.toLowerCase() === 'cancelado'
)

const pedidoPendente = computed(
  () =>
    pedido.value?.status?.toLowerCase() === 'pendente' &&
    !pagamentoAprovado.value &&
    !pagamentoCancelado.value
)

const pedidoId = computed(() => {
  const valor = Number(route.query.pedidoId)

  if (!Number.isInteger(valor) || valor === 0) {
    return null
  }

  if (authStore.demonstracao) {
    return valor < 0 ? valor : null
  }

  return valor > 0 ? valor : null
})

function formatarMoeda(valor: number) {
  return valor.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}

function formatarData(data: string) {
  return new Date(data).toLocaleDateString('pt-BR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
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

async function cancelarPedido() {
  const id = pedidoId.value

  if (authStore.demonstracao || !id || !pedidoPendente.value || cancelandoPedido.value) return

  const confirmado = await modalStore.confirmar(
    'Deseja realmente cancelar este pedido? Essa ação não poderá ser desfeita.',
    'Cancelar pedido',
    'Sim, cancelar'
  )

  if (!confirmado) return

  cancelandoPedido.value = true

  try {
    await pedidoService.cancelar(id)

    const [pedidoAtualizado, pagamentoAtualizado] =
      await Promise.all([
        pedidoService.obterPorId(id),
        pagamentoService.obterPorPedidoId(id),
      ])

    pedido.value = pedidoAtualizado
    pagamento.value = pagamentoAtualizado
    qrCodeDataUrl.value = ''

    mensagemPagamento.value =
      'Pedido cancelado conforme sua solicitação. Nenhum pagamento foi aprovado.'
  } catch (error: any) {
    console.error('Erro ao cancelar pedido:', error)

    modalStore.alerta(
      error?.response?.data?.mensagem ||
        'Não foi possível cancelar o pedido. Atualize a página e tente novamente.',
      'erro',
      'Erro ao cancelar pedido'
    )
  } finally {
    cancelandoPedido.value = false
  }
}

async function restaurarCarrinho() {
  if (!pedido.value || restaurandoCarrinho.value) return

  restaurandoCarrinho.value = true

  try {
    const quantidade = await carrinhoStore.restaurarItensPedido(
      pedido.value.itens.map(item => ({
        produtoId: item.produtoId,
        varianteProdutoId: item.varianteProdutoId ?? null,
        quantidade: item.quantidade,
      }))
    )

    router.push('/carrinho')

    modalStore.alerta(
      quantidade > 0
        ? `${quantidade} unidade(s) foram adicionadas ao seu carrinho, respeitando o estoque disponível.`
        : 'Nenhum item pôde ser restaurado. Os produtos podem estar sem estoque ou indisponíveis.',
      quantidade > 0 ? 'sucesso' : 'aviso',
      'Carrinho atualizado'
    )
  } catch (error) {
    console.error('Erro ao restaurar itens do pedido:', error)

    modalStore.alerta(
      'Não foi possível restaurar os produtos no carrinho. Tente novamente.',
      'erro',
      'Erro ao restaurar carrinho'
    )
  } finally {
    restaurandoCarrinho.value = false
  }
}

async function copiarPix() {
  const codigo = pagamento.value?.pixCopiaECola

  if (!codigo) return

  try {
    await navigator.clipboard.writeText(codigo)
    mensagemPagamento.value = 'Código demonstrativo copiado.'
  } catch (error) {
    console.error('Erro ao copiar código Pix:', error)

    modalStore.alerta(
      'Não foi possível copiar o código. Tente novamente.',
      'erro',
      'Erro ao copiar'
    )
  }
}

async function simularConfirmacao() {
  const id = pedidoId.value

  if (!id || !pagamento.value || confirmandoPagamento.value) return

  confirmandoPagamento.value = true
  mensagemPagamento.value = ''

  try {
    if (authStore.demonstracao) {
      if (!pedido.value || !pagamento.value) {
        throw new Error('Pedido demonstrativo não encontrado.')
      }

      const agora = new Date().toISOString()

      const pedidoAtualizado: Pedido = {
        ...pedido.value,
        status: 'Pago',
        dataModificacao: agora,
      }

      const pagamentoAtualizado: Pagamento = {
        ...pagamento.value,
        status: 'Aprovado',
        codigoTransacao: `DEMO-APROVADO-${Math.abs(id)}`,
        dataModificacao: agora,
      }

      pedido.value = pedidoAtualizado
      pagamento.value = pagamentoAtualizado

      demonstracaoStore.definirPedido(pedidoAtualizado)
      demonstracaoStore.definirPagamento(pagamentoAtualizado)

      qrCodeDataUrl.value = ''

      mensagemPagamento.value =
        'Simulação concluída! O pagamento foi aprovado apenas nesta demonstração. Nenhum pedido ou estoque foi alterado no banco de dados.'

      return
    }

    const pagamentoAtualizado =
      await pagamentoService.simularConfirmacao(id)

    const pedidoAtualizado =
      await pedidoService.obterPorId(id)

    pagamento.value = pagamentoAtualizado
    pedido.value = pedidoAtualizado

    if (pagamentoAtualizado.status.toLowerCase() === 'cancelado') {
      mensagemPagamento.value =
        'O estoque mudou enquanto seu pedido aguardava pagamento. Por segurança, o pedido foi cancelado e o pagamento não foi aprovado. Nenhuma unidade foi descontada do estoque.'

      qrCodeDataUrl.value = ''
    } else {
      mensagemPagamento.value =
        'Simulação concluída. O pagamento e o pedido foram atualizados.'
    }
  } catch (error: any) {
    console.error('Erro ao simular confirmação do Pix:', error)

    modalStore.alerta(
      error?.response?.data?.mensagem ||
        'Não foi possível concluir a simulação. Verifique se a API está em execução no ambiente de desenvolvimento.',
      'erro',
      'Erro na simulação'
    )
  } finally {
    confirmandoPagamento.value = false
  }
}

onMounted(async () => {
  const id = pedidoId.value

  if (!id) {
    carregando.value = false

    modalStore.alerta(
      'Não foi possível identificar o pedido. Você será direcionado para a loja.',
      'aviso',
      'Pedido não identificado'
    )

    router.push('/')
    return
  }

  if (authStore.demonstracao) {
    try {
      const pedidoDemo = demonstracaoStore.pedido
      const pagamentoDemo = demonstracaoStore.pagamento

      if (
        !pedidoDemo ||
        !pagamentoDemo ||
        pedidoDemo.id !== id ||
        pagamentoDemo.pedidoId !== id
      ) {
        modalStore.alerta(
          'Os dados temporários desta demonstração não estão mais disponíveis. Faça uma nova compra para continuar.',
          'aviso',
          'Demonstração encerrada'
        )

        router.replace('/catalogo')
        return
      }

      pedido.value = pedidoDemo
      pagamento.value = pagamentoDemo

      if (
        pagamentoDemo.pixCopiaECola &&
        pagamentoDemo.status.toLowerCase() !== 'aprovado' &&
        pagamentoDemo.status.toLowerCase() !== 'cancelado' &&
        pedidoDemo.status.toLowerCase() !== 'cancelado'
      ) {
        qrCodeDataUrl.value = await QRCode.toDataURL(
          pagamentoDemo.pixCopiaECola,
          {
            width: 260,
            margin: 2,
            errorCorrectionLevel: 'M',
          }
        )
      }
    } catch (error) {
      console.error(
        'Erro ao carregar pedido demonstrativo:',
        error
      )

      modalStore.alerta(
        'Não foi possível carregar os dados temporários da demonstração.',
        'erro',
        'Erro ao carregar pedido'
      )
    } finally {
      carregando.value = false
    }

    return
  }

  try {
    const [pedidoResultado, pagamentoResultado] =
      await Promise.all([
        pedidoService.obterPorId(id),
        pagamentoService.obterPorPedidoId(id),
      ])

    pedido.value = pedidoResultado
    pagamento.value = pagamentoResultado

    if (
      pagamentoResultado.pixCopiaECola &&
      pagamentoResultado.status.toLowerCase() !== 'aprovado' &&
      pagamentoResultado.status.toLowerCase() !== 'cancelado' &&
      pedidoResultado.status.toLowerCase() !== 'cancelado'
    ) {
      qrCodeDataUrl.value = await QRCode.toDataURL(
        pagamentoResultado.pixCopiaECola,
        {
          width: 260,
          margin: 2,
          errorCorrectionLevel: 'M',
        }
      )
    }
  } catch (error: any) {
    console.error('Erro ao carregar pedido confirmado:', error)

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
        <div
          v-if="authStore.demonstracao"
          class="mb-6 rounded-2xl border border-amber-200 bg-amber-50 p-5 text-sm leading-6 text-amber-900"
        >
          <p class="font-bold">Compra demonstrativa</p>
          <p class="mt-1">
            Esta compra é fictícia. O pedido e o pagamento existem somente
            durante esta sessão e não foram gravados no banco de dados.
            Nenhuma cobrança ou alteração de estoque foi realizada.
          </p>
        </div>
        <!-- Cabeçalho -->
        <section
          class="rounded-3xl border border-slate-200 bg-white px-6 py-10 text-center shadow-sm sm:px-10"
        >
          <p
            class="mt-6 text-sm font-semibold uppercase tracking-[0.18em] text-[#045322]"
          >
            {{ pagamentoAprovado ? 'Simulação concluída' : pagamentoCancelado ? 'Pedido cancelado' : 'Pix gerado' }}
          </p>

          <h1
            class="mt-2 text-3xl font-bold tracking-tight text-slate-900 sm:text-4xl"
          >
            {{ pagamentoAprovado ? 'Pedido confirmado!' : pagamentoCancelado ? 'Não foi possível concluir o pedido' : 'Aguardando pagamento' }}
          </h1>

          <p
            class="mx-auto mt-4 max-w-2xl text-sm leading-6 text-slate-600"
          >
            {{ pagamentoAprovado
              ? 'A simulação foi concluída e o pedido está marcado como pago.'
              : pagamentoCancelado
                ? 'Este pedido foi cancelado ou o prazo para pagamento expirou. Nenhum pagamento foi aprovado.'
                : 'Seu pedido foi registrado.' }}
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
              :class="pagamentoAprovado ? 'bg-green-100 text-green-800' : pagamentoCancelado ? 'bg-red-100 text-red-800' : 'bg-amber-100 text-amber-800'"
              class="rounded-full px-4 py-2 text-sm font-semibold"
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
                      v-if="item.nomeVariante"
                      class="mt-1 text-sm text-slate-500"
                    >
                      {{ item.nomeVariante }}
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
            <!-- Pix demonstrativo -->
            <div
              v-if="!pagamentoAprovado && !pagamentoCancelado && pagamento.pixCopiaECola"
              class="rounded-2xl border border-amber-200 bg-white p-6 shadow-sm"
            >
              <div class="flex items-center gap-3">
                <div class="flex h-11 w-11 items-center justify-center rounded-xl bg-amber-100">
                  <i class="bi bi-qr-code text-xl text-amber-800"></i>
                </div>
                <div>
                  <h2 class="font-bold text-slate-900">Pix demonstrativo</h2>
                  <p class="text-sm text-slate-500">QR Code para teste da interface</p>
                </div>
              </div>

              <div class="mt-6 flex justify-center">
                <div class="rounded-2xl border border-slate-200 bg-white p-3">
                  <img
                    v-if="qrCodeDataUrl"
                    :src="qrCodeDataUrl"
                    alt="QR Code Pix demonstrativo"
                    class="h-64 w-64"
                  />
                </div>
              </div>

              <p class="mt-4 text-center text-sm text-slate-600">
                Código Pix Copia e Cola
              </p>

              <div class="mt-2 rounded-xl bg-slate-50 p-3">
                <p class="break-all font-mono text-xs leading-5 text-slate-700">
                  {{ pagamento.pixCopiaECola }}
                </p>
              </div>

              <button
                type="button"
                class="mt-3 flex w-full items-center justify-center gap-2 rounded-xl border border-slate-200 px-4 py-3 text-sm font-semibold text-slate-700 transition hover:bg-slate-50"
                @click="copiarPix"
              >
                <i class="bi bi-clipboard"></i>
                Copiar código demonstrativo
              </button>

              <p class="mt-4 rounded-xl bg-amber-50 p-4 text-xs leading-5 text-amber-900">
                Atenção: este QR Code e o código Copia e Cola são fictícios.
                Não representam uma cobrança Pix real e não podem ser pagos
                por aplicativos bancários.
              </p>

              <button
                type="button"
                class="mt-4 flex w-full items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-50"
                :disabled="confirmandoPagamento"
                @click="simularConfirmacao"
              >
                <i v-if="confirmandoPagamento" class="bi bi-arrow-repeat animate-spin"></i>
                <i v-else class="bi bi-check-circle"></i>
                {{ confirmandoPagamento ? 'Confirmando...' : 'Simular pagamento' }}
              </button>
            </div>

            <p
              v-if="mensagemPagamento"
              :class="pagamentoCancelado
                ? 'rounded-xl bg-red-50 p-4 text-sm leading-5 text-red-800'
                : 'rounded-xl bg-green-50 p-4 text-sm leading-5 text-green-800'"
            >
              {{ mensagemPagamento }}
            </p>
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
                {{ pagamentoAprovado ? 'Pagamento aprovado (simulação)' : pagamentoCancelado ? 'Pagamento cancelado' : 'Pagamento pendente' }}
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
                    :class="pagamentoAprovado ? 'text-green-700' : pagamentoCancelado ? 'text-red-700' : 'text-amber-700'" class="mt-1 font-semibold"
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
                    Data de criação do pagamento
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
                      {{ pagamentoAprovado ? 'Total (simulação concluída)' : 'Total do pedido' }}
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
                :class="pagamentoCancelado ? 'mt-6 rounded-xl bg-red-50 p-4' : 'mt-6 rounded-xl bg-green-50 p-4'"
              >
                <div class="flex gap-3">
                  <i
                    :class="pagamentoCancelado ? 'bi bi-exclamation-circle mt-0.5 text-lg text-red-700' : 'bi bi-shield-check mt-0.5 text-lg text-[#045322]'"
                  ></i>

                  <p
                    :class="pagamentoCancelado ? 'text-xs leading-5 text-red-900' : 'text-xs leading-5 text-green-900'"
                  >
                    {{ pagamentoAprovado
                      ? 'A confirmação acima foi realizada em modo de simulação.'
                      : pagamentoCancelado
                        ? 'O pedido está cancelado. Nenhum pagamento foi aprovado.'
                        : 'O pedido está registrado, mas ainda aguarda a confirmação simulada do pagamento.' }}
                  </p>
                </div>
              </div>

              <button
                v-if="pedidoPendente && !authStore.demonstracao"
                type="button"
                class="mt-3 flex w-full items-center justify-center gap-2 rounded-xl border border-red-200 px-5 py-3.5 text-sm font-semibold text-red-700 transition hover:bg-red-50 disabled:cursor-not-allowed disabled:opacity-50"
                :disabled="cancelandoPedido"
                @click="cancelarPedido"
              >
                <i v-if="cancelandoPedido" class="bi bi-arrow-repeat animate-spin"></i>
                <i v-else class="bi bi-x-circle"></i>
                {{ cancelandoPedido ? 'Cancelando...' : 'Cancelar pedido' }}
              </button>

              <button
                v-if="pagamentoCancelado"
                type="button"
                class="mt-3 flex w-full items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3.5 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-50"
                :disabled="restaurandoCarrinho"
                @click="restaurarCarrinho"
              >
                <i v-if="restaurandoCarrinho" class="bi bi-arrow-repeat animate-spin"></i>
                <i v-else class="bi bi-cart-plus"></i>
                {{ restaurandoCarrinho ? 'Restaurando...' : 'Revisar carrinho' }}
              </button>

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
                v-if="!authStore.demonstracao"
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
