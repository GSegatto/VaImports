<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  BarElement,
  ArcElement,
  Tooltip,
  Legend,
  Filler,
} from 'chart.js'

import {
  Line as LineChart,
  Bar as BarChart,
  Pie as PieChart,
} from 'vue-chartjs'

import AppHeader from '../components/AppHeader.vue'
import { useModalStore } from '../stores/modalStore'
import pedidoService, {
  type PedidoAdmin,
} from '../services/pedidoService'

const modalStore = useModalStore()

ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  BarElement,
  ArcElement,
  Tooltip,
  Legend,
  Filler,
)


const pedidos = ref<PedidoAdmin[]>([])
const carregando = ref(true)
const filtroStatus = ref('Todos')
const periodoGrafico = ref<'hoje' | '7dias' | '30dias' | 'todo'>('7dias')
const atualizandoId = ref<number | null>(null)

const statusDisponiveis = [
  'Todos',
  'Pendente',
  'Pago',
  'EmSeparacao',
  'Enviado',
  'Entregue',
  'Cancelado',
]

const pedidosFiltrados = computed(() => {
  if (filtroStatus.value === 'Todos') {
    return pedidos.value
  }

  return pedidos.value.filter(
    pedido => pedido.status === filtroStatus.value,
  )
})

const totalFaturamento = computed(() =>
  pedidos.value
    .filter(p => p.status !== 'Cancelado')
    .reduce((total, pedido) => total + pedido.total, 0),
)

const totalPedidos = computed(() => pedidos.value.length)

const pedidosPendentes = computed(() =>
  pedidos.value.filter(p => p.status === 'Pendente').length,
)

const pedidosEmAndamento = computed(() =>
  pedidos.value.filter(
    p => ['Pago', 'EmSeparacao', 'Enviado'].includes(p.status),
  ).length,
)

const ticketMedio = computed(() => {
  const validos = pedidos.value.filter(
    p => p.status !== 'Cancelado',
  )

  if (!validos.length) {
    return 0
  }

  return totalFaturamento.value / validos.length
})

const pedidosRecentes = computed(() =>
  [...pedidosFiltrados.value]
    .sort(
      (a, b) =>
        new Date(b.dataCriacao).getTime() -
        new Date(a.dataCriacao).getTime(),
    )
    .slice(0, 8),
)

const resumoStatus = computed(() =>
  statusDisponiveis
    .filter(status => status !== 'Todos')
    .map(status => ({
      nome: status,
      quantidade: pedidos.value.filter(
        pedido => pedido.status === status,
      ).length,
    })),
)

