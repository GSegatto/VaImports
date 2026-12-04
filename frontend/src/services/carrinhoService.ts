
import api from './api'

export interface ItemCarrinho {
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

export interface Carrinho {
  id: number
  clienteId: number
  itens: ItemCarrinho[]
  total: number
}

export interface AdicionarItemCarrinhoRequest {
  produtoId: number
  varianteProdutoId?: number | null
  quantidade: number
}

export interface AtualizarQuantidadeCarrinhoRequest {
  quantidade: number
}

const obter = async (): Promise<Carrinho> => {
  const resposta = await api.get<Carrinho>('/Carrinho')
  return resposta.data
}

const adicionarItem = async (
  dados: AdicionarItemCarrinhoRequest
): Promise<Carrinho> => {
  const resposta = await api.post<Carrinho>(
    '/Carrinho/itens',
    dados
  )

  return resposta.data
}

const atualizarQuantidade = async (
  itemId: number,
  quantidade: number
): Promise<Carrinho> => {
  const resposta = await api.put<Carrinho>(
    `/Carrinho/itens/${itemId}`,
    { quantidade }
  )

  return resposta.data
}

const removerItem = async (
  itemId: number
): Promise<void> => {
  await api.delete(`/Carrinho/itens/${itemId}`)
}

export default {
  obter,
  adicionarItem,
  atualizarQuantidade,
  removerItem,
}
