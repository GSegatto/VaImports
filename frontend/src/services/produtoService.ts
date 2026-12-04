import api from './api'
import type { Produto } from '../types/produto'

export interface FiltroProdutos {
  nome?: string
  categoriaId?: number
  precoMinimo?: number
  precoMaximo?: number
}

export interface VarianteProdutoRequest {
  id?: number | null
  nome: string
  preco: number
  estoque: number
  ativo: boolean
}

export interface ImagemProdutoRequest {
  id?: number | null
  imagemUrl: string
  ordem: number
}

export interface ProdutoRequest {
  nome: string
  descricao: string
  preco: number
  estoque: number
  peso: number
  altura: number
  largura: number
  comprimento: number
  imagemUrl: string | null
  ativo: boolean
  destaque: boolean
  categoriaId: number
  variantes?: VarianteProdutoRequest[]
  imagens?: ImagemProdutoRequest[]
}

const listar = async (
  filtros?: FiltroProdutos
): Promise<Produto[]> => {
  const resposta = await api.get<Produto[]>('/Produtos', {
    params: filtros,
  })

  return resposta.data
}

const obterPorId = async (id: number): Promise<Produto> => {
  const resposta = await api.get<Produto>(`/Produtos/${id}`)

  return resposta.data
}

const criar = async (
  dados: ProdutoRequest
): Promise<Produto> => {
  const resposta = await api.post<Produto>('/Produtos', dados)

  return resposta.data
}

const atualizar = async (
  id: number,
  dados: ProdutoRequest
): Promise<Produto> => {
  const resposta = await api.put<Produto>(`/Produtos/${id}`, dados)

  return resposta.data
}

const remover = async (id: number): Promise<void> => {
  await api.delete(`/Produtos/${id}`)
}

export default {
  listar,
  obterPorId,
  criar,
  atualizar,
  remover,
}