const faturamentoPorDia = computed(() => {
  const mapa = new Map<string, number>()

  pedidos.value
    .filter(pedido => pedido.status !== 'Cancelado')
    .forEach(pedido => {
      const data = new Date(pedido.dataCriacao)

      const partes = new Intl.DateTimeFormat('en-CA', {
        timeZone: 'America/Sao_Paulo',
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
      }).formatToParts(data)

      const ano = partes.find(p => p.type === 'year')?.value
      const mes = partes.find(p => p.type === 'month')?.value
      const dia = partes.find(p => p.type === 'day')?.value

      const chave = `${ano}-${mes}-${dia}`

      mapa.set(
        chave,
        (mapa.get(chave) ?? 0) + pedido.total,
      )
    })

  const hoje = new Intl.DateTimeFormat('en-CA', {
    timeZone: 'America/Sao_Paulo',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(new Date())

  let dataInicial = ''

  if (periodoGrafico.value === 'hoje') {
    dataInicial = hoje
  } else if (periodoGrafico.value === '7dias') {
    const data = new Date(`${hoje}T00:00:00Z`)
    data.setUTCDate(data.getUTCDate() - 6)
    dataInicial = data.toISOString().slice(0, 10)
  } else if (periodoGrafico.value === '30dias') {
    const data = new Date(`${hoje}T00:00:00Z`)
    data.setUTCDate(data.getUTCDate() - 29)
    dataInicial = data.toISOString().slice(0, 10)
  }

  return [...mapa.entries()]
    .sort((a, b) => a[0].localeCompare(b[0]))
    .filter(([data]) =>
      periodoGrafico.value === 'todo' || data >= dataInicial,
    )
    .map(([data, total]) => [
      new Date(`${data}T12:00:00Z`).toLocaleDateString('pt-BR', {
        timeZone: 'UTC',
      }),
      total,
    ] as [string, number])
})

const faturamentoPeriodo = computed(() =>
  faturamentoPorDia.value.reduce(
    (total, item) => total + item[1],
    0,
  ),
)
const pedidosPorDia = computed(() => {
  const partesHoje = new Intl.DateTimeFormat('en-CA', {
    timeZone: 'America/Sao_Paulo',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).formatToParts(new Date())

  const ano = Number(partesHoje.find(p => p.type === 'year')?.value)
  const mes = Number(partesHoje.find(p => p.type === 'month')?.value)
  const dia = Number(partesHoje.find(p => p.type === 'day')?.value)

  const mapa = new Map<string, number>()

  pedidos.value.forEach(pedido => {
    const data = new Date(pedido.dataCriacao)

    const partes = new Intl.DateTimeFormat('en-CA', {
      timeZone: 'America/Sao_Paulo',
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
    }).formatToParts(data)

    const anoPedido = partes.find(p => p.type === 'year')?.value
    const mesPedido = partes.find(p => p.type === 'month')?.value
    const diaPedido = partes.find(p => p.type === 'day')?.value
    const chave = `${anoPedido}-${mesPedido}-${diaPedido}`

    mapa.set(chave, (mapa.get(chave) ?? 0) + 1)
  })

  return Array.from({ length: 7 }, (_, indice) => {
    const data = new Date(Date.UTC(ano, mes - 1, dia - 6 + indice))
    const chave = [
      data.getUTCFullYear(),
      String(data.getUTCMonth() + 1).padStart(2, '0'),
      String(data.getUTCDate()).padStart(2, '0'),
    ].join('-')

    return {
      dia: data.toLocaleDateString('pt-BR', {
        timeZone: 'UTC',
        weekday: 'short',
        day: '2-digit',
        month: '2-digit',
      }),
      quantidade: mapa.get(chave) ?? 0,
    }
  })
})

const totalPedidosPeriodo = computed(() =>
  pedidosPorDia.value.reduce(
    (total, item) => total + item.quantidade,
    0,
  ),
)

const dadosPedidosPorDia = computed(() => ({
  labels: pedidosPorDia.value.map(item => item.dia),
  datasets: [
    {
      label: 'Pedidos',
      data: pedidosPorDia.value.map(item => item.quantidade),
      backgroundColor: '#045322',
      hoverBackgroundColor: '#087a35',
      borderRadius: 7,
      borderSkipped: false,
      maxBarThickness: 52,
    },
  ],
}))

const opcoesPedidosPorDia = {
  responsive: true,
  maintainAspectRatio: false,

  plugins: {
    legend: {
      display: false,
    },

    tooltip: {
      callbacks: {
        label: (context: any) => ` ${context.raw} pedidos`,
      },
    },
  },

  scales: {
    x: {
      grid: {
        display: false,
      },
    },

    y: {
      beginAtZero: true,
      ticks: {
        precision: 0,
        stepSize: 1,
      },
    },
  },
}
const dadosGrafico = computed(() => ({
  labels: faturamentoPorDia.value.map(item => item[0]),
  datasets: [
    {
      label: 'Faturamento',
      data: faturamentoPorDia.value.map(item => item[1]),
      fill: true,
      tension: 0.35,
      borderWidth: 2,
      pointRadius: 4,
      pointHoverRadius: 6,
    },
  ],
}))

const opcoesGrafico = {
  responsive: true,
  maintainAspectRatio: false,

  plugins: {
    legend: {
      display: false,
    },

    tooltip: {
      callbacks: {
        label: (context: any) =>
          ` ${formatarMoeda(Number(context.raw))}`,
      },
    },
  },

  scales: {
    x: {
      grid: {
        display: false,
      },
    },

    y: {
      beginAtZero: true,

      ticks: {
        callback: (value: string | number) =>
          formatarMoeda(Number(value)),
      },
    },
  },
}

const formatarMoeda = (valor: number) =>
  valor.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })

const formatarData = (data: string) =>
  new Date(data).toLocaleString('pt-BR', {
    timeZone: 'America/Sao_Paulo',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })

const nomeStatus = (status: string) => {
  const nomes: Record<string, string> = {
    Pendente: 'Pendente',
    Pago: 'Pago',
    EmSeparacao: 'Em separação',
    Enviado: 'Enviado',
    Entregue: 'Entregue',
    Cancelado: 'Cancelado',
  }

  return nomes[status] ?? status
}

const classeStatus = (status: string) => {
  const classes: Record<string, string> = {
    Pendente: 'status-pendente',
    Pago: 'status-pago',
    EmSeparacao: 'status-separacao',
    Enviado: 'status-enviado',
    Entregue: 'status-entregue',
    Cancelado: 'status-cancelado',
  }

  return classes[status] ?? ''
}

const proximoStatus = (status: string): string | null => {
  const fluxo: Record<string, string> = {
    Pago: 'EmSeparacao',
    EmSeparacao: 'Enviado',
    Enviado: 'Entregue',
  }

  return fluxo[status] ?? null
}

const dadosPedidosPorStatus = computed(() => ({
  labels: resumoStatus.value.map(item => nomeStatus(item.nome)),
  datasets: [
    {
      data: resumoStatus.value.map(item => item.quantidade),
      backgroundColor: [
        '#eab54b',
        '#65b981',
        '#6ca6e8',
        '#9b83db',
        '#2f9d70',
        '#d96a6a',
      ],
      borderColor: '#ffffff',
      borderWidth: 3,
      hoverOffset: 8,
    },
  ],
}))

const opcoesPedidosPorStatus = {
  responsive: true,
  maintainAspectRatio: false,
  plugins: {
    legend: {
      position: 'bottom' as const,
      labels: {
        usePointStyle: true,
        pointStyle: 'circle',
        padding: 18,
        boxWidth: 9,
        boxHeight: 9,
        color: '#555d55',
        font: {
          size: 11,
        },
      },
    },
    tooltip: {
      callbacks: {
        label: (context: any) => {
          const total = resumoStatus.value.reduce(
            (soma, item) => soma + item.quantidade,
            0,
          )
          const quantidade = Number(context.raw)
          const percentual = total > 0
            ? ((quantidade / total) * 100).toFixed(1)
            : '0.0'

          return ` ${quantidade} pedidos (${percentual}%)`
        },
      },
    },
  },
}
const carregarPedidos = async () => {
  carregando.value = true

  try {
    pedidos.value = await pedidoService.listarTodosAdmin()
  } catch (error) {
    console.error('Erro ao carregar pedidos:', error)

    modalStore.alerta(
      'N\u00e3o foi poss\u00edvel carregar os pedidos.',
      'erro',
      'Erro ao carregar pedidos',
    )
  } finally {
    carregando.value = false
  }
}
const atualizarStatus = async (pedido: PedidoAdmin) => {
  const novoStatus = proximoStatus(pedido.status)

  if (!novoStatus) {
    return
  }

  const confirmado = await modalStore.confirmar(
    `Deseja alterar o pedido #${pedido.id} para "${nomeStatus(novoStatus)}"?`,
    'Alterar status do pedido',
    'Confirmar alteração',
  )

  if (!confirmado) {
    return
  }

  atualizandoId.value = pedido.id

  try {
    await pedidoService.atualizarStatusAdmin(
      pedido.id,
      novoStatus,
    )

    await carregarPedidos()
  } catch (error: any) {
    console.error('Erro ao atualizar status:', error)

    modalStore.alerta(
      error?.response?.data?.mensagem ??
      'Não foi possível atualizar o status do pedido.',
      'erro',
    )
  } finally {
    atualizandoId.value = null
  }
}


onMounted(carregarPedidos)
</script>

<template>
  <div class="admin-page">
    <AppHeader />

    <main class="admin-container">

      <section class="page-header">
        <div>
          <span class="eyebrow">Administração</span>

          <h1>Painel administrativo</h1>

          <p>
            Acompanhe os pedidos e a operação da VaImports.
          </p>
        </div>


      </section>


      <div
        v-if="carregando && !pedidos.length"
        class="loading"
      >
        <i class="bi bi-arrow-repeat"></i>
        Carregando informações...
      </div>

      <div v-else>

        <section class="metrics-grid">

          <article class="metric-card">
            <div class="metric-icon">
              <i class="bi bi-currency-dollar"></i>
            </div>

            <div>
              <span>Faturamento</span>
              <strong>{{ formatarMoeda(totalFaturamento) }}</strong>
            </div>
          </article>

          <article class="metric-card">
            <div class="metric-icon">
              <i class="bi bi-bag-check"></i>
            </div>

            <div>
              <span>Total de pedidos</span>
              <strong>{{ totalPedidos }}</strong>
            </div>
          </article>

          <article class="metric-card">
            <div class="metric-icon">
              <i class="bi bi-hourglass-split"></i>
            </div>

            <div>
              <span>Pedidos pendentes</span>
              <strong>{{ pedidosPendentes }}</strong>
            </div>
          </article>

          <article class="metric-card">
            <div class="metric-icon">
              <i class="bi bi-graph-up-arrow"></i>
            </div>

            <div>
              <span>Ticket médio</span>
              <strong>{{ formatarMoeda(ticketMedio) }}</strong>
            </div>
          </article>

        </section>

        <section class="chart-panel panel">

          <div class="panel-heading">
            <div>
              <h2>Faturamento</h2>

              <p>
                Evolução das vendas nos últimos dias
              </p>
            </div>

            <div class="chart-controls">
              <select
                v-model="periodoGrafico"
                class="chart-period-select"
                aria-label="Período do faturamento"
              >
                <option value="hoje">Hoje</option>
                <option value="7dias">Últimos 7 dias</option>
                <option value="30dias">Últimos 30 dias</option>
                <option value="todo">Todo o período</option>
              </select>

              <span class="chart-total">
                {{ formatarMoeda(faturamentoPeriodo) }}
              </span>
            </div>
          </div>

          <div
            v-if="faturamentoPorDia.length"
            class="chart-wrapper"
          >
            <LineChart
              :data="dadosGrafico"
              :options="opcoesGrafico"
            />
          </div>

          <div
            v-else
            class="chart-empty"
          >
            <i class="bi bi-bar-chart"></i>

            <strong>
              Ainda não há dados de faturamento.
            </strong>

            <span>
              Os dados aparecerão quando existirem pedidos.
            </span>
          </div>

        </section>

        <section class="chart-panel panel">
          <div class="panel-heading">
            <div>
              <h2>Pedidos por dia</h2>
              <p>Volume de pedidos recebidos nos últimos 7 dias</p>
            </div>

            <div class="chart-controls">
              <span class="chart-total">
                {{ totalPedidosPeriodo }} pedidos
              </span>
            </div>
          </div>

          <div
            v-if="pedidosPorDia.length"
            class="chart-wrapper"
          >
            <BarChart
              :data="dadosPedidosPorDia"
              :options="opcoesPedidosPorDia"
            />
          </div>

          <div
            v-else
            class="chart-empty"
          >
            <i class="bi bi-bar-chart"></i>
            <strong>Ainda não há pedidos registrados.</strong>
            <span>Os dados aparecerão quando existirem pedidos.</span>
          </div>
        </section>
        <section class="dashboard-grid">

          <div class="panel status-panel">

            <div class="panel-heading">
              <div>
                <h2>Status dos pedidos</h2>
                <p>Distribuição atual dos pedidos</p>
              </div>
            </div>

            <div
              v-if="resumoStatus.some(item => item.quantidade > 0)"
              class="status-pie-wrapper"
            >
              <PieChart
                :data="dadosPedidosPorStatus"
                :options="opcoesPedidosPorStatus"
              />
            </div>

            <div
              v-else
              class="chart-empty status-pie-empty"
            >
              <i class="bi bi-pie-chart"></i>
              <strong>Ainda não há pedidos registrados.</strong>
              <span>Os dados aparecerão quando existirem pedidos.</span>
            </div>

          </div>

          <div class="panel operation-panel">

            <div class="panel-heading">
              <div>
                <h2>Operação</h2>
                <p>Pedidos em andamento</p>
              </div>
            </div>

            <div class="operation-value">
              <strong>{{ pedidosEmAndamento }}</strong>
              <span>pedidos em andamento</span>
            </div>

            <div class="operation-info">
              <i class="bi bi-info-circle"></i>

              <span>
                Avance os pedidos pela tabela abaixo conforme cada etapa for concluída.
              </span>
            </div>

          </div>

        </section>

        <section class="panel orders-panel">

          <div class="panel-heading orders-heading">

            <div>
              <h2>Pedidos recentes</h2>

              <p>
                Últimos pedidos registrados no sistema
              </p>
            </div>

            <select v-model="filtroStatus">
              <option
                v-for="status in statusDisponiveis"
                :key="status"
                :value="status"
              >
                {{ status === 'Todos' ? 'Todos os status' : nomeStatus(status) }}
              </option>
            </select>

          </div>

          <div
            v-if="pedidosRecentes.length"
            class="table-wrapper"
          >

            <table>

              <thead>
                <tr>
                  <th>Pedido</th>
                  <th>Cliente</th>
                  <th>Data</th>
                  <th>Total</th>
                  <th>Status</th>
                  <th>Ação</th>
                </tr>
              </thead>

              <tbody>

                <tr
                  v-for="pedido in pedidosRecentes"
                  :key="pedido.id"
                >

                  <td>
                    <strong>
                      #{{ pedido.id }}
                    </strong>
                  </td>

                  <td>
                    <div class="customer-cell">
                      <strong>{{ pedido.nomeCliente }}</strong>
                      <small>{{ pedido.emailCliente }}</small>
                    </div>
                  </td>

                  <td>
                    {{ formatarData(pedido.dataCriacao) }}
                  </td>

                  <td>
                    <strong>
                      {{ formatarMoeda(pedido.total) }}
                    </strong>
                  </td>

                  <td>
                    <span
                      class="status-badge"
                      :class="classeStatus(pedido.status)"
                    >
                      {{ nomeStatus(pedido.status) }}
                    </span>
                  </td>

                  <td>

                    <button
                      v-if="proximoStatus(pedido.status)"
                      type="button"
                      class="advance-button"
                      :disabled="atualizandoId === pedido.id"
                      @click="atualizarStatus(pedido)"
                    >
                      {{
                        atualizandoId === pedido.id
                          ? 'Atualizando...'
                          : nomeStatus(proximoStatus(pedido.status) || '')
                      }}

                      <i class="bi bi-arrow-right"></i>
                    </button>

                    <span
                      v-else
                      class="finished-label"
                    >
                      —
                    </span>

                  </td>

                </tr>

              </tbody>

            </table>

          </div>

          <div
            v-else
            class="empty-state"
          >
            <i class="bi bi-inbox"></i>

            <strong>
              Nenhum pedido encontrado
            </strong>

            <p>
              Não existem pedidos com o filtro selecionado.
            </p>
          </div>

        </section>

      </div>

      <footer class="admin-footer">
        VA Imports · Painel administrativo
      </footer>

    </main>
  </div>
</template>

<style scoped>
.admin-page {
  min-height: 100vh;
  background: #f6f7f6;
  color: #202520;
}

.admin-container {
  width: min(1440px, calc(100% - 64px));
  margin: 0 auto;
  padding: 48px 0 32px;
}

.page-header {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24px;
  margin-bottom: 28px;
}

.eyebrow {
  display: block;
  margin-bottom: 8px;
  color: #045322;
  font-size: 12px;
  font-weight: 600;
  letter-spacing: .08em;
  text-transform: uppercase;
}

.page-header h1 {
  margin: 0;
  font-size: 30px;
  font-weight: 700;
  line-height: 1.2;
  letter-spacing: -.03em;
}

.page-header p {
  margin: 8px 0 0;
  color: #737b73;
  font-size: 14px;
  line-height: 1.5;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.secondary-button {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  border: 1px solid #dfe5df;
  border-radius: 10px;
  background: #fff;
  padding: 10px 14px;
  color: #263026;
  font-size: 12px;
  font-weight: 700;
  cursor: pointer;
}

.secondary-button:hover {
  border-color: #045322;
  color: #045322;
}

.error-message {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 20px;
  border: 1px solid #f0d2d2;
  border-radius: 10px;
  background: #fff7f7;
  padding: 13px 16px;
  color: #a33a3a;
  font-size: 12px;
}

.loading {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  min-height: 240px;
  color: #6e766e;
  font-size: 14px;
  line-height: 1.5;
}

.loading i {
  animation: spin 1s linear infinite;
}

.metrics-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
  margin-bottom: 20px;
}

.metric-card {
  display: flex;
  align-items: center;
  gap: 14px;
  min-height: 112px;
  border: 1px solid #e5e9e5;
  border-radius: 14px;
  background: #fff;
  padding: 20px;
}

.metric-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 42px;
  height: 42px;
  flex: 0 0 42px;
  border-radius: 11px;
  background: #eff5f0;
  color: #045322;
  font-size: 19px;
}

