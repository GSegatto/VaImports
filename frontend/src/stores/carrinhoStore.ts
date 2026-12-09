
import { computed, ref, watch } from 'vue'
import { defineStore } from 'pinia'

import carrinhoService, {
  type Carrinho,
  type ItemCarrinho,
} from '../services/carrinhoService'

import produtoService from '../services/produtoService'
import { useAuthStore } from './authStore'

const CHAVE_CARRINHO_VISITANTE =
  'vaimports_carrinho_visitante'

function criarCarrinhoVazio(): Carrinho {
  return {
    id: 0,
    clienteId: 0,
    itens: [],
    total: 0,
  }
}

function calcularTotal(itens: ItemCarrinho[]) {
  return itens.reduce(
    (total, item) => total + item.subtotal,
    0
  )
}

function salvarCarrinhoVisitante(carrinho: Carrinho) {
  localStorage.setItem(
    CHAVE_CARRINHO_VISITANTE,
    JSON.stringify(carrinho)
  )
}

function carregarCarrinhoVisitante(): Carrinho {
  try {
    const salvo = localStorage.getItem(
      CHAVE_CARRINHO_VISITANTE
    )

    if (!salvo) {
      return criarCarrinhoVazio()
    }

    const dados = JSON.parse(salvo) as Carrinho

    if (!Array.isArray(dados.itens)) {
      return criarCarrinhoVazio()
    }

    const itens: ItemCarrinho[] = dados.itens.map(item => ({
      ...item,
      varianteProdutoId: item.varianteProdutoId ?? null,
      nomeVariante: item.nomeVariante ?? null,
    }))

    return {
      id: 0,
      clienteId: 0,
      itens,
      total: calcularTotal(itens),
    }
  } catch {
    return criarCarrinhoVazio()
  }
}

