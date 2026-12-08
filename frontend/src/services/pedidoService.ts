import api from './api'

export interface ItemPedido {
  id: number
  produtoId: number
  varianteProdutoId: number | null
  nomeVariante: string | null
  nomeProduto: string
  imagemUrl: string | null
  quantidade: number
  precoUnitario: number
  subtotal: number
}

export interface Pedido {
  id: number
  clienteId: number
  codigoCupom: string | null

  cep: string
  estado: string
  cidade: string
  bairro: string
  rua: string
  numero: string
  complemento: string | null

  itens: ItemPedido[]

  subtotal: number
  desconto: number
  frete: number
  total: number

  status: string
  dataCriacao: string
  dataModificacao: string | null
}

export interface PedidoAdmin {
  id: number
  clienteId: number
  nomeCliente: string
  emailCliente: string
  status: string
  subtotal: number
  desconto: number
  frete: number
  total: number
  codigoCupom: string | null
  quantidadeItens: number
  dataCriacao: string
  dataModificacao: string | null
}

export interface CriarPedidoRequest {
  enderecoId: number
  codigoCupom?: string | null
}

const listar = async (): Promise<Pedido[]> => {
  const resposta = await api.get<Pedido[]>('/Pedidos')

  return resposta.data
}

const obterPorId = async (
  pedidoId: number
): Promise<Pedido> => {
  const resposta = await api.get<Pedido>(
    `/Pedidos/${pedidoId}`
  )

  return resposta.data
}

const criar = async (
  dados: CriarPedidoRequest
): Promise<Pedido> => {
  const resposta = await api.post<Pedido>(
    '/Pedidos',
    dados
  )

  return resposta.data
}

const cancelar = async (
  pedidoId: number
): Promise<Pedido> => {
  const resposta = await api.delete<Pedido>(
    `/Pedidos/${pedidoId}`
  )

  return resposta.data
}
// ADMINISTRAÇÃO

const listarTodosAdmin = async (): Promise<PedidoAdmin[]> => {
  const resposta = await api.get<PedidoAdmin[]>(
    '/Pedidos/admin'
  )

  return resposta.data
}

const atualizarStatusAdmin = async (
  pedidoId: number,
  status: string
): Promise<Pedido> => {
  const resposta = await api.put<Pedido>(
    `/Pedidos/admin/${pedidoId}/status`,
    { status }
  )

  return resposta.data
}

export default {
  listar,
  obterPorId,
  criar,
  cancelar,
  listarTodosAdmin,
  atualizarStatusAdmin,
}