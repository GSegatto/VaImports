<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'

import AppHeader from '../components/AppHeader.vue'
import { useAuthStore } from '../stores/authStore'
import { useDemonstracaoStore } from '../stores/demonstracaoStore'
import { useModalStore } from '../stores/modalStore'
import {
  useEnderecoStore,
} from '../stores/enderecoStore'
import type {
  Endereco,
  EnderecoRequest,
} from '../services/enderecoService'

const router = useRouter()
const enderecoStore = useEnderecoStore()
const modalStore = useModalStore()
const authStore = useAuthStore()
const demonstracaoStore = useDemonstracaoStore()

const modoFormulario = ref(false)
const enderecoEditandoId = ref<number | null>(null)

const erroCep = ref('')
const consultandoCep = ref(false)

const enderecoSelecionadoId = ref<number | null>(null)

const formulario = ref<EnderecoRequest>({
  cep: '',
  estado: '',
  cidade: '',
  bairro: '',
  rua: '',
  numero: '',
  complemento: '',
  principal: false,
})

const editando = computed(
  () => enderecoEditandoId.value !== null
)

const enderecosExibidos = computed<Endereco[]>(() =>
  authStore.demonstracao
    ? (demonstracaoStore.endereco ? [demonstracaoStore.endereco] : [])
    : enderecoStore.enderecos
)

const enderecoSelecionado = computed(() =>
  authStore.demonstracao
    ? demonstracaoStore.endereco
    : enderecoStore.enderecos.find(
        endereco => endereco.id === enderecoSelecionadoId.value
      ) ?? null
)

onMounted(async () => {
  if (authStore.demonstracao) {
    if (demonstracaoStore.endereco) {
      enderecoSelecionadoId.value = demonstracaoStore.endereco.id
    } else {
      modoFormulario.value = true
    }
    return
  }

  const enderecoSalvo = localStorage.getItem('vaimports_endereco_checkout')

  if (enderecoSalvo) {
    const id = Number(enderecoSalvo)
    if (!Number.isNaN(id)) enderecoSelecionadoId.value = id
  }

  await enderecoStore.carregarEnderecos()

  if (
    enderecoSelecionadoId.value &&
    !enderecoStore.enderecos.some(
      endereco => endereco.id === enderecoSelecionadoId.value
    )
  ) {
    enderecoSelecionadoId.value = null
    localStorage.removeItem('vaimports_endereco_checkout')
  }

  if (
    enderecoSelecionadoId.value === null &&
    enderecoStore.enderecos.length === 1
  ) {
    selecionarEndereco(enderecoStore.enderecos[0].id)
  }
})

function formatarCep(valor: string): string {
  const apenasNumeros = valor
    .replace(/\D/g, '')
    .slice(0, 8)

  if (apenasNumeros.length <= 5) {
    return apenasNumeros
  }

  return (
    apenasNumeros.slice(0, 5) +
    '-' +
    apenasNumeros.slice(5)
  )
}

async function consultarCep() {
  const cep =
    formulario.value.cep.replace(/\D/g, '')

  erroCep.value = ''

  if (cep.length !== 8) {
    return
  }

  consultandoCep.value = true

  try {
    const resposta = await fetch(
      `https://viacep.com.br/ws/${cep}/json/`
    )

    if (!resposta.ok) {
      throw new Error(
        'Não foi possível consultar o CEP.'
      )
    }

    const dados = await resposta.json()

    if (dados.erro) {
      erroCep.value =
        'CEP não encontrado. Verifique o número informado.'

      formulario.value.estado = ''
      formulario.value.cidade = ''
      formulario.value.bairro = ''
      formulario.value.rua = ''

      return
    }

    formulario.value.estado =
      dados.uf || ''

    formulario.value.cidade =
      dados.localidade || ''

    formulario.value.bairro =
      dados.bairro || ''

    formulario.value.rua =
      dados.logradouro || ''
  } catch (error) {
    console.error(
      'Erro ao consultar CEP:',
      error
    )

    erroCep.value =
      'Não foi possível consultar o CEP. Tente novamente.'
  } finally {
    consultandoCep.value = false
  }
}

function alterarCep(event: Event) {
  const input =
    event.target as HTMLInputElement

  formulario.value.cep =
    formatarCep(input.value)

  const cep =
    formulario.value.cep.replace(/\D/g, '')

  if (cep.length < 8) {
    erroCep.value = ''
  }

  if (cep.length === 8) {
    consultarCep()
  }
}

