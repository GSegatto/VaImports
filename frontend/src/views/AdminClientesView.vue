
<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import AppHeader from '../components/AppHeader.vue'
import { useModalStore } from '../stores/modalStore'
import clienteService, {
  type Cliente,
} from '../services/clienteService'

const modalStore = useModalStore()

const clientes = ref<Cliente[]>([])
const clienteSelecionado = ref<Cliente | null>(null)
const busca = ref('')
const carregando = ref(true)
const carregandoDetalhes = ref(false)
const erro = ref('')
const removendo = ref(false)

const clientesFiltrados = computed(() => {
  const termo = busca.value.trim().toLowerCase()

  if (!termo) return clientes.value

  return clientes.value.filter(cliente =>
    cliente.nome.toLowerCase().includes(termo) ||
    cliente.email.toLowerCase().includes(termo) ||
    cliente.telefone.toLowerCase().includes(termo),
  )
})

function formatarData(data: string) {
  if (!data) return 'Não informado'

  return new Date(data).toLocaleDateString('pt-BR', {
    day: '2-digit',
    month: 'long',
    year: 'numeric',
  })
}

function formatarTelefone(telefone: string) {
  return telefone || 'Não informado'
}

async function carregarClientes() {
  carregando.value = true
  erro.value = ''

  try {
    clientes.value = await clienteService.listarClientes()
  } catch {
    modalStore.alerta(
      'N\u00e3o foi poss\u00edvel carregar os clientes. Verifique sua conex\u00e3o e tente novamente.',
      'erro',
      'Erro ao carregar clientes',
    )
  } finally {
    carregando.value = false
  }
}

async function selecionarCliente(cliente: Cliente) {
  clienteSelecionado.value = cliente
  carregandoDetalhes.value = true
  erro.value = ''

  try {
    clienteSelecionado.value = await clienteService.obterClientePorId(cliente.id)
  } catch {
    modalStore.alerta(
      'N\u00e3o foi poss\u00edvel carregar os detalhes deste cliente.',
      'erro',
      'Erro ao carregar detalhes',
    )
  } finally {
    carregandoDetalhes.value = false
  }
}
function fecharDetalhes() {
  clienteSelecionado.value = null
}

async function removerCliente() {
  if (!clienteSelecionado.value || removendo.value) return

  const cliente = clienteSelecionado.value

  const confirmado = await modalStore.confirmar(
    `Deseja realmente remover o cliente "${cliente.nome}"? Os pedidos e pagamentos existentes serão preservados.`,
    'Remover cliente',
    'Remover cliente',
  )

  if (!confirmado) return

  removendo.value = true
  erro.value = ''

  try {
    await clienteService.removerCliente(cliente.id)

    clientes.value = clientes.value.filter(
      item => item.id !== cliente.id
    )

    clienteSelecionado.value = null
    modalStore.alerta('Cliente removido com sucesso. O histórico de pedidos e pagamentos foi preservado.', 'sucesso')
  } catch {
    modalStore.alerta('Não foi possível remover o cliente. Verifique sua conexão e tente novamente.', 'erro')
  } finally {
    removendo.value = false
  }
}

onMounted(carregarClientes)
</script>