.metric-card span {
  display: block;
  margin-bottom: 5px;
  color: #858d85;
  font-size: 14px;
  line-height: 1.5;
}

.metric-card strong {
  display: block;
  color: #202520;
  font-size: 20px;
  line-height: 1.1;
}

.panel {
  border: 1px solid #e5e9e5;
  border-radius: 14px;
  background: #fff;
}

.chart-panel {
  margin-bottom: 20px;
  padding: 22px;
}

.panel-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
}

.panel-heading h2 {
  margin: 0;
  font-size: 18px;
  font-weight: 600;
  letter-spacing: -.01em;
}

.panel-heading p {
  margin: 5px 0 0;
  color: #858d85;
  font-size: 14px;
  line-height: 1.5;
}

.chart-controls {
  display: flex;
  align-items: center;
  gap: 12px;
  flex-wrap: wrap;
  justify-content: flex-end;
}

.chart-period-select {
  min-width: 145px;
  border: 1px solid #dfe5df;
  border-radius: 9px;
  outline: none;
  background: #fff;
  padding: 8px 11px;
  color: #404840;
  font-size: 11px;
  cursor: pointer;
}

.chart-period-select:focus {
  border-color: #045322;
}
.chart-total {
  border-radius: 20px;
  background: #eff5f0;
  padding: 7px 11px;
  color: #045322;
  font-size: 11px;
  font-weight: 750;
  white-space: nowrap;
}