function selecionarEndereco(enderecoId: number) {
  enderecoSelecionadoId.value = enderecoId

  if (!authStore.demonstracao) {
    localStorage.setItem('vaimports_endereco_checkout', String(enderecoId))
  }

  modalStore.alerta(
    'Endereço selecionado para esta compra.',
    'sucesso',
    'Endereço selecionado'
  )

  window.scrollTo({ top: 0, behavior: 'smooth' })
}

function continuarParaPagamento() {
  if (!enderecoSelecionado.value) {
    return
  }

  router.push('/pagamento')
}

function abrirFormularioNovo() {
  enderecoEditandoId.value = null

  formulario.value = {
    cep: '',
    estado: '',
    cidade: '',
    bairro: '',
    rua: '',
    numero: '',
    complemento: '',
    principal: authStore.demonstracao || enderecoStore.enderecos.length === 0,
  }

  if (!authStore.demonstracao) enderecoStore.limparErro()

  modoFormulario.value = true
}

function editarEndereco(
  enderecoId: number
) {
  const endereco = enderecosExibidos.value.find(
    item => item.id === enderecoId
  )

  if (!endereco) {
    return
  }

  enderecoEditandoId.value =
    endereco.id

  formulario.value = {
    cep: endereco.cep,
    estado: endereco.estado,
    cidade: endereco.cidade,
    bairro: endereco.bairro,
    rua: endereco.rua,
    numero: endereco.numero,
    complemento:
      endereco.complemento ?? '',
    principal: endereco.principal,
  }

  if (!authStore.demonstracao) enderecoStore.limparErro()
  erroCep.value = ''

  modoFormulario.value = true
}

function limparFormulario() {
  formulario.value = {
    cep: '',
    estado: '',
    cidade: '',
    bairro: '',
    rua: '',
    numero: '',
    complemento: '',
    principal: false,
  }

  enderecoEditandoId.value = null
  modoFormulario.value = false
  erroCep.value = ''
}

async function salvarEndereco() {
  erroCep.value = ''

  const cep =
    formulario.value.cep.replace(/\D/g, '')

  if (cep.length !== 8) {
    erroCep.value =
      'Informe um CEP válido com 8 números.'

    return
  }

  if (
    !formulario.value.estado ||
    !formulario.value.cidade ||
    !formulario.value.bairro ||
    !formulario.value.rua
  ) {
    erroCep.value =
      'Consulte um CEP válido antes de salvar o endereço.'

    return
  }

  if (!formulario.value.numero.trim()) {
    erroCep.value =
      'Informe o número do endereço.'

    return
  }

  const dados: EnderecoRequest = {
    ...formulario.value,
    cep: formulario.value.cep,
    estado:
      formulario.value.estado
        .trim()
        .toUpperCase(),
    cidade:
      formulario.value.cidade.trim(),
    bairro:
      formulario.value.bairro.trim(),
    rua:
      formulario.value.rua.trim(),
    numero:
      formulario.value.numero.trim(),
    complemento:
      formulario.value.complemento.trim(),
  }

  let sucessoOperacao = false
  let enderecoIdSalvo: number | null = null

  if (authStore.demonstracao) {
    demonstracaoStore.definirEndereco(dados)
    enderecoIdSalvo = -1
    sucessoOperacao = true

    modalStore.alerta(
      'Endereço adicionado à demonstração. Nenhum dado foi salvo permanentemente.',
      'sucesso',
      'Endereço temporário'
    )
  } else if (editando.value) {
    enderecoIdSalvo = enderecoEditandoId.value
    sucessoOperacao = await enderecoStore.editarEndereco(
      enderecoEditandoId.value!,
      dados
    )

    if (sucessoOperacao) {
      modalStore.alerta(
        'Endereço atualizado com sucesso.',
        'sucesso',
        'Endereço atualizado'
      )
    }
  } else {
    sucessoOperacao = await enderecoStore.adicionarEndereco(dados)

    if (sucessoOperacao) {
      const ultimoEndereco = enderecoStore.enderecos[
        enderecoStore.enderecos.length - 1
      ]
      enderecoIdSalvo = ultimoEndereco?.id ?? null

      modalStore.alerta(
        'Endereço cadastrado com sucesso.',
        'sucesso',
        'Endereço cadastrado'
      )
    }
  }

  if (sucessoOperacao) {
    if (enderecoIdSalvo !== null) {
      selecionarEndereco(
        enderecoIdSalvo
      )
    }

    limparFormulario()

    window.scrollTo({
      top: 0,
      behavior: 'smooth',
    })
  }
}

