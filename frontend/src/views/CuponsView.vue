<script setup lang="ts">
import {
  computed,
  onMounted,
  ref,
} from 'vue'
import { useRouter } from 'vue-router'
import AppHeader from '../components/AppHeader.vue'
import { useModalStore } from '../stores/modalStore'
import {
  useCupomStore,
} from '../stores/cupomStore'
import type {
  CriarCupomRequest,
} from '../services/cupomService'

const router = useRouter()
const cupomStore = useCupomStore()
const modalStore = useModalStore()

const modoFormulario = ref(false)
const editandoId = ref<number | null>(null)
const erroFormulario = ref('')

const formulario = ref({
  codigo: '',
  tipoDesconto:
    'Percentual' as
      | 'Percentual'
      | 'ValorFixo',
  valorDesconto: '',
  valorMinimoPedido: '',
  limiteUtilizacoes: '',
  dataInicio: '',
  dataValidade: '',
})

const editando = computed(
  () => editandoId.value !== null
)

function formatarMoeda(
  valor: number | null
) {
  if (valor === null) {
    return 'â€”'
  }

  return valor.toLocaleString(
    'pt-BR',
    {
      style: 'currency',
      currency: 'BRL',
    }
  )
}

function formatarData(
  data: string
) {
  if (!data) {
    return 'â€”'
  }

  return new Date(data).toLocaleDateString(
    'pt-BR'
  )
}

function formatarDesconto(
  tipo: string,
  valor: number
) {
  if (tipo === 'Percentual') {
    return `${valor}%`
  }

  return formatarMoeda(valor)
}

function formatarDataParaInput(
  data: string
) {
  if (!data) {
    return ''
  }

  const dataObj = new Date(data)

  const ano =
    dataObj.getFullYear()

  const mes = String(
    dataObj.getMonth() + 1
  ).padStart(2, '0')

  const dia = String(
    dataObj.getDate()
  ).padStart(2, '0')

  return `${ano}-${mes}-${dia}`
}

function abrirNovoCupom() {
  editandoId.value = null

  formulario.value = {
    codigo: '',
    tipoDesconto: 'Percentual',
    valorDesconto: '',
    valorMinimoPedido: '',
    limiteUtilizacoes: '',
    dataInicio: '',
    dataValidade: '',
  }

  erroFormulario.value = ''
  modoFormulario.value = true
}

function editarCupom(
  cupom: any
) {
  editandoId.value = cupom.id

  formulario.value = {
    codigo: cupom.codigo,
    tipoDesconto:
      cupom.tipoDesconto,
    valorDesconto:
      String(cupom.valorDesconto),
    valorMinimoPedido:
      cupom.valorMinimoPedido !== null
        ? String(
            cupom.valorMinimoPedido
          )
        : '',
    limiteUtilizacoes:
      cupom.limiteUtilizacoes !== null
        ? String(
            cupom.limiteUtilizacoes
          )
        : '',
    dataInicio:
      formatarDataParaInput(
        cupom.dataInicio
      ),
    dataValidade:
      formatarDataParaInput(
        cupom.dataValidade
      ),
  }

  erroFormulario.value = ''
  modoFormulario.value = true

  window.scrollTo({
    top: 0,
    behavior: 'smooth',
  })
}

function fecharFormulario() {
  modoFormulario.value = false
  editandoId.value = null
  erroFormulario.value = ''
}

function montarDados(): CriarCupomRequest {
  return {
    codigo:
      formulario.value.codigo
        .trim()
        .toUpperCase(),

    tipoDesconto:
      formulario.value.tipoDesconto,

    valorDesconto:
      Number(
        formulario.value.valorDesconto
      ),

    valorMinimoPedido:
      formulario.value.valorMinimoPedido
        ? Number(
            formulario.value
              .valorMinimoPedido
          )
        : null,

    limiteUtilizacoes:
      formulario.value
        .limiteUtilizacoes
        ? Number(
            formulario.value
              .limiteUtilizacoes
          )
        : null,

    dataInicio:
      formulario.value.dataInicio,

    dataValidade:
      formulario.value.dataValidade,
  }
}

