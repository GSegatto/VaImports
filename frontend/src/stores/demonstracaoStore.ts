import { ref } from 'vue'
import { defineStore } from 'pinia'

import type {
  Endereco,
  EnderecoRequest,
} from '../services/enderecoService'

import type {
  Pedido,
} from '../services/pedidoService'

import type {
  Pagamento,
} from '../services/pagamentoService'

export const useDemonstracaoStore = defineStore(
  'demonstracao',
  () => {
    const endereco = ref<Endereco | null>(null)
    const pedido = ref<Pedido | null>(null)
    const pagamento = ref<Pagamento | null>(null)

    function definirEndereco(dados: EnderecoRequest) {
      endereco.value = {
        ...dados,
        id: -1,
        complemento: dados.complemento || null,
        dataCriacao: new Date().toISOString(),
        dataModificacao: null,
        clienteId: 0,
      }
    }

    function limparEndereco() {
      endereco.value = null
    }

    function definirPedido(dados: Pedido) {
      pedido.value = dados
    }

    function definirPagamento(dados: Pagamento) {
      pagamento.value = dados
    }

    function limparCompra() {
      pedido.value = null
      pagamento.value = null
    }

    function limparDemonstracao() {
      endereco.value = null
      pedido.value = null
      pagamento.value = null
    }

    return {
      endereco,
      pedido,
      pagamento,
      definirEndereco,
      limparEndereco,
      definirPedido,
      definirPagamento,
      limparCompra,
      limparDemonstracao,
    }
  }
)