export const useCarrinhoStore = defineStore(
  'carrinho',
  () => {
    const authStore = useAuthStore()

    function usarCarrinhoTemporario() {
      return !authStore.autenticado || authStore.demonstracao
    }

    const carrinho = ref<Carrinho | null>(
      authStore.autenticado
        ? null
        : carregarCarrinhoVisitante()
    )

    const carregando = ref(false)
    const erro = ref<string | null>(null)

    watch(
      () => authStore.demonstracao,
      (demonstracao, demonstracaoAnterior) => {
        if (demonstracao && !demonstracaoAnterior) {
          // A demonstração sempre começa com um carrinho independente.
          carrinho.value = criarCarrinhoVazio()
          return
        }

        if (!demonstracao && demonstracaoAnterior) {
          // Ao sair da demonstração, recupera o contexto correto.
          carrinho.value = authStore.autenticado
            ? null
            : carregarCarrinhoVisitante()
        }
      }
    )

    const itens = computed(() =>
      carrinho.value?.itens ?? []
    )

    const quantidadeTotal = computed(() =>
      itens.value.reduce(
        (total, item) => total + item.quantidade,
        0
      )
    )

    const total = computed(() =>
      carrinho.value?.total ?? 0
    )

    function atualizarCarrinhoVisitante() {
      if (!carrinho.value) {
        carrinho.value = criarCarrinhoVazio()
      }

      carrinho.value.total = calcularTotal(
        carrinho.value.itens
      )

      if (!authStore.demonstracao) {
        salvarCarrinhoVisitante(carrinho.value)
      }
    }

    async function carregarCarrinho() {
      erro.value = null

      if (authStore.demonstracao) {
        if (!carrinho.value) {
          carrinho.value = criarCarrinhoVazio()
        }

        return
      }

      if (!authStore.autenticado) {
        carrinho.value = carregarCarrinhoVisitante()
        return
      }

      carregando.value = true

      try {
        carrinho.value =
          await carrinhoService.obter()
      } catch (error: any) {
        console.error(
          'Erro ao carregar carrinho:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível carregar o carrinho.'

        carrinho.value = null
      } finally {
        carregando.value = false
      }
    }

    async function adicionarAoCarrinho(
      produtoId: number,
      quantidade = 1,
      varianteProdutoId: number | null = null
    ) {
      if (quantidade <= 0) {
        return false
      }

      carregando.value = true
      erro.value = null

      try {
        const produto =
          await produtoService.obterPorId(produtoId)

        if (!produto.ativo) {
          erro.value = 'Este produto está indisponível.'
          return false
        }

        const variantesAtivas =
          (produto.variantes ?? []).filter(
            variante => variante.ativo
          )

        let nomeVariante: string | null = null
        let precoUnitario = produto.preco
        let estoqueDisponivel = produto.estoque

        if (variantesAtivas.length > 0) {
          if (varianteProdutoId === null) {
            erro.value =
              'Selecione uma capacidade para continuar.'

            return false
          }

          const variante = variantesAtivas.find(
            item => item.id === varianteProdutoId
          )

          if (!variante) {
            erro.value =
              'A capacidade selecionada está indisponível.'

            return false
          }

          nomeVariante = variante.nome
          precoUnitario = variante.preco
          estoqueDisponivel = variante.estoque
        } else if (varianteProdutoId !== null) {
          erro.value =
            'A variante selecionada não está disponível.'

          return false
        }

        if (estoqueDisponivel < quantidade) {
          erro.value =
            'Produto indisponível ou estoque insuficiente.'

          return false
        }

        if (authStore.autenticado && !authStore.demonstracao) {
          carrinho.value =
            await carrinhoService.adicionarItem({
              produtoId,
              varianteProdutoId,
              quantidade,
            })

          return true
        }

        if (!carrinho.value) {
          carrinho.value = carregarCarrinhoVisitante()
        }

        const itemExistente =
          carrinho.value.itens.find(
            item =>
              item.produtoId === produtoId &&
              (item.varianteProdutoId ?? null) ===
                varianteProdutoId
          )

        const novaQuantidade =
          (itemExistente?.quantidade ?? 0) + quantidade

        if (novaQuantidade > estoqueDisponivel) {
          erro.value =
            'A quantidade solicitada excede o estoque disponível.'

          return false
        }

        if (itemExistente) {
          itemExistente.quantidade = novaQuantidade
          itemExistente.subtotal =
            itemExistente.precoUnitario * novaQuantidade
        } else {
          carrinho.value.itens.push({
            id: -(Date.now()),
            produtoId: produto.id,
            varianteProdutoId,
            nomeVariante,
            nomeProduto: produto.nome,
            imagemUrl: produto.imagemUrl,
            quantidade,
            precoUnitario,
            subtotal: precoUnitario * quantidade,
          })
        }

        atualizarCarrinhoVisitante()

        return true
      } catch (error: any) {
        console.error(
          'Erro ao adicionar produto:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível adicionar o produto ao carrinho.'

        return false
      } finally {
        carregando.value = false
      }
    }

    async function removerDoCarrinho(itemId: number) {
      carregando.value = true
      erro.value = null

      try {
        if (usarCarrinhoTemporario()) {
          if (!carrinho.value) {
            return false
          }

          carrinho.value.itens =
            carrinho.value.itens.filter(
              item => item.id !== itemId
            )

          atualizarCarrinhoVisitante()

          return true
        }

        await carrinhoService.removerItem(itemId)

        if (carrinho.value) {
          carrinho.value.itens =
            carrinho.value.itens.filter(
              item => item.id !== itemId
            )

          carrinho.value.total =
            calcularTotal(carrinho.value.itens)
        }

        return true
      } catch (error: any) {
        console.error(
          'Erro ao remover item:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível remover o item.'

        return false
      } finally {
        carregando.value = false
      }
    }

    async function atualizarQuantidade(
      itemId: number,
      quantidade: number
    ) {
      if (quantidade <= 0) {
        return false
      }

      carregando.value = true
      erro.value = null

      try {
        if (usarCarrinhoTemporario()) {
          if (!carrinho.value) {
            return false
          }

          const item = carrinho.value.itens.find(
            item => item.id === itemId
          )

          if (!item) {
            return false
          }

          const produto =
            await produtoService.obterPorId(item.produtoId)

          if (!produto.ativo) {
            erro.value = 'Este produto está indisponível.'
            return false
          }

          let estoqueDisponivel = produto.estoque

          if (item.varianteProdutoId !== null) {
            const variante =
              (produto.variantes ?? []).find(
                variante =>
                  variante.id === item.varianteProdutoId &&
                  variante.ativo
              )

            if (!variante) {
              erro.value =
                'A capacidade deste produto está indisponível.'

              return false
            }

            estoqueDisponivel = variante.estoque
          } else if (
            (produto.variantes ?? []).some(
              variante => variante.ativo
            )
          ) {
            erro.value =
              'Este produto possui capacidades específicas. Atualize o item do carrinho.'

            return false
          }

          if (quantidade > estoqueDisponivel) {
            erro.value =
              'Quantidade indisponível em estoque.'

            return false
          }

          item.quantidade = quantidade
          item.subtotal =
            item.precoUnitario * quantidade

          atualizarCarrinhoVisitante()

          return true
        }

        carrinho.value =
          await carrinhoService.atualizarQuantidade(
            itemId,
            quantidade
          )

        return true
      } catch (error: any) {
        console.error(
          'Erro ao atualizar quantidade:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível atualizar a quantidade.'

        return false
      } finally {
        carregando.value = false
      }
    }

    async function migrarCarrinhoVisitante() {
      if (!authStore.autenticado || authStore.demonstracao) {
        return false
      }

      const carrinhoVisitante =
        carregarCarrinhoVisitante()

      if (carrinhoVisitante.itens.length === 0) {
        await carregarCarrinho()
        return true
      }

      carregando.value = true
      erro.value = null

      try {
        let carrinhoServidor =
          await carrinhoService.obter()

        for (const itemVisitante of carrinhoVisitante.itens) {
          const itemExistente =
            carrinhoServidor.itens.find(
              item =>
                item.produtoId === itemVisitante.produtoId &&
                (item.varianteProdutoId ?? null) ===
                  (itemVisitante.varianteProdutoId ?? null)
            )

          if (itemExistente) {
            carrinhoServidor =
              await carrinhoService.atualizarQuantidade(
                itemExistente.id,
                itemExistente.quantidade +
                  itemVisitante.quantidade
              )
          } else {
            carrinhoServidor =
              await carrinhoService.adicionarItem({
                produtoId: itemVisitante.produtoId,
                varianteProdutoId:
                  itemVisitante.varianteProdutoId ?? null,
                quantidade: itemVisitante.quantidade,
              })
          }
        }

        carrinho.value = carrinhoServidor

        localStorage.removeItem(
          CHAVE_CARRINHO_VISITANTE
        )

        return true
      } catch (error: any) {
        console.error(
          'Erro ao transferir carrinho:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível transferir todos os itens do carrinho.'

        return false
      } finally {
        carregando.value = false
      }
    }

    async function restaurarItensPedido(
      itensPedido: Array<{
        produtoId: number
        varianteProdutoId: number | null
        quantidade: number
      }>
    ) {
      await carregarCarrinho()

      let quantidadeRestaurada = 0

      for (const itemPedido of itensPedido) {
        try {
          const produto = await produtoService.obterPorId(
            itemPedido.produtoId
          )

          if (!produto.ativo) {
            continue
          }

          const variantesAtivas =
            (produto.variantes ?? []).filter(
              variante => variante.ativo
            )

          let estoqueDisponivel = produto.estoque

          if (variantesAtivas.length > 0) {
            if (itemPedido.varianteProdutoId === null) {
              continue
            }

            const variante = variantesAtivas.find(
              item => item.id === itemPedido.varianteProdutoId
            )

            if (!variante) {
              continue
            }

            estoqueDisponivel = variante.estoque
          } else if (itemPedido.varianteProdutoId !== null) {
            continue
          }

          const itemExistente = carrinho.value?.itens.find(
            item =>
              item.produtoId === itemPedido.produtoId &&
              (item.varianteProdutoId ?? null) ===
                itemPedido.varianteProdutoId
          )

          const quantidadeExistente =
            itemExistente?.quantidade ?? 0

          const quantidadeDisponivel = Math.max(
            0,
            estoqueDisponivel - quantidadeExistente
          )

          const quantidadeAdicionar = Math.min(
            itemPedido.quantidade,
            quantidadeDisponivel
          )

          if (quantidadeAdicionar <= 0) {
            continue
          }

          const adicionado = await adicionarAoCarrinho(
            itemPedido.produtoId,
            quantidadeAdicionar,
            itemPedido.varianteProdutoId
          )

          if (adicionado) {
            quantidadeRestaurada += quantidadeAdicionar
          }
        } catch (error) {
          console.error(
            'Erro ao restaurar item do pedido no carrinho:',
            itemPedido.produtoId,
            error
          )
        }
      }

      return quantidadeRestaurada
    }
    function limparCarrinhoVisitante() {
      if (authStore.demonstracao) {
        carrinho.value = criarCarrinhoVazio()
        return
      }

      localStorage.removeItem(
        CHAVE_CARRINHO_VISITANTE
      )

      if (!authStore.autenticado) {
        carrinho.value = criarCarrinhoVazio()
      }
    }

    function limparErro() {
      erro.value = null
    }

    return {
      carrinho,
      itens,
      quantidadeTotal,
      total,
      carregando,
      erro,
      carregarCarrinho,
      restaurarItensPedido,
      adicionarAoCarrinho,
      atualizarQuantidade,
      removerDoCarrinho,
      migrarCarrinhoVisitante,
      limparCarrinhoVisitante,
      limparErro,
    }
  }
)