function validarFormulario() {
  if (
    !formulario.value.codigo.trim()
  ) {
    return 'Informe o código do cupom.'
  }

  if (
    !formulario.value.valorDesconto ||
    Number(
      formulario.value.valorDesconto
    ) <= 0
  ) {
    return 'Informe um valor de desconto maior que zero.'
  }

  if (
    formulario.value.tipoDesconto ===
      'Percentual' &&
    Number(
      formulario.value.valorDesconto
    ) > 100
  ) {
    return 'O desconto percentual não pode ultrapassar 100%.'
  }

  if (
    formulario.value.valorMinimoPedido &&
    Number(
      formulario.value
        .valorMinimoPedido
    ) < 0
  ) {
    return 'O pedido mÃ­nimo não pode ser negativo.'
  }

  if (
    formulario.value.limiteUtilizacoes &&
    Number(
      formulario.value
        .limiteUtilizacoes
    ) <= 0
  ) {
    return 'O limite de utilizações deve ser maior que zero.'
  }

  if (
    !formulario.value.dataInicio
  ) {
    return 'Informe a data de inÃ­cio.'
  }

  if (
    !formulario.value.dataValidade
  ) {
    return 'Informe a data de validade.'
  }

  if (
    formulario.value.dataInicio >
    formulario.value.dataValidade
  ) {
    return 'A data de inÃ­cio não pode ser posterior Ã  validade.'
  }

  return null
}

async function salvarCupom() {
  erroFormulario.value = ''

  const erro = validarFormulario()

  if (erro) {
    erroFormulario.value = erro
    return
  }

  try {
    const dados = montarDados()
    const criando = editandoId.value === null

    if (criando) {
      await cupomStore.criarCupom(dados)
    } else {
      await cupomStore.atualizarCupom(
        editandoId.value!,
        dados
      )
    }

    await cupomStore.carregarCupons()

    fecharFormulario()

    modalStore.alerta(
      criando
        ? 'Cupom criado com sucesso.'
        : 'Cupom atualizado com sucesso.',
      'sucesso',
      criando ? 'Cupom criado' : 'Cupom atualizado'
    )
  } catch (error) {
    console.error('Erro ao salvar cupom:', error)

    modalStore.alerta(
      cupomStore.erro || 'N\u00e3o foi poss\u00edvel salvar o cupom.',
      'erro',
      'Erro ao salvar cupom'
    )
  }
}
async function alternarStatus(
  cupom: any
) {
  const novoStatus = !cupom.ativo

  try {
    await cupomStore.alterarStatus(
      cupom.id,
      novoStatus
    )

    modalStore.alerta(
      novoStatus
        ? 'Cupom ativado com sucesso.'
        : 'Cupom desativado com sucesso.',
      'sucesso',
      'Status atualizado'
    )
  } catch (error) {
    console.error('Erro ao alterar status:', error)

    modalStore.alerta(
      cupomStore.erro || 'N\u00e3o foi poss\u00edvel alterar o status do cupom.',
      'erro',
      'Erro ao atualizar status'
    )
  }
}
function voltar() {
  router.push('/')
}

onMounted(async () => {
  await cupomStore.carregarCupons()

  if (cupomStore.erro) {
    modalStore.alerta(
      cupomStore.erro,
      'erro',
      'Erro ao carregar cupons'
    )
  }
})
</script>