.chart-wrapper {
  position: relative;
  height: 290px;
  margin-top: 20px;
}

.chart-empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 8px;
  height: 290px;
  color: #858d85;
  text-align: center;
}

.chart-empty i {
  color: #aab3aa;
  font-size: 30px;
}

.chart-empty strong {
  color: #444d44;
  font-size: 12px;
}

.chart-empty span {
  font-size: 14px;
  line-height: 1.5;
}

.dashboard-grid {
  display: grid;
  grid-template-columns: 1.4fr 1fr;
  gap: 20px;
  margin-bottom: 20px;
}

.status-panel,
.operation-panel {
  padding: 22px;
}

.status-pie-wrapper {
  position: relative;
  width: 100%;
  max-width: 420px;
  height: 290px;
  margin: 18px auto 0;
}

.status-pie-empty {
  height: 290px;
}

.operation-value {
  margin-top: 28px;
}

.operation-value strong {
  display: block;
  color: #045322;
  font-size: 42px;
  line-height: 1;
}

.operation-value span {
  display: block;
  margin-top: 6px;
  color: #707870;
  font-size: 12px;
}

.operation-info {
  display: flex;
  gap: 9px;
  margin-top: 25px;
  border-radius: 10px;
  background: #f6f8f6;
  padding: 12px;
  color: #747c74;
  font-size: 11px;
  line-height: 1.5;
}

