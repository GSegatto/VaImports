import { computed, ref } from 'vue'
import { defineStore } from 'pinia'

import enderecoService, {
  type Endereco,
  type EnderecoRequest,
} from '../services/enderecoService'

export const useEnderecoStore = defineStore(
  'endereco',
  () => {
    const enderecos = ref<Endereco[]>([])
    const carregando = ref(false)
    const erro = ref<string | null>(null)

    const enderecoPrincipal = computed(() =>
      enderecos.value.find(
        endereco => endereco.principal
      ) ?? null
    )

    async function carregarEnderecos() {
      carregando.value = true
      erro.value = null

      try {
        enderecos.value =
          await enderecoService.listar()
      } catch (error: any) {
        console.error(
          'Erro ao carregar endereços:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível carregar os endereços.'
      } finally {
        carregando.value = false
      }
    }

    async function adicionarEndereco(
      dados: EnderecoRequest
    ) {
      carregando.value = true
      erro.value = null

      try {
        const endereco =
          await enderecoService.criar(dados)

        if (endereco.principal) {
          enderecos.value =
            enderecos.value.map(item => ({
              ...item,
              principal: false,
            }))
        }

        enderecos.value.push(endereco)

        return true
      } catch (error: any) {
        console.error(
          'Erro ao criar endereço:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível cadastrar o endereço.'

        return false
      } finally {
        carregando.value = false
      }
    }

    async function editarEndereco(
      enderecoId: number,
      dados: EnderecoRequest
    ) {
      carregando.value = true
      erro.value = null

      try {
        const endereco =
          await enderecoService.atualizar(
            enderecoId,
            dados
          )

        if (endereco.principal) {
          enderecos.value =
            enderecos.value.map(item => ({
              ...item,
              principal:
                item.id === endereco.id,
            }))
        }

        const indice =
          enderecos.value.findIndex(
            item => item.id === endereco.id
          )

        if (indice !== -1) {
          enderecos.value[indice] = endereco
        }

        return true
      } catch (error: any) {
        console.error(
          'Erro ao atualizar endereço:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível atualizar o endereço.'

        return false
      } finally {
        carregando.value = false
      }
    }

    async function removerEndereco(
      enderecoId: number
    ) {
      carregando.value = true
      erro.value = null

      try {
        await enderecoService.remover(
          enderecoId
        )

        enderecos.value =
          enderecos.value.filter(
            endereco =>
              endereco.id !== enderecoId
          )

        return true
      } catch (error: any) {
        console.error(
          'Erro ao remover endereço:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível remover o endereço.'

        return false
      } finally {
        carregando.value = false
      }
    }

    function limparErro() {
      erro.value = null
    }

    return {
      enderecos,
      enderecoPrincipal,
      carregando,
      erro,
      carregarEnderecos,
      adicionarEndereco,
      editarEndereco,
      removerEndereco,
      limparErro,
    }
  }
)