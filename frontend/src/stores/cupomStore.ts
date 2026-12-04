import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import cupomService, {
  type Cupom,
  type CriarCupomRequest,
} from '../services/cupomService'

export const useCupomStore = defineStore(
  'cupom',
  () => {
    const cupons = ref<Cupom[]>([])
    const carregando = ref(false)
    const salvando = ref(false)
    const erro = ref<string | null>(null)

    const cuponsAtivos = computed(() =>
      cupons.value.filter(
        cupom => cupom.ativo
      )
    )

    async function carregarCupons() {
      carregando.value = true
      erro.value = null

      try {
        cupons.value =
          await cupomService.listar()
      } catch (error: any) {
        console.error(
          'Erro ao carregar cupons:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível carregar os cupons.'
      } finally {
        carregando.value = false
      }
    }

    async function criarCupom(
      dados: CriarCupomRequest
    ) {
      salvando.value = true
      erro.value = null

      try {
        const novoCupom =
          await cupomService.criar(dados)

        cupons.value.unshift(novoCupom)

        return novoCupom
      } catch (error: any) {
        console.error(
          'Erro ao criar cupom:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível criar o cupom.'

        throw error
      } finally {
        salvando.value = false
      }
    }

    async function atualizarCupom(
      id: number,
      dados: CriarCupomRequest
    ) {
      salvando.value = true
      erro.value = null

      try {
        await cupomService.atualizar(
          id,
          dados
        )

        const indice =
          cupons.value.findIndex(
            cupom => cupom.id === id
          )

        if (indice !== -1) {
          const cupomAtual =
            cupons.value[indice]

          cupons.value[indice] = {
            ...cupomAtual,
            ...dados,
          }
        }
      } catch (error: any) {
        console.error(
          'Erro ao atualizar cupom:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível atualizar o cupom.'

        throw error
      } finally {
        salvando.value = false
      }
    }

    async function alterarStatus(
      id: number,
      ativo: boolean
    ) {
      erro.value = null

      try {
        await cupomService.alterarStatus(
          id,
          ativo
        )

        const cupom =
          cupons.value.find(
            item => item.id === id
          )

        if (cupom) {
          cupom.ativo = ativo
        }
      } catch (error: any) {
        console.error(
          'Erro ao alterar status do cupom:',
          error
        )

        erro.value =
          error?.response?.data?.mensagem ||
          'Não foi possível alterar o status do cupom.'

        throw error
      }
    }

    function limparErro() {
      erro.value = null
    }

    return {
      cupons,
      carregando,
      salvando,
      erro,
      cuponsAtivos,
      carregarCupons,
      criarCupom,
      atualizarCupom,
      alterarStatus,
      limparErro,
    }
  }
)