.operation-info i {
  flex: 0 0 auto;
  color: #045322;
}

.orders-panel {
  overflow: hidden;
}

.orders-heading {
  padding: 22px;
}

.orders-heading select {
  min-width: 160px;
  border: 1px solid #dfe5df;
  border-radius: 9px;
  outline: none;
  background: #fff;
  padding: 9px 11px;
  color: #404840;
  font-size: 14px;
  line-height: 1.5;
}

.table-wrapper {
  overflow-x: auto;
  border-top: 1px solid #edf0ed;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th {
  background: #fafbfa;
  padding: 12px 18px;
  color: #858d85;
  font-size: 10px;
  font-weight: 750;
  text-align: left;
  text-transform: uppercase;
  letter-spacing: .04em;
}

td {
  border-top: 1px solid #edf0ed;
  padding: 15px 18px;
  color: #555d55;
  font-size: 11px;
  white-space: nowrap;
}

.customer-cell {
  display: flex;
  flex-direction: column;
  gap: 3px;
}

.customer-cell strong {
  color: #303630;
}

.customer-cell small {
  color: #909790;
  font-size: 10px;
}

.status-badge {
  display: inline-flex;
  border-radius: 20px;
  padding: 5px 9px;
  font-size: 10px;
  font-weight: 750;
}