<template>
  <div
    class="min-h-screen bg-slate-50 text-slate-900"
  >
    <AppHeader />

    <main
      class="mx-auto max-w-7xl px-6 py-10 lg:px-8"
    >
      <!-- Cabeçalho -->
      <section
        class="mb-8 flex flex-col gap-5 sm:flex-row sm:items-end sm:justify-between"
      >
        <div>
          <span
            class="text-xs font-semibold uppercase tracking-wider text-[#045322]"
          >
            Administração
          </span>

          <h1
            class="mt-2 text-[30px] font-bold leading-tight tracking-tight"
          >
            Cupons
          </h1>

          <p
            class="mt-2 max-w-2xl text-sm leading-relaxed text-slate-500"
          >
            Crie e gerencie cupons de desconto
            utilizados pelos clientes da VaImports.
          </p>
        </div>

        <div class="flex gap-3">
          <button
            type="button"
            class="rounded-xl border border-slate-200 bg-white px-5 py-3 text-sm font-semibold text-slate-700 transition hover:border-slate-300 hover:bg-slate-100"
            @click="voltar"
          >
            <i class="bi bi-arrow-left mr-2"></i>
            Voltar
          </button>

          <button
            v-if="!modoFormulario"
            type="button"
            class="rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white shadow-sm transition hover:bg-[#03421b]"
            @click="abrirNovoCupom"
          >
            <i class="bi bi-plus-lg mr-2"></i>
            Novo cupom
          </button>
        </div>
      </section>

      <!-- Formulário -->
      <section
        v-if="modoFormulario"
        class="mb-8 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8"
      >
        <div
          class="flex flex-col gap-2 border-b border-slate-100 pb-5 sm:flex-row sm:items-center sm:justify-between"
        >
          <div>
            <p
              class="text-xs font-semibold uppercase tracking-[0.15em] text-[#045322]"
            >
              {{ editando ? 'Editar' : 'Novo' }}
            </p>

            <h2
              class="mt-1 text-lg font-semibold"
            >
              {{
                editando
                  ? 'Editar cupom'
                  : 'Criar cupom'
              }}
            </h2>
          </div>

          <button
            type="button"
            class="text-sm font-semibold text-slate-500 transition hover:text-slate-900"
            @click="fecharFormulario"
          >
            <i class="bi bi-x-lg mr-1"></i>
            Fechar
          </button>
        </div>

        <!-- Erro -->
        <div
          v-if="erroFormulario"
          class="mt-5 rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm font-medium text-red-700"
        >
          <i
            class="bi bi-exclamation-circle mr-2"
          ></i>
          {{ erroFormulario }}
        </div>

        <form
          class="mt-6 grid gap-5 md:grid-cols-2"
          @submit.prevent="salvarCupom"
        >
          <!-- Código -->
          <div class="md:col-span-2">
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Código do cupom
            </label>

            <input
              v-model="formulario.codigo"
              type="text"
              maxlength="50"
              placeholder="Ex.: BEMVINDO10"
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm uppercase outline-none transition placeholder:normal-case placeholder:text-slate-400 focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            />

            <p
              class="mt-1.5 text-xs text-slate-400"
            >
              O código será salvo em letras
              maiúsculas.
            </p>
          </div>

          <!-- Tipo -->
          <div>
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Tipo de desconto
            </label>

            <select
              v-model="
                formulario.tipoDesconto
              "
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            >
              <option value="Percentual">
                Percentual (%)
              </option>

              <option value="ValorFixo">
                Valor fixo (R$)
              </option>
            </select>
          </div>

          <!-- Valor -->
          <div>
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Valor do desconto
            </label>

            <div class="relative">
              <span
                class="absolute left-4 top-1/2 -translate-y-1/2 text-sm font-semibold text-slate-400"
              >
                {{
                  formulario.tipoDesconto ===
                  'Percentual'
                    ? '%'
                    : 'R$'
                }}
              </span>

              <input
                v-model="
                  formulario.valorDesconto
                "
                type="number"
                min="0.01"
                :max="
                  formulario.tipoDesconto ===
                  'Percentual'
                    ? 100
                    : 100000
                "
                step="0.01"
                placeholder="0,00"
                class="w-full rounded-xl border border-slate-200 bg-white py-3 pl-11 pr-4 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
              />
            </div>
          </div>

          <!-- Pedido mÃ­nimo -->
          <div>
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Pedido mÃ­nimo
              <span
                class="font-normal text-slate-400"
              >
                (opcional)
              </span>
            </label>

            <div class="relative">
              <span
                class="absolute left-4 top-1/2 -translate-y-1/2 text-sm font-semibold text-slate-400"
              >
                R$
              </span>

              <input
                v-model="
                  formulario.valorMinimoPedido
                "
                type="number"
                min="0"
                step="0.01"
                placeholder="0,00"
                class="w-full rounded-xl border border-slate-200 bg-white py-3 pl-11 pr-4 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
              />
            </div>
          </div>

          <!-- Limite -->
          <div>
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Limite de utilizações
              <span
                class="font-normal text-slate-400"
              >
                (opcional)
              </span>
            </label>

            <input
              v-model="
                formulario.limiteUtilizacoes
              "
              type="number"
              min="1"
              step="1"
              placeholder="Ilimitado"
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            />

            <p
              class="mt-1.5 text-xs text-slate-400"
            >
              Deixe vazio para permitir utilizações
              ilimitadas.
            </p>
          </div>

          <!-- Data inÃ­cio -->
          <div>
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Data de inÃ­cio
            </label>

            <input
              v-model="
                formulario.dataInicio
              "
              type="date"
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            />
          </div>

          <!-- Data validade -->
          <div>
            <label
              class="mb-2 block text-sm font-semibold text-slate-700"
            >
              Data de validade
            </label>

            <input
              v-model="
                formulario.dataValidade
              "
              type="date"
              class="w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none transition focus:border-[#045322] focus:ring-2 focus:ring-[#045322]/10"
            />
          </div>

          <!-- Botões -->
          <div
            class="flex flex-col-reverse gap-3 border-t border-slate-100 pt-5 sm:col-span-2 sm:flex-row sm:justify-end"
          >
            <button
              type="button"
              class="rounded-xl border border-slate-200 bg-white px-5 py-3 text-sm font-semibold text-slate-700 transition hover:bg-slate-100"
              :disabled="cupomStore.salvando"
              @click="fecharFormulario"
            >
              Cancelar
            </button>

            <button
              type="submit"
              class="rounded-xl bg-[#045322] px-6 py-3 text-sm font-semibold text-white shadow-sm transition hover:bg-[#03421b] disabled:cursor-not-allowed disabled:opacity-60"
              :disabled="cupomStore.salvando"
            >
              <i
                v-if="cupomStore.salvando"
                class="bi bi-arrow-repeat mr-2 animate-spin"
              ></i>

              <i
                v-else
                class="bi bi-check-lg mr-2"
              ></i>

              {{
                cupomStore.salvando
                  ? 'Salvando...'
                  : editando
                    ? 'Salvar alterações'
                    : 'Criar cupom'
              }}
            </button>
          </div>
        </form>
      </section>

      <!-- Loading -->
      <div
        v-if="cupomStore.carregando"
        class="rounded-2xl border border-slate-200 bg-white px-6 py-16 text-center shadow-sm"
      >
        <i
          class="bi bi-arrow-repeat animate-spin text-3xl text-[#045322]"
        ></i>

        <p
          class="mt-4 text-sm text-slate-500"
        >
          Carregando cupons...
        </p>
      </div>

      <!-- Lista vazia -->
      <div
        v-else-if="cupomStore.cupons.length === 0"
        class="rounded-2xl border border-slate-200 bg-white px-6 py-16 text-center shadow-sm"
      >
        <div
          class="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-slate-100"
        >
          <i
            class="bi bi-ticket-perforated text-2xl text-slate-400"
          ></i>
        </div>

        <h2
          class="mt-5 text-lg font-semibold"
        >
          Nenhum cupom cadastrado
        </h2>

        <p
          class="mx-auto mt-2 max-w-md text-sm leading-relaxed text-slate-500"
        >
          Crie seu primeiro cupom de desconto
          para disponibilizar uma promoção aos
          clientes.
        </p>

        <button
          type="button"
          class="mt-6 rounded-xl bg-[#045322] px-5 py-3 text-sm font-semibold text-white transition hover:bg-[#03421b]"
          @click="abrirNovoCupom"
        >
          <i class="bi bi-plus-lg mr-2"></i>
          Criar primeiro cupom
        </button>
      </div>

      <!-- Lista -->
      <section
        v-else
        class="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm"
      >
        <div
          class="border-b border-slate-100 px-6 py-5"
        >
          <div
            class="flex flex-col gap-1 sm:flex-row sm:items-center sm:justify-between"
          >
            <div>
              <h2
                class="text-lg font-semibold"
              >
                Cupons cadastrados
              </h2>

              <p
                class="text-sm text-slate-500"
              >
                {{
                  cupomStore.cupons.length
                }}
                {{
                  cupomStore.cupons.length ===
                  1
                    ? 'cupom'
                    : 'cupons'
                }}
                no total.
              </p>
            </div>

            <span
              class="text-sm font-medium text-slate-500"
            >
              {{
                cupomStore.cuponsAtivos.length
              }}
              ativos
            </span>
          </div>
        </div>

        <!-- Desktop -->
        <div
          class="hidden overflow-x-auto lg:block"
        >
          <table
            class="w-full min-w-[950px] text-left"
          >
            <thead
              class="border-b border-slate-100 bg-slate-50"
            >
              <tr>
                <th
                  class="px-6 py-4 text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  Cupom
                </th>

                <th
                  class="px-6 py-4 text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  Desconto
                </th>

                <th
                  class="px-6 py-4 text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  Pedido mÃ­nimo
                </th>

                <th
                  class="px-6 py-4 text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  UtilizaÃ§Ãµes
                </th>

                <th
                  class="px-6 py-4 text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  Validade
                </th>

                <th
                  class="px-6 py-4 text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  Status
                </th>

                <th
                  class="px-6 py-4 text-right text-xs font-semibold uppercase tracking-wider text-slate-500"
                >
                  Ações
                </th>
              </tr>
            </thead>

            <tbody
              class="divide-y divide-slate-100"
            >
              <tr
                v-for="cupom in cupomStore.cupons"
                :key="cupom.id"
                class="transition hover:bg-slate-50/70"
              >
                <td
                  class="px-6 py-5"
                >
                  <div
                    class="font-bold text-slate-900"
                  >
                    {{ cupom.codigo }}
                  </div>

                  <div
                    class="mt-1 text-xs text-slate-400"
                  >
                    InÃ­cio:
                    {{
                      formatarData(
                        cupom.dataInicio
                      )
                    }}
                  </div>
                </td>

                <td
                  class="px-6 py-5"
                >
                  <span
                    class="font-semibold text-[#045322]"
                  >
                    {{
                      formatarDesconto(
                        cupom.tipoDesconto,
                        cupom.valorDesconto
                      )
                    }}
                  </span>

                  <div
                    class="mt-1 text-xs text-slate-400"
                  >
                    {{
                      cupom.tipoDesconto ===
                      'Percentual'
                        ? 'Percentual'
                        : 'Valor fixo'
                    }}
                  </div>
                </td>

                <td
                  class="px-6 py-5 text-sm text-slate-600"
                >
                  {{
                    formatarMoeda(
                      cupom.valorMinimoPedido
                    )
                  }}
                </td>

                <td
                  class="px-6 py-5 text-sm text-slate-600"
                >
                  {{
                    cupom.utilizacoes
                  }}

                  <span
                    v-if="
                      cupom.limiteUtilizacoes !==
                      null
                    "
                    class="text-slate-400"
                  >
                    /
                    {{
                      cupom.limiteUtilizacoes
                    }}
                  </span>

                  <span
                    v-else
                    class="text-slate-400"
                  >
                    / ilimitado
                  </span>
                </td>

                <td
                  class="px-6 py-5 text-sm text-slate-600"
                >
                  {{
                    formatarData(
                      cupom.dataValidade
                    )
                  }}
                </td>

                <td
                  class="px-6 py-5"
                >
                  <span
                    class="inline-flex items-center rounded-full px-3 py-1 text-xs font-semibold"
                    :class="
                      cupom.ativo
                        ? 'bg-emerald-100 text-emerald-700'
                        : 'bg-slate-100 text-slate-500'
                    "
                  >
                    {{
                      cupom.ativo
                        ? 'Ativo'
                        : 'Inativo'
                    }}
                  </span>
                </td>

                <td
                  class="px-6 py-5"
                >
                  <div
                    class="flex justify-end gap-2"
                  >
                    <button
                      type="button"
                      class="flex h-9 w-9 items-center justify-center rounded-lg border border-slate-200 text-slate-600 transition hover:border-[#045322]/30 hover:text-[#045322]"
                      title="Editar"
                      @click="
                        editarCupom(cupom)
                      "
                    >
                      <i
                        class="bi bi-pencil"
                      ></i>
                    </button>

                    <button
                      type="button"
                      class="flex h-9 w-9 items-center justify-center rounded-lg border border-slate-200 text-slate-600 transition hover:border-[#045322]/30 hover:text-[#045322]"
                      :title="
                        cupom.ativo
                          ? 'Desativar'
                          : 'Ativar'
                      "
                      @click="
                        alternarStatus(
                          cupom
                        )
                      "
                    >
                      <i
                        :class="
                          cupom.ativo
                            ? 'bi bi-toggle-on'
                            : 'bi bi-toggle-off'
                        "
                      ></i>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>

        <!-- Mobile -->
        <div
          class="divide-y divide-slate-100 lg:hidden"
        >
          <article
            v-for="cupom in cupomStore.cupons"
            :key="cupom.id"
            class="p-5"
          >
            <div
              class="flex items-start justify-between gap-4"
            >
              <div>
                <p
                  class="font-bold text-slate-900"
                >
                  {{ cupom.codigo }}
                </p>

                <p
                  class="mt-1 text-xs text-slate-400"
                >
                  Válido até
                  {{
                    formatarData(
                      cupom.dataValidade
                    )
                  }}
                </p>
              </div>

              <span
                class="inline-flex items-center rounded-full px-3 py-1 text-xs font-semibold"
                :class="
                  cupom.ativo
                    ? 'bg-emerald-100 text-emerald-700'
                    : 'bg-slate-100 text-slate-500'
                "
              >
                {{
                  cupom.ativo
                    ? 'Ativo'
                    : 'Inativo'
                }}
              </span>
            </div>

            <div
              class="mt-5 grid grid-cols-2 gap-4"
            >
              <div>
                <p
                  class="text-xs text-slate-400"
                >
                  Desconto
                </p>

                <p
                  class="mt-1 font-semibold text-[#045322]"
                >
                  {{
                    formatarDesconto(
                      cupom.tipoDesconto,
                      cupom.valorDesconto
                    )
                  }}
                </p>
              </div>

              <div>
                <p
                  class="text-xs text-slate-400"
                >
                  Pedido mÃ­nimo
                </p>

                <p
                  class="mt-1 font-semibold text-slate-700"
                >
                  {{
                    formatarMoeda(
                      cupom.valorMinimoPedido
                    )
                  }}
                </p>
              </div>

              <div>
                <p
                  class="text-xs text-slate-400"
                >
                  UtilizaÃ§Ãµes
                </p>

                <p
                  class="mt-1 font-semibold text-slate-700"
                >
                  {{
                    cupom.utilizacoes
                  }}
                  /
                  {{
                    cupom.limiteUtilizacoes ??
                    'âˆž'
                  }}
                </p>
              </div>

              <div>
                <p
                  class="text-xs text-slate-400"
                >
                  InÃ­cio
                </p>

                <p
                  class="mt-1 font-semibold text-slate-700"
                >
                  {{
                    formatarData(
                      cupom.dataInicio
                    )
                  }}
                </p>
              </div>
            </div>

            <div
              class="mt-5 flex gap-2 border-t border-slate-100 pt-4"
            >
              <button
                type="button"
                class="flex flex-1 items-center justify-center gap-2 rounded-xl border border-slate-200 px-4 py-2.5 text-sm font-semibold text-slate-700 transition hover:bg-slate-100"
                @click="
                  editarCupom(cupom)
                "
              >
                <i
                  class="bi bi-pencil"
                ></i>
                Editar
              </button>

              <button
                type="button"
                class="flex flex-1 items-center justify-center gap-2 rounded-xl border border-slate-200 px-4 py-2.5 text-sm font-semibold text-slate-700 transition hover:bg-slate-100"
                @click="
                  alternarStatus(
                    cupom
                  )
                "
              >
                <i
                  :class="
                    cupom.ativo
                      ? 'bi bi-toggle-off'
                      : 'bi bi-toggle-on'
                  "
                ></i>

                {{
                  cupom.ativo
                    ? 'Desativar'
                    : 'Ativar'
                }}
              </button>
            </div>
          </article>
        </div>
      </section>
    </main>
  </div>
</template>