async function removerEndereco(
  enderecoId: number
) {
  const confirmar = await modalStore.confirmar(
    'Tem certeza que deseja excluir este endereço?',
    'Excluir endereço',
    'Excluir'
  )

  if (!confirmar) return


  if (authStore.demonstracao) {
    demonstracaoStore.limparEndereco()
    enderecoSelecionadoId.value = null
    limparFormulario()
    modalStore.alerta(
      'Endereço temporário removido.',
      'sucesso',
      'Endereço removido'
    )
    return
  }

  const removido = await enderecoStore.removerEndereco(enderecoId)

  if (removido) {
    if (enderecoSelecionadoId.value === enderecoId) {
      enderecoSelecionadoId.value = null

      localStorage.removeItem('vaimports_endereco_checkout')
    }

    modalStore.alerta(
      'Endereço removido com sucesso.',
      'sucesso',
      'Endereço excluído'
    )
  } else {
    modalStore.alerta(
      enderecoStore.erro || 'Não foi possível remover o endereço.',
      'erro',
      'Erro ao excluir endereço'
    )
  }
}
function voltarCarrinho() {
  router.push('/carrinho')
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <AppHeader />

    <main>
      <!-- Cabeçalho -->
      <section
        class="bg-[#045322] text-white"
      >
        <div
          class="mx-auto max-w-6xl px-4 py-10 sm:px-6 lg:px-8"
        >
          <div
            class="flex flex-col gap-5 sm:flex-row sm:items-center sm:justify-between"
          >
            <div>
              <p
                class="mb-2 text-sm font-medium text-white/80"
              >
                Etapa 1 de 3
              </p>

              <h1
                class="text-3xl font-bold tracking-tight sm:text-4xl"
              >
                Endereço de entrega
              </h1>

              <p
                class="mt-2 max-w-2xl text-sm text-white/80 sm:text-base"
              >
                Selecione onde deseja receber seu pedido.
              </p>
            </div>

            <button
              type="button"
              class="inline-flex items-center justify-center gap-2 rounded-xl border border-white/30 bg-white/10 px-5 py-3 text-sm font-semibold text-white transition hover:bg-white/20"
              @click="voltarCarrinho"
            >
              <i class="bi bi-arrow-left"></i>
              Voltar ao carrinho
            </button>
          </div>
        </div>
      </section>

      <div
        class="mx-auto max-w-6xl px-4 py-8 sm:px-6 lg:px-8"
      >
        <!-- Mensagem de erro -->
        <div
          v-if="!authStore.demonstracao && enderecoStore.erro"
          class="mb-6 flex items-start gap-3 rounded-xl border border-red-200 bg-red-50 px-4 py-4 text-sm text-red-700"
        >
          <i
            class="bi bi-exclamation-circle-fill mt-0.5"
          ></i>

          <span>
            {{ enderecoStore.erro }}
          </span>
        </div>

        <!-- Formulário -->
        <section
          v-if="modoFormulario"
          class="mb-8 overflow-hidden rounded-2xl border border-gray-200 bg-white shadow-sm"
        >
          <div
            class="border-b border-gray-100 px-5 py-5 sm:px-6"
          >
            <div
              class="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between"
            >
              <div>
                <h2
                  class="text-xl font-bold text-gray-900"
                >
                  {{
                    editando
                      ? 'Editar endereço'
                      : 'Novo endereço'
                  }}
                </h2>

                <p
                  class="mt-1 text-sm text-gray-500"
                >
                  Digite o CEP para preencher
                  automaticamente os dados disponíveis.
                </p>
              </div>

              <button
                type="button"
                class="inline-flex items-center gap-2 text-sm font-semibold text-gray-600 transition hover:text-gray-900"
                @click="limparFormulario"
              >
                <i class="bi bi-x-lg"></i>
                Cancelar
              </button>
            </div>
          </div>

          <form
            class="p-5 sm:p-6"
            @submit.prevent="salvarEndereco"
          >
            <div
              class="grid grid-cols-1 gap-5 md:grid-cols-2"
            >
              <!-- CEP -->
              <div>
                <label
                  for="cep"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  CEP
                </label>

                <div class="relative">
                  <input
                    id="cep"
                    type="text"
                    inputmode="numeric"
                    autocomplete="postal-code"
                    maxlength="9"
                    :value="formulario.cep"
                    placeholder="00000-000"
                    class="w-full rounded-xl border border-gray-300 bg-white px-4 py-3 pr-11 text-sm text-gray-900 outline-none transition placeholder:text-gray-400 focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                    @input="alterarCep"
                  />

                  <div
                    v-if="consultandoCep"
                    class="absolute right-4 top-1/2 -translate-y-1/2"
                  >
                    <i
                      class="bi bi-arrow-repeat animate-spin text-[#045322]"
                    ></i>
                  </div>

                  <i
                    v-else
                    class="bi bi-search absolute right-4 top-1/2 -translate-y-1/2 text-gray-400"
                  ></i>
                </div>

                <p
                  v-if="consultandoCep"
                  class="mt-2 text-xs text-gray-500"
                >
                  Consultando CEP...
                </p>

                <p
                  v-if="erroCep"
                  class="mt-2 text-xs text-red-600"
                >
                  {{ erroCep }}
                </p>

                <p
                  v-else
                  class="mt-2 text-xs text-gray-500"
                >
                  Os campos disponíveis serão preenchidos
                  automaticamente.
                </p>
              </div>

              <!-- Estado -->
              <div>
                <label
                  for="estado"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  Estado
                </label>

                <input
                  id="estado"
                  v-model="formulario.estado"
                  type="text"
                  maxlength="2"
                  autocomplete="address-level1"
                  placeholder="SP"
                  class="w-full rounded-xl border border-gray-300 bg-gray-50 px-4 py-3 text-sm uppercase text-gray-900 outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>

              <!-- Cidade -->
              <div>
                <label
                  for="cidade"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  Cidade
                </label>

                <input
                  id="cidade"
                  v-model="formulario.cidade"
                  type="text"
                  maxlength="100"
                  autocomplete="address-level2"
                  placeholder="São Paulo"
                  class="w-full rounded-xl border border-gray-300 bg-gray-50 px-4 py-3 text-sm text-gray-900 outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>

              <!-- Bairro -->
              <div>
                <label
                  for="bairro"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  Bairro
                </label>

                <input
                  id="bairro"
                  v-model="formulario.bairro"
                  type="text"
                  maxlength="100"
                  autocomplete="address-level3"
                  placeholder="Bela Vista"
                  class="w-full rounded-xl border border-gray-300 bg-gray-50 px-4 py-3 text-sm text-gray-900 outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>

              <!-- Rua -->
              <div class="md:col-span-2">
                <label
                  for="rua"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  Rua
                </label>

                <input
                  id="rua"
                  v-model="formulario.rua"
                  type="text"
                  maxlength="150"
                  autocomplete="street-address"
                  placeholder="Avenida Paulista"
                  class="w-full rounded-xl border border-gray-300 bg-gray-50 px-4 py-3 text-sm text-gray-900 outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>

              <!-- Número -->
              <div>
                <label
                  for="numero"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  Número
                </label>

                <input
                  id="numero"
                  v-model="formulario.numero"
                  type="text"
                  maxlength="20"
                  autocomplete="address-line2"
                  placeholder="123"
                  class="w-full rounded-xl border border-gray-300 bg-white px-4 py-3 text-sm text-gray-900 outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>

              <!-- Complemento -->
              <div>
                <label
                  for="complemento"
                  class="mb-2 block text-sm font-semibold text-gray-700"
                >
                  Complemento
                  <span
                    class="font-normal text-gray-400"
                  >
                    (opcional)
                  </span>
                </label>

                <input
                  id="complemento"
                  v-model="formulario.complemento"
                  type="text"
                  maxlength="100"
                  autocomplete="address-line2"
                  placeholder="Apartamento, bloco..."
                  class="w-full rounded-xl border border-gray-300 bg-white px-4 py-3 text-sm text-gray-900 outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
                />
              </div>

              <!-- Principal -->
              <div class="md:col-span-2">
                <label
                  class="flex cursor-pointer items-center gap-3 rounded-xl border border-gray-200 bg-gray-50 px-4 py-4 transition hover:border-gray-300"
                >
                  <input
                    v-model="formulario.principal"
                    type="checkbox"
                    class="h-4 w-4 rounded border-gray-300 text-[#045322] focus:ring-[#045322]"
                  />

                  <span>
                    <span
                      class="block text-sm font-semibold text-gray-800"
                    >
                      Usar como endereço principal
                    </span>

                    <span
                      class="mt-0.5 block text-xs text-gray-500"
                    >
                      Esse endereço poderá ser utilizado
                      como padrão durante a compra.
                    </span>
                  </span>
                </label>
              </div>
            </div>

            <!-- Ações -->
            <div
              class="mt-6 flex flex-col-reverse gap-3 border-t border-gray-100 pt-6 sm:flex-row sm:justify-end"
            >
              <button
                type="button"
                class="rounded-xl border border-gray-300 px-5 py-3 text-sm font-semibold text-gray-700 transition hover:bg-gray-50"
                :disabled="enderecoStore.carregando"
                @click="limparFormulario"
              >
                Cancelar
              </button>

              <button
                type="submit"
                class="inline-flex items-center justify-center gap-2 rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-60"
                :disabled="
                  enderecoStore.carregando ||
                  consultandoCep
                "
              >
                <i
                  v-if="enderecoStore.carregando"
                  class="bi bi-arrow-repeat animate-spin"
                ></i>

                <i
                  v-else
                  class="bi bi-check-lg"
                ></i>

                {{
                  enderecoStore.carregando
                    ? 'Salvando...'
                    : editando
                      ? 'Salvar alterações'
                      : 'Cadastrar endereço'
                }}
              </button>
            </div>
          </form>
        </section>

        <!-- Cabeçalho da lista -->
        <section
          v-if="!modoFormulario"
          class="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between"
        >
          <div>
            <h2
              class="text-2xl font-bold text-gray-900"
            >
              Escolha o endereço de entrega
            </h2>

            <p
              class="mt-1 text-sm text-gray-500"
            >
              Selecione onde deseja receber este pedido.
            </p>
          </div>

          <button
            type="button"
            class="inline-flex items-center justify-center gap-2 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white shadow-sm transition hover:bg-[#03421b]"
            @click="abrirFormularioNovo"
          >
            <i class="bi bi-plus-lg"></i>
            Adicionar endereço
          </button>
        </section>

        <!-- Aviso do modo demonstracao -->
        <div
          v-if="authStore.demonstracao && !modoFormulario"
          class="mb-6 rounded-xl border border-amber-200 bg-amber-50 p-4 text-sm text-amber-900"
        >
          <div class="flex items-start gap-3">
            <i class="bi bi-info-circle-fill mt-0.5 text-lg"></i>
            <p>
              Este e um endereco ficticio da demonstracao.
              Os dados nao serao salvos permanentemente.
            </p>
          </div>
        </div>

        <!-- Carregando -->
        <div
          v-if="
            !authStore.demonstracao && enderecoStore.carregando &&
            !modoFormulario
          "
          class="flex min-h-48 items-center justify-center rounded-2xl border border-gray-200 bg-white"
        >
          <div
            class="flex items-center gap-3 text-sm text-gray-500"
          >
            <i
              class="bi bi-arrow-repeat animate-spin text-lg text-[#045322]"
            ></i>

            Carregando endereços...
          </div>
        </div>

        <!-- Lista -->
        <section
          v-else-if="
            enderecosExibidos.length > 0 &&
            !modoFormulario
          "
          class="grid grid-cols-1 gap-5 lg:grid-cols-2"
        >
          <article
            v-for="endereco in enderecosExibidos"
            :key="endereco.id"
            class="relative overflow-hidden rounded-2xl border bg-white p-5 shadow-sm transition"
            :class="
              enderecoSelecionadoId === endereco.id
                ? 'border-[#045322] ring-2 ring-[#045322]/10'
                : endereco.principal
                  ? 'border-[#045322]/40'
                  : 'border-gray-200'
            "
          >
            <!-- Endereço selecionado -->
            <div
              v-if="
                enderecoSelecionadoId === endereco.id
              "
              class="mb-4 inline-flex items-center gap-2 rounded-full bg-[#045322] px-3 py-1.5 text-xs font-bold text-white"
            >
              <i class="bi bi-check-circle-fill"></i>
              Selecionado para esta compra
            </div>

            <!-- Principal -->
            <div
              v-else-if="endereco.principal"
              class="mb-4 inline-flex items-center gap-2 rounded-full bg-[#045322]/10 px-3 py-1.5 text-xs font-bold text-[#045322]"
            >
              <i class="bi bi-star-fill"></i>
              Endereço principal
            </div>

            <div
              class="flex items-start justify-between gap-4"
            >
              <div class="flex-1">
                <h3
                  class="text-base font-bold text-gray-900"
                >
                  {{ endereco.rua }},
                  {{ endereco.numero }}
                </h3>

                <p
                  class="mt-2 text-sm leading-6 text-gray-600"
                >
                  {{ endereco.bairro }}
                  <br />
                  {{ endereco.cidade }} -
                  {{ endereco.estado }}
                  <br />
                  CEP: {{ endereco.cep }}
                </p>

                <p
                  v-if="endereco.complemento"
                  class="mt-2 text-sm text-gray-500"
                >
                  {{ endereco.complemento }}
                </p>
              </div>

              <i
                class="bi bi-geo-alt text-xl text-[#045322]"
              ></i>
            </div>

            <div
              class="mt-5 flex flex-wrap gap-2 border-t border-gray-100 pt-4"
            >
              <!-- Selecionar -->
              <button
                type="button"
                class="inline-flex items-center gap-2 rounded-lg px-4 py-2 text-xs font-semibold transition"
                :class="
                  enderecoSelecionadoId === endereco.id
                    ? 'bg-[#045322] text-white'
                    : 'border border-[#045322]/30 text-[#045322] hover:bg-[#045322]/5'
                "
                @click="
                  selecionarEndereco(endereco.id)
                "
              >
                <i
                  :class="
                    enderecoSelecionadoId === endereco.id
                      ? 'bi bi-check-circle-fill'
                      : 'bi bi-geo-alt'
                  "
                ></i>

                {{
                  enderecoSelecionadoId === endereco.id
                    ? 'Selecionado'
                    : 'Selecionar'
                }}
              </button>

              <!-- Editar -->
              <button
                type="button"
                class="inline-flex items-center gap-2 rounded-lg border border-gray-200 px-3 py-2 text-xs font-semibold text-gray-700 transition hover:bg-gray-50"
                @click="editarEndereco(endereco.id)"
              >
                <i class="bi bi-pencil"></i>
                Editar
              </button>

              <!-- Excluir -->
              <button
                type="button"
                class="inline-flex items-center gap-2 rounded-lg border border-red-200 px-3 py-2 text-xs font-semibold text-red-600 transition hover:bg-red-50"
                @click="removerEndereco(endereco.id)"
              >
                <i class="bi bi-trash3"></i>
                Excluir
              </button>
            </div>
          </article>
        </section>

        <!-- Vazio -->
        <section
          v-else-if="
            enderecosExibidos.length === 0 &&
            !modoFormulario &&
            (authStore.demonstracao || !enderecoStore.carregando)
          "
          class="rounded-2xl border border-dashed border-gray-300 bg-white px-6 py-14 text-center"
        >
          <div
            class="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-[#045322]/10"
          >
            <i
              class="bi bi-geo-alt text-2xl text-[#045322]"
            ></i>
          </div>

          <h2
            class="mt-5 text-xl font-bold text-gray-900"
          >
            Você ainda não possui endereços
          </h2>

          <p
            class="mx-auto mt-2 max-w-md text-sm leading-6 text-gray-500"
          >
            Cadastre seu endereço para continuar sua
            compra.
          </p>

          <button
            type="button"
            class="mt-6 inline-flex items-center gap-2 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
            @click="abrirFormularioNovo"
          >
            <i class="bi bi-plus-lg"></i>
            Cadastrar primeiro endereço
          </button>
        </section>

        <!-- Continuar -->
        <div
          v-if="
            !modoFormulario &&
            enderecosExibidos.length > 0
          "
          class="mt-8 flex flex-col gap-4 rounded-2xl border border-gray-200 bg-white p-5 shadow-sm sm:flex-row sm:items-center sm:justify-between sm:p-6"
        >
          <div>
            <p
              class="text-sm font-semibold text-gray-900"
            >
              {{
                enderecoSelecionado
                  ? 'Endereço de entrega selecionado'
                  : 'Selecione um endereço para continuar'
              }}
            </p>

            <p
              v-if="enderecoSelecionado"
              class="mt-1 text-sm text-gray-500"
            >
              {{ enderecoSelecionado.rua }},
              {{ enderecoSelecionado.numero }}
              -
              {{ enderecoSelecionado.cidade }}/{{ enderecoSelecionado.estado }}
            </p>

            <p
              v-else
              class="mt-1 text-sm text-gray-500"
            >
              Escolha um dos endereços acima.
            </p>
          </div>

          <button
            type="button"
            class="inline-flex items-center justify-center gap-2 rounded-xl bg-[#045322] px-6 py-3.5 text-sm font-semibold text-white transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-50"
            :disabled="!enderecoSelecionado"
            @click="continuarParaPagamento"
          >
            Continuar para pagamento
            <i class="bi bi-arrow-right"></i>
          </button>
        </div>
      </div>
    </main>
  </div>
</template>