<template>
  <AppHeader />

  <main class="min-h-screen bg-slate-50 px-4 py-8 sm:px-6 lg:px-8">
    <div class="mx-auto max-w-7xl">

      <div class="mb-8">
        <p class="mb-2 text-sm font-semibold uppercase tracking-wider text-[#045322]">
          Administração
        </p>

        <h1 class="text-3xl font-bold tracking-tight text-slate-900">
          Clientes
        </h1>

        <p class="mt-2 text-sm text-slate-500">
          Consulte os dados cadastrais e os endereços dos clientes da VaImports.
        </p>
      </div>

      <div class="mb-6 grid grid-cols-1 gap-4 sm:grid-cols-2">
        <div class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div class="flex items-center gap-3">
            <div class="flex h-11 w-11 items-center justify-center rounded-lg bg-[#E6F2E9] text-xl text-[#045322]">
              <i class="bi bi-people"></i>
            </div>

            <div>
              <p class="text-sm text-slate-500">Total de clientes</p>
              <p class="text-2xl font-bold text-slate-900">
                {{ clientes.length }}
              </p>
            </div>
          </div>
        </div>

        <div class="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div class="flex items-center gap-3">
            <div class="flex h-11 w-11 items-center justify-center rounded-lg bg-slate-100 text-xl text-slate-600">
              <i class="bi bi-person-check"></i>
            </div>

            <div>
              <p class="text-sm text-slate-500">Resultados encontrados</p>
              <p class="text-2xl font-bold text-slate-900">
                {{ clientesFiltrados.length }}
              </p>
            </div>
          </div>
        </div>
      </div>

      <section class="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-sm">
        <div class="flex flex-col gap-4 border-b border-slate-100 p-5 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h2 class="text-lg font-semibold text-slate-900">
              Clientes cadastrados
            </h2>
            <p class="mt-1 text-sm text-slate-500">
              Pesquise por nome, e-mail ou telefone.
            </p>
          </div>

          <div class="flex flex-col gap-2 sm:flex-row">
            <div class="flex items-center gap-2 rounded-lg border border-slate-200 px-3">
              <i class="bi bi-search text-slate-400"></i>
              <input
                v-model="busca"
                type="search"
                placeholder="Buscar cliente..."
                class="w-full min-w-0 py-2.5 text-sm outline-none sm:w-64"
              />
            </div>

            <button
              type="button"
              class="rounded-lg border border-slate-200 px-4 py-2.5 text-sm font-medium text-slate-600 transition hover:bg-slate-50"
              @click="carregarClientes"
            >
              <i class="bi bi-arrow-clockwise mr-2"></i>
              Atualizar
            </button>
          </div>
        </div>

        <div
          v-if="erro"
          class="m-5 rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-700"
        >
          {{ erro }}
        </div>

        <div v-if="carregando" class="p-12 text-center">
          <i class="bi bi-arrow-repeat animate-spin text-3xl text-[#045322]"></i>
          <p class="mt-3 text-sm text-slate-500">Carregando clientes...</p>
        </div>

        <div v-else-if="clientesFiltrados.length === 0" class="p-12 text-center">
          <i class="bi bi-people text-4xl text-slate-300"></i>
          <p class="mt-3 font-semibold text-slate-700">
            Nenhum cliente encontrado
          </p>
          <p class="mt-1 text-sm text-slate-500">
            Tente pesquisar por outro nome, e-mail ou telefone.
          </p>
        </div>

        <div v-else class="overflow-x-auto">
          <table class="w-full min-w-[720px] text-left">
            <thead class="bg-slate-50 text-xs uppercase tracking-wide text-slate-500">
              <tr>
                <th class="px-5 py-4 font-semibold">Cliente</th>
                <th class="px-5 py-4 font-semibold">E-mail</th>
                <th class="px-5 py-4 font-semibold">Telefone</th>
                <th class="px-5 py-4 font-semibold">Cadastro</th>
                <th class="px-5 py-4 text-right font-semibold">Detalhes</th>
              </tr>
            </thead>

            <tbody class="divide-y divide-slate-100">
              <tr
                v-for="cliente in clientesFiltrados"
                :key="cliente.id"
                class="transition hover:bg-slate-50"
              >
                <td class="px-5 py-4">
                  <div class="flex items-center gap-3">
                    <div class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-[#E6F2E9] font-bold text-[#045322]">
                      {{ cliente.nome.charAt(0).toUpperCase() }}
                    </div>

                    <div>
                      <p class="font-semibold text-slate-800">
                        {{ cliente.nome }}
                      </p>
                      <p class="text-xs text-slate-400">
                        Cliente #{{ cliente.id }}
                      </p>
                    </div>
                  </div>
                </td>

                <td class="px-5 py-4 text-sm text-slate-600">
                  {{ cliente.email }}
                </td>

                <td class="px-5 py-4 text-sm text-slate-600">
                  {{ formatarTelefone(cliente.telefone) }}
                </td>

                <td class="px-5 py-4 text-sm text-slate-600">
                  {{ formatarData(cliente.dataCriacao) }}
                </td>

                <td class="px-5 py-4 text-right">
                  <button
                    type="button"
                    class="rounded-lg bg-[#E6F2E9] px-3 py-2 text-sm font-semibold text-[#045322] transition hover:bg-[#D5EBDD]"
                    @click="selecionarCliente(cliente)"
                  >
                    <i class="bi bi-eye mr-1"></i>
                    Visualizar
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>
    </div>

    <!-- Painel de detalhes -->
    <div
      v-if="clienteSelecionado"
      class="fixed inset-0 z-[100] flex justify-end bg-slate-900/40"
      @click.self="fecharDetalhes"
    >
      <aside class="h-full w-full max-w-xl overflow-y-auto bg-white shadow-2xl">
        <div class="sticky top-0 z-10 flex items-center justify-between border-b border-slate-200 bg-white px-6 py-5">
          <div>
            <p class="text-xs font-semibold uppercase tracking-wider text-[#045322]">
              Cadastro do cliente
            </p>
            <h2 class="mt-1 text-xl font-bold text-slate-900">
              Detalhes
            </h2>
          </div>

          <button
            type="button"
            class="flex h-10 w-10 items-center justify-center rounded-full text-xl text-slate-500 transition hover:bg-slate-100"
            aria-label="Fechar detalhes"
            @click="fecharDetalhes"
          >
            <i class="bi bi-x-lg"></i>
          </button>
        </div>

        <div v-if="carregandoDetalhes" class="p-10 text-center">
          <i class="bi bi-arrow-repeat animate-spin text-3xl text-[#045322]"></i>
          <p class="mt-3 text-sm text-slate-500">
            Carregando dados do cliente...
          </p>
        </div>

        <div v-else class="space-y-7 p-6">
          <section>
            <div class="mb-4 flex items-center gap-3">
              <div class="flex h-12 w-12 items-center justify-center rounded-full bg-[#E6F2E9] text-lg font-bold text-[#045322]">
                {{ clienteSelecionado.nome.charAt(0).toUpperCase() }}
              </div>

              <div>
                <h3 class="font-bold text-slate-900">
                  {{ clienteSelecionado.nome }}
                </h3>
                <p class="text-xs text-slate-500">
                  Cliente #{{ clienteSelecionado.id }}
                </p>
              </div>
            </div>

            <div class="space-y-3 rounded-xl border border-slate-200 p-4">
              <div class="flex gap-3">
                <i class="bi bi-envelope mt-0.5 text-slate-400"></i>
                <div class="min-w-0">
                  <p class="text-xs text-slate-400">E-mail</p>
                  <p class="break-all text-sm font-medium text-slate-700">
                    {{ clienteSelecionado.email || 'Não informado' }}
                  </p>
                </div>
              </div>

              <div class="flex gap-3">
                <i class="bi bi-telephone mt-0.5 text-slate-400"></i>
                <div>
                  <p class="text-xs text-slate-400">Telefone</p>
                  <p class="text-sm font-medium text-slate-700">
                    {{ formatarTelefone(clienteSelecionado.telefone) }}
                  </p>
                </div>
              </div>

              <div class="flex gap-3">
                <i class="bi bi-calendar3 mt-0.5 text-slate-400"></i>
                <div>
                  <p class="text-xs text-slate-400">Data de cadastro</p>
                  <p class="text-sm font-medium text-slate-700">
                    {{ formatarData(clienteSelecionado.dataCriacao) }}
                  </p>
                </div>
              </div>
            </div>
          </section>

          <section>
            <div class="mb-3 flex items-center justify-between">
              <h3 class="font-semibold text-slate-900">
                Endereços cadastrados
              </h3>

              <span class="rounded-full bg-slate-100 px-3 py-1 text-xs font-semibold text-slate-600">
                {{ clienteSelecionado.enderecos?.length ?? 0 }}
              </span>
            </div>

            <div
              v-if="!clienteSelecionado.enderecos?.length"
              class="rounded-xl border border-dashed border-slate-300 p-6 text-center"
            >
              <i class="bi bi-geo-alt text-2xl text-slate-300"></i>
              <p class="mt-2 text-sm text-slate-500">
                Este cliente ainda não possui endereço cadastrado.
              </p>
            </div>

            <div v-else class="space-y-3">
              <article
                v-for="endereco in clienteSelecionado.enderecos"
                :key="endereco.id"
                class="rounded-xl border border-slate-200 p-4"
              >
                <div class="mb-3 flex items-center justify-between gap-2">
                  <div class="flex items-center gap-2">
                    <i class="bi bi-geo-alt text-[#045322]"></i>
                    <span class="text-sm font-semibold text-slate-800">
                      Endereço #{{ endereco.id }}
                    </span>
                  </div>

                  <span
                    v-if="endereco.principal"
                    class="rounded-full bg-[#E6F2E9] px-2.5 py-1 text-xs font-semibold text-[#045322]"
                  >
                    Principal
                  </span>
                </div>

                <p class="text-sm font-medium text-slate-800">
                  {{ endereco.rua }}, {{ endereco.numero }}
                </p>

                <p
                  v-if="endereco.complemento"
                  class="mt-1 text-sm text-slate-500"
                >
                  {{ endereco.complemento }}
                </p>

                <p class="mt-1 text-sm text-slate-600">
                  {{ endereco.bairro }} — {{ endereco.cidade }}/{{ endereco.estado }}
                </p>

                <p class="mt-1 text-sm text-slate-500">
                  CEP: {{ endereco.cep }}
                </p>
              </article>
            </div>
          </section>
          <div class="border-t border-slate-200 pt-5">
            <button
              type="button"
              :disabled="removendo"
              class="w-full rounded-lg bg-red-600 px-4 py-3 text-sm font-semibold text-white transition hover:bg-red-700 disabled:cursor-not-allowed disabled:opacity-60"
              @click="removerCliente"
            >
              <i class="bi bi-trash mr-2"></i>
              {{ removendo ? 'Removendo cliente...' : 'Remover cliente' }}
            </button>
            <p class="mt-2 text-center text-xs text-slate-500">
              Os pedidos e pagamentos deste cliente serão preservados.
            </p>
          </div>
        </div>
      </aside>
    </div>
  </main>
</template>
