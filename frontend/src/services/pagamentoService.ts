import api from './api'

export interface CriarPagamentoRequest {
  metodo: string
}

export interface Pagamento {
  id: number
  pedidoId: number
  metodo: string
  valor: number
  status: string
  codigoTransacao: string | null
  pixCopiaECola: string | null
  dataCriacao: string
  dataModificacao: string | null
}

const criar = async (
  pedidoId: number,
  dados: CriarPagamentoRequest
): Promise<Pagamento> => {
  const resposta = await api.post<Pagamento>(
    `/Pagamentos/${pedidoId}`,
    dados
  )

  return resposta.data
}

const obterPorPedidoId = async (
  pedidoId: number
): Promise<Pagamento> => {
  const resposta = await api.get<Pagamento>(
    `/Pagamentos/pedido/${pedidoId}`
  )

  return resposta.data
}

const simularConfirmacao = async (
  pedidoId: number
): Promise<Pagamento> => {
  const resposta = await api.post<Pagamento>(
    `/Pagamentos/${pedidoId}/simular-confirmacao`
  )

  return resposta.data
}

export default {
  criar,
  obterPorPedidoId,
  simularConfirmacao,
}