
import { defineStore } from 'pinia'
import { computed, ref } from 'vue'

import produtoService from '../services/produtoService'
import type {
  FiltroProdutos,
  ProdutoRequest,
} from '../services/produtoService'
import type { Produto } from '../types/produto'

export const useProdutoStore = defineStore('produto', () => {
  const produtos = ref<Produto[]>([])
  const produtoSelecionado = ref<Produto | null>(null)

  const carregando = ref(false)
  const salvando = ref(false)
  const erro = ref<string | null>(null)

  const produtosAtivos = computed(() =>
    produtos.value.filter(produto => produto.ativo)
  )

  async function carregarProdutos(filtros?: FiltroProdutos) {
    carregando.value = true
    erro.value = null

    try {
      produtos.value = await produtoService.listar(filtros)
    } catch (error) {
      console.error('Erro ao carregar produtos:', error)
      erro.value = 'Não foi possível carregar os produtos.'
      throw error
    } finally {
      carregando.value = false
    }
  }

  async function carregarProduto(id: number) {
    carregando.value = true
    erro.value = null

    try {
      produtoSelecionado.value = await produtoService.obterPorId(id)
      return produtoSelecionado.value
    } catch (error) {
      console.error('Erro ao carregar produto:', error)
      erro.value = 'Não foi possível carregar o produto.'
      produtoSelecionado.value = null
      throw error
    } finally {
      carregando.value = false
    }
  }

  async function criarProduto(dados: ProdutoRequest) {
    salvando.value = true

    try {
      const novoProduto = await produtoService.criar(dados)

      produtos.value.unshift(novoProduto)

      return novoProduto
    } finally {
      salvando.value = false
    }
  }

  async function atualizarProduto(
    id: number,
    dados: ProdutoRequest
  ) {
    salvando.value = true

    try {
      const produtoAtualizado = await produtoService.atualizar(
        id,
        dados
      )

      const indice = produtos.value.findIndex(
        produto => produto.id === id
      )

      if (indice !== -1) {
        produtos.value[indice] = produtoAtualizado
      }

      if (produtoSelecionado.value?.id === id) {
        produtoSelecionado.value = produtoAtualizado
      }

      return produtoAtualizado
    } finally {
      salvando.value = false
    }
  }

  async function removerProduto(id: number) {
    salvando.value = true

    try {
      await produtoService.remover(id)

      produtos.value = produtos.value.filter(
        produto => produto.id !== id
      )

      if (produtoSelecionado.value?.id === id) {
        produtoSelecionado.value = null
      }
    } finally {
      salvando.value = false
    }
  }

  return {
    produtos,
    produtosAtivos,
    produtoSelecionado,
    carregando,
    salvando,
    erro,
    carregarProdutos,
    carregarProduto,
    criarProduto,
    atualizarProduto,
    removerProduto,
  }
})