.status-pendente {
  background: #ffdf99;
  color: #704500;
  border: 1px solid #edbd55;
  font-weight: 700;
}

.status-pago {
  background: #bce8c9;
  color: #14552e;
  border: 1px solid #82c99a;
  font-weight: 700;
}

.status-separacao {
  background: #c5ddff;
  color: #174c85;
  border: 1px solid #8db9f0;
  font-weight: 700;
}

.status-enviado {
  background: #d9ccff;
  color: #50358c;
  border: 1px solid #b7a2f0;
  font-weight: 700;
}

.status-entregue {
  background: #a9e5cb;
  color: #10583a;
  border: 1px solid #70c9a2;
  font-weight: 700;
}

.status-cancelado {
  background: #ffc4c4;
  color: #842525;
  border: 1px solid #ed9696;
  font-weight: 700;
}

.advance-button {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  border: 0;
  border-radius: 8px;
  background: #045322;
  padding: 8px 10px;
  color: #fff;
  font-size: 10px;
  font-weight: 700;
  cursor: pointer;
}

.advance-button:disabled {
  cursor: wait;
  opacity: .6;
}

.finished-label {
  color: #a0a7a0;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 220px;
  gap: 8px;
  color: #858d85;
  text-align: center;
}

.empty-state i {
  color: #aab3aa;
  font-size: 30px;
}

.empty-state strong {
  color: #444d44;
  font-size: 12px;
}

.empty-state p {
  margin: 0;
  font-size: 14px;
  line-height: 1.5;
}

.admin-footer {
  padding-top: 28px;
  color: #9aa19a;
  font-size: 10px;
  text-align: center;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

@media (max-width: 1000px) {
  .metrics-grid {
    grid-template-columns: repeat(2, 1fr);
  }

  .dashboard-grid {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 700px) {
  .admin-container {
    width: min(100% - 32px, 1440px);
    padding-top: 28px;
  }

  .page-header {
    align-items: flex-start;
    flex-direction: column;
  }

  .header-actions {
    width: 100%;
  }

  .secondary-button {
    flex: 1;
    justify-content: center;
  }

  .metrics-grid {
    grid-template-columns: 1fr;
  }

  .chart-wrapper {
    height: 240px;
  }

  .orders-heading {
    align-items: flex-start;
    flex-direction: column;
  }

  .orders-heading select {
    width: 100%;
  }
}






</style